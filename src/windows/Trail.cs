using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;

partial class Prism {
    BubbleWake wake;
    bool drawingWake;

    void TickTrail(long t){
        if(drawingWake || !IsVisible)return;
        bool moving=held && drag;
        if(wake==null && !moving)return;
        drawingWake=true;
        try{
            if(wake==null)wake=new BubbleWake(this);
            wake.Frame(t,moving,area);
            // Keep one surface for closely spaced drags. Release it after idle.
            if(!moving && !wake.IsVisible && t-wake.LastUse>4500){
                wake.Close();
                wake=null;
            }
        }finally{drawingWake=false;}
    }

#if CHECK
    internal Window TrailWindow {get{return wake;}}
    internal int VisibleTrailBubbles {get{return wake==null?0:wake.VisibleCount;}}
    internal bool TrailClickThrough {get{return wake!=null&&wake.ClickThrough;}}
#endif
}

// A nonactivating, click-through surface holds a bounded pool of screen-space
// particles, so a bubble can outlive the passage of the pet's own window.
sealed class BubbleWake : Window {
    const int GwlExStyle=-20, PassThrough=0x08000000|0x80|0x20;
    [DllImport("user32.dll",EntryPoint="GetWindowLongW")]
    static extern int ReadStyle(IntPtr hwnd,int index);
    [DllImport("user32.dll",EntryPoint="SetWindowLongW")]
    static extern int WriteStyle(IntPtr hwnd,int index,int style);
    IntPtr handle;
    internal bool ClickThrough {
        get{return handle!=IntPtr.Zero&&(ReadStyle(handle,GwlExStyle)&PassThrough)==PassThrough;}
    }
    static IntPtr Hook(IntPtr h,int m,IntPtr a,IntPtr b,ref bool handled){
        if(m==0x84){handled=true;return new IntPtr(-1);} // HTTRANSPARENT
        if(m==0x21){handled=true;return new IntPtr(3);}  // MA_NOACTIVATE
        return IntPtr.Zero;
    }

    sealed class WakeDrop {
        internal readonly MatrixTransform Shift=new MatrixTransform();
        internal readonly DrawingVisual Visual;
        internal long Born;
        internal double X,Y,Radius,Phase,Rise,Side,Life;
        internal WakeDrop(){
            Visual=new DrawingVisual{Opacity=0,Transform=Shift};
            using(var dc=Visual.RenderOpen())dc.DrawDrawing(Bubbles.Shell);
        }
    }
    sealed class Layer : FrameworkElement {
        readonly VisualCollection nodes;
        public Layer(WakeDrop[] pool){
            nodes=new VisualCollection(this);
            IsHitTestVisible=false;
            for(int i=0;i<pool.Length;i++){
                pool[i]=new WakeDrop();nodes.Add(pool[i].Visual);
            }
        }
        protected override int VisualChildrenCount{get{return nodes.Count;}}
        protected override Visual GetVisualChild(int i){return nodes[i];}
    }

    readonly WakeDrop[] pool=new WakeDrop[28];
    readonly Window pet;
    int head,sequence;
    bool tracking;
    double previousX,previousY;
    long emitted;
    public long LastUse {get;private set;}
    public int VisibleCount {get;private set;}

    public BubbleWake(Window owner){
        pet=owner;
        Owner=pet;ShowActivated=false;Focusable=false;IsHitTestVisible=false;
        ShowInTaskbar=false;Topmost=pet.Topmost;
        ResizeMode=ResizeMode.NoResize;WindowStyle=WindowStyle.None;
        AllowsTransparency=true;Background=Brushes.Transparent;
        WindowStartupLocation=WindowStartupLocation.Manual;
        Width=584;Height=432;Content=new Layer(pool);
        SourceInitialized+=delegate{
            handle=new WindowInteropHelper(this).Handle;
            WriteStyle(handle,GwlExStyle,ReadStyle(handle,GwlExStyle)|PassThrough);
            HwndSource.FromHwnd(handle).AddHook(Hook);
        };
    }

    void Sample(long t,bool moving,double x,double y){
        if(!moving){tracking=false;return;}
        LastUse=t;
        if(!tracking){
            previousX=x;previousY=y;emitted=t-50;tracking=true;return;
        }
        double dx=x-previousX,dy=y-previousY;
        double dist=Math.Sqrt(dx*dx+dy*dy);
        // Suppress mouse jitter and avoid a row of bubbles when stationary.
        if(dist<Math.Min(28,pet.Width*.14)||t-emitted<42)return;
        double ux=dx/dist,uy=dy/dist;
        double angle=(sequence++*2.39996323)%(2*Math.PI);
        double radius=4.4+6.5*(.5+.5*Math.Cos(angle));
        double sideways=pet.Width*.13*Math.Sin(angle*2.1);
        double spread=pet.Width*.40;
        WakeDrop p=pool[head];
        head=(head+1)%pool.Length;
        p.Born=t;p.Phase=angle;p.Life=1040+115*Math.Cos(angle*1.8);
        p.X=x-ux*spread-uy*sideways;
        p.Y=y-uy*spread+ux*sideways;
        p.Radius=radius*Math.Min(1.15,Math.Max(.86,pet.Width/180));
        p.Side=13*Math.Sin(angle+.5)-ux*10;
        p.Rise=42+radius*2.4+9*Math.Sin(angle);
        previousX=x;previousY=y;emitted=t;
    }

    public void Frame(long t,bool moving,Rect desktop){
        if(!moving&&!tracking&&!IsVisible)return;
        double x=pet.Left+pet.Width*.5,y=pet.Top+pet.Height*.62;
        Sample(t,moving,x,y);
        VisibleCount=0;
        // Use a modest, fixed-size viewport. Follow the newest samples in
        // world coordinates and fade the old ones before reaching the rim.
        double ax=double.PositiveInfinity,ay=double.PositiveInfinity;
        double bx=double.NegativeInfinity,by=double.NegativeInfinity;
        for(int j=0;j<pool.Length;j++){
            WakeDrop p=pool[(head+pool.Length-j-1)%pool.Length];
            if(p.Life<=0)continue;
            double u=(t-p.Born)/p.Life;
            if(u<0||u>=1){
                p.Visual.Opacity=0;p.Life=0;continue;
            }
            ax=Math.Min(p.X,ax);ay=Math.Min(p.Y,ay);
            bx=Math.Max(p.X,bx);by=Math.Max(p.Y,by);
            if(bx-ax>Width-98||by-ay>Height-140){
                p.Visual.Opacity=0;p.Life=0;
                ax=lastAX;ay=lastAY;bx=lastBX;by=lastBY;
                continue;
            }
            lastAX=ax;lastAY=ay;lastBX=bx;lastBY=by;
        }
        if(double.IsInfinity(ax)){
            if(IsVisible)Hide();
            return;
        }
        double ox=Left,oy=Top;
        if(double.IsNaN(ox)||ax-40<ox||bx+40>ox+Width)
            ox=Math.Round((ax+bx-Width)*.5);
        if(double.IsNaN(oy)||ay-106<oy||by+24>oy+Height)
            oy=Math.Round((ay+by-Height)*.5-41);
        ox=Math.Max(desktop.Left,Math.Min(ox,desktop.Right-Width));
        oy=Math.Max(desktop.Top,Math.Min(oy,desktop.Bottom-Height));
        if(Left!=ox)Left=ox;
        if(Top!=oy)Top=oy;
        if(Topmost!=pet.Topmost)Topmost=pet.Topmost;
        for(int j=0;j<pool.Length;j++){
            WakeDrop p=pool[j];
            if(p.Life<=0)continue;
            double u=(t-p.Born)/p.Life;
            double px=p.X+p.Side*u+6*(Math.Sin(5*u+p.Phase)-Math.Sin(p.Phase));
            double py=p.Y-p.Rise*(.55*u+.45*u*u);
            double dx=(px-x)/(pet.Width*.47),dy=(py-y)/(pet.Height*.43);
            double clear=Bubbles.Ease((dx*dx+dy*dy-.76)/.44);
            double alpha=.91*Bubbles.Ease(u/.12)*Bubbles.Ease((1-u)/.4)*clear;
            double edge=Math.Min(Math.Min(px-ox,ox+Width-px),Math.Min(py-oy,oy+Height-py));
            alpha*=Bubbles.Ease((edge-p.Radius)/28);
            p.Visual.Opacity=alpha;
            if(alpha<.001)continue;
            double r=p.Radius*(.66+.37*Bubbles.Ease(u/.28)+.09*u)/10;
            p.Shift.Matrix=new Matrix(r,0,0,r,px-ox,py-oy);
            VisibleCount++;
        }
        if(!IsVisible){
            Show();
            if(!ClickThrough)WriteStyle(handle,GwlExStyle,ReadStyle(handle,GwlExStyle)|PassThrough);
            if(!ClickThrough)Hide();
        }
    }
    double lastAX,lastAY,lastBX,lastBY;
}
