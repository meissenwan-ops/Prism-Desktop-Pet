using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using System.Diagnostics;
using System.Reflection;
using System.Threading;
using System.Runtime.InteropServices;
using System.Windows.Interop;
partial class Prism : Window {
 [StructLayout(LayoutKind.Sequential)] struct Pt {public int X,Y;}
 [DllImport("user32.dll")] static extern bool GetCursorPos(out Pt p);
 static readonly int[] count={6,8,8,4,5,8,6,6,6,8,8};
 BitmapSource[,] frames=new BitmapSource[11,8];
 Image face=new Image();
 Stopwatch clock=Stopwatch.StartNew();

 int action=0;
 long start=0,glance=0;
 bool held=false,drag=false;
 Point hit,last;
 double prevX;
 void Read(string key){
  using(var f=Assembly.GetExecutingAssembly().GetManifestResourceStream(key)){
   var im=BitmapFrame.Create(f,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
   if(im.PixelWidth!=1536||im.PixelHeight!=2288)throw new Exception("Invalid sheet");
   for(int j=0;j<11;j++)for(int i=0;i<count[j];i++){
    var cell=new CroppedBitmap(im,new Int32Rect(i*192,j*208,192,208));cell.Freeze();frames[j,i]=cell;
   }
  }
 }

 int taps=0,stage=0;
 long lastTap=-2000,lastTouch=0,dragonAt=0,pawUntil=0;
 int displayed=-1;

 void Touch(long t){lastTouch=t;stage=0;}
 void Play(int n){action=n;start=clock.ElapsedMilliseconds;glance=0;}
 void Tap(long t){
  Touch(t);
  taps=t-lastTap<=450?taps+1:1;lastTap=t;
  if(taps==3){
   ChangeForm((form+1)%4,t);return;
  }
  if(dragon){pawUntil=t+1080;return;}
  Play(taps==2?4:3);
 }
 void Idle(long t){
  if(held||spinDown||ContextMenu.IsOpen)return;
  if(dragon){
   if(t-lastTouch>=90000)ChangeForm(0,t);
   return;
  }
  long quiet=t-lastTouch;
  if(stage==0&&quiet>=180000){stage=1;Play(6);}
  else if(stage==1&&quiet>=200000){stage=2;Play(5);}
  else if(stage==2&&quiet>=204000){stage=3;}
  else if(stage==3&&quiet>=600000){Touch(t);}
 }
 void Add(string title,Action a){var item=new MenuItem{Header=title};item.Click+=delegate{a();};ContextMenu.Items.Add(item);}
 int palette;
 bool firstGreeting;
 bool hovering,falling,armed;
 long edgeSince=-1,landed=-1000;
 int rebounds; double impact; double floor,velocity,fallY;
 Rect area=SystemParameters.WorkArea;
 Point down;
 Point ScreenDip(Pt raw){
  return PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice.Transform(new Point(raw.X,raw.Y));
 }
 Rect Bounds(Pt raw){
  var r=System.Windows.Forms.Screen.FromPoint(new System.Drawing.Point(raw.X,raw.Y)).WorkingArea;
  return new Rect(ScreenDip(new Pt{X=r.Left,Y=r.Top}),ScreenDip(new Pt{X=r.Right,Y=r.Bottom}));
 }
 void Clamp(){
  Left=Math.Max(area.Left,Math.Min(Left,area.Right-Width));
  Top=Math.Max(area.Top,Math.Min(Top,area.Bottom-Height));
 }
 void ResizePet(double w){
  Left+=(Width-w)/2;Top+=Height-w*208/192;Width=w;Height=w*208/192;
  if(hovering)Top=area.Top;
  Clamp();floor=area.Bottom-Height;fallY=Top;
 }
 void MovePet(Point cursor,Rect bounds,long t){
  if(!drag&&(cursor-down).Length<5)return;
  drag=true;hovering=false;falling=false;
  if(bounds!=area){edgeSince=-1;armed=false;}
  area=bounds;
  double y=cursor.Y-hit.Y;
  Left=cursor.X-hit.X;
  if(y<=area.Top+12){
   if(edgeSince<0)edgeSince=t;
   Top=area.Top;
  }else{edgeSince=-1;armed=false;Top=y;}
  Clamp();
  if(Math.Abs(Left-prevX)>2){
   int a=Left>prevX?1:2;
   if(!dragon&&action!=a)Play(a);prevX=Left;
  }
 }
 void FinishDrag(long t){
  taps=0;Touch(t);Play(0);
  if(edgeSince>=0){
   hovering=t-edgeSince>=1000;falling=!hovering;
   floor=area.Bottom-Height;fallY=Top=area.Top;velocity=0;rebounds=0;
  }
  edgeSince=-1;armed=false;
 }
 void Physics(long t,double dt){
  if(held&&drag&&edgeSince>=0&&!armed&&t-edgeSince>=1000){
   armed=true;Play(0);pawUntil=t+950;
  }
  if(!falling||held)return;
  double left=dt*.001;
  while(left>0&&falling){
   double h=Math.Min(.008,left);left-=h;
   velocity+=3100*h;fallY+=velocity*h;
   if(fallY>=floor){
    fallY=floor;landed=t;impact=Math.Min(1,velocity/1700.0);
    if(rebounds>=5||velocity<70){falling=false;velocity=0;}else{rebounds++;velocity=-Math.Min(1550,velocity*.59);}
   }
  }
  Top=fallY;
 }
#if CHECK
 void EdgeTests(){
  var r=SystemParameters.WorkArea;double x=Left,y=Top;
  held=true;hit=new Point(80,80);down=new Point(x+80,y+80);
  MovePet(new Point(r.Left+150,r.Top+10),r,100);drag=held=false;FinishDrag(500);
  Check(falling&&!hovering);
  for(int j=0;j<350;j++){Physics(500+j*16,16);Check(Top>=r.Top&&Top<=floor+.01);}
  Check(!falling&&Math.Abs(Top-floor)<.01&&rebounds==5);
  held=true;MovePet(new Point(r.Left+150,r.Top+10),r,6100);Physics(7110,16);Check(armed);
  drag=held=false;FinishDrag(7200);Check(hovering&&!falling&&Top==r.Top);
  held=true;MovePet(new Point(r.Left+200,r.Top+290),r,7400);drag=held=false;FinishDrag(7500);
  Check(!hovering&&!falling&&Top==r.Top+210);
  Left=x;Top=y;landed=-1000;Touch(0);start=0;
 }
#endif
 const int N=192*208;
 const int dragonBase=182;
 readonly BitmapSource[] sprites=new BitmapSource[puffBase+4];
 ScaleTransform squash=new ScaleTransform();
 TranslateTransform motion=new TranslateTransform();
 static readonly int[][] lift={new[]{0,21,49,26,0},new[]{0,18,44,24,0}};
 int skin;
 double gaze=0,dx=0,dy=0;
 long prev=-1;
#if CHECK
 internal static void Check(bool ok,[System.Runtime.CompilerServices.CallerLineNumber]int line=0,[System.Runtime.CompilerServices.CallerFilePath]string file=""){if(!ok)throw new InvalidOperationException(file+" line "+line);}
#endif
 readonly BitmapSource[][] coats=new BitmapSource[][]{new BitmapSource[88],new BitmapSource[88],new BitmapSource[88]};
 int wheelAmount;
 long lastWheel=-1000;
 void LoadFrames(){
  Read("spring");
  for(int r=0;r<11;r++)for(int i=0;i<count[r];i++){
   frames[r,i]=Coat.Tint(frames[r,i],profile.HueFor(0));
   var buf=new uint[N];
   new FormatConvertedBitmap(frames[r,i],PixelFormats.Pbgra32,null,0).CopyPixels(buf,768,0);
   Cache(r*8+i,buf);
  }
  for(int k=1;k<=2;k++)for(int r=0;r<8;r++)for(int i=0;i<count[r];i++){
   BitmapSource f;
   if(r==5){int[] sorrow={0,1,2,3,3,3,2,1};f=Coat.Load("fur.0."+sorrow[i]);}
   else f=Coat.Load("fur."+r+"."+i);
   f=Coat.Paint(f,profile.HueFor(k),k==2);
   var buf=new uint[N];int h=r==4?lift[1][i]:0;
   new FormatConvertedBitmap(f,PixelFormats.Pbgra32,null,0).CopyPixels(new Int32Rect(0,0,192,208-h),buf,768,h*192);
   var bmp=BitmapSource.Create(192,208,96,96,PixelFormats.Pbgra32,null,buf,768);bmp.Freeze();
   coats[k][r*8+i]=bmp;
  }
  var pink=Coat.Tint(Coat.Load("pink"),profile.HueFor(2));
  var pinkBuf=new uint[N];new FormatConvertedBitmap(pink,PixelFormats.Pbgra32,null,0).CopyPixels(pinkBuf,768,0);
  Cache(176,pinkBuf);
  SelectPalette(profile.Palette);
  springFlow=new SpringFlow(sprites);
  LoadDragons();LoadPuff();LoadDetail();
  var group=new TransformGroup();group.Children.Add(squash);group.Children.Add(motion);
  face.RenderTransformOrigin=new Point(.5,.96);face.RenderTransform=group;
 }
 void SelectPalette(int next){
  if(next<0||next>2)return;
  palette=next;
  for(int i=0;i<88;i++)sprites[88+i]=coats[next==2?2:1][i];
  displayed=-1;sourcePose=-1;
 }
 void WheelColor(int delta){
  if(held||spinDown||ContextMenu.IsOpen||form!=0)return;
  long t=clock.ElapsedMilliseconds;
  if(t-lastWheel>500||Math.Sign(delta)!=Math.Sign(wheelAmount))wheelAmount=0;
  lastWheel=t;wheelAmount+=delta;
  if(Math.Abs(wheelAmount)<120)return;
  SelectPalette((palette+Math.Sign(wheelAmount)+3)%3);
  wheelAmount=0;Touch(t);taps=0;Play(0);
 }
 void Cache(int id,uint[] buf){
  var bmp=BitmapSource.Create(192,208,96,96,PixelFormats.Pbgra32,null,buf,768);
  bmp.Freeze();sprites[id]=bmp;
 }
 void Draw(){
  long t=clock.ElapsedMilliseconds;
  if(t==prev)return;
  double dt=Math.Min(60,t-prev);prev=t;
  Pt pos;if(!GetCursorPos(out pos))return;
  Point p=PointFromScreen(new Point(pos.X,pos.Y));
  double x=p.X-Width*.5,y=p.Y-Height*.59;
  if(!held && (p-last).Length>.6 && x*x+y*y<160000 && x*x+y*y>900){
   double target=Math.Atan2(x,-y)*8/Math.PI;
   if(t>=glance)gaze=target;
   aim=target;glance=t+750;
  }
  last=p;
  gaze+=((aim-gaze+40)%16-8)*(1-Math.Exp(-dt/65));gaze=(gaze+16)%16;
  Physics(t,dt);
  if(!falling)Idle(t);
  long elapsed=t-start;
  int row=action;
  double step=(row==1||row==2)?80:row==5?350:row==6?192:row==3?84:108;
  if(row!=0&&!drag&&elapsed>=step*count[row])action=row=0;
  double tx=0,ty=0,scale=1;
  int id;
  // Keep one pose on screen. The coat changes independently of the pose.
  skin=palette==0?0:1;
  if(dragon){
   id=DragonPose(t,ref tx,ref ty,ref scale);
  }else if(puff){
   id=PuffPose(t,row,elapsed,ref tx,ref ty,ref scale);
  }else if(row==0){
   ty=1.7*Math.Sin(t*.002);
   if(t<glance){tx=1.8*Math.Sin(gaze*Math.PI/8);ty-=1.4*Math.Cos(gaze*Math.PI/8);}
   long tick=t%4300;
   int blink=tick<4050?0:1+(int)((tick-4050)/50);
   if(palette==2)id=176;
   else if(palette==1)id=88+blink;
   else id=0;
   if(palette==2)scale+=.009*Math.Sin(t*.003);
  }else{
   double phase=elapsed/step%count[row];
   int frame=(int)phase;
   if(row==4){
    double u=Math.Min(1,phase/4);
    ty=-lift[skin][2]*Math.Sin(u*Math.PI)*Math.Sin(u*Math.PI);
    scale=1-.03*Math.Cos(2*Math.PI*u);
   }else if(row==3)ty=-5*Math.Sin(phase*Math.PI/4);
   else if(row==1||row==2)ty=-3*Math.Sin(phase*Math.PI/2);
   else if(row==5){ty=3*Math.Sin(phase*Math.PI/8);scale=1-.055*Math.Sin(phase*Math.PI/8);}
   id=skin*88+row*8+frame;
  }
  if(armed){scale=1.055;ty=2*Math.Sin(t*.006);}
  if(hovering)ty+=5+4*Math.Sin(t*.0028);
  if(falling)ty=0;
  if(t-landed<165)scale*=1-.065*impact*Math.Sin(Math.PI*(t-landed)/165);
  double follow=1-Math.Exp(-dt/42);
  dx+=(tx-dx)*follow;dy=row==4?ty:dy+(ty-dy)*follow;
  motion.X=dx*Width/192;motion.Y=dy*Height/208;
  if(dragonAt>0&&t>=dragonAt&&t-dragonAt<320)scale*=1-.06*Math.Sin(Math.PI*(t-dragonAt)/320);
  bubbles.Tick(t);
  squash.ScaleX=scale;squash.ScaleY=scale;TickNap(t);TickTrail(t);FollowMessage(t);
  ShowPose(id,p,t,dt,SpringPixels(id,t));
 }
 double aim;
 void Tick(object sender,EventArgs e){Draw();}
 void FillMenu(){
  while(ContextMenu.Items.Count>2)ContextMenu.Items.RemoveAt(2);
  Add(Lang.T("小号"),delegate{ResizePet(120);});Add(Lang.T("中号"),delegate{ResizePet(172);});Add(Lang.T("大号"),delegate{ResizePet(232);});
  Add(Lang.T("切换置顶"),delegate{Topmost=!Topmost;});Add(Lang.T("退出 Prism"),delegate{Close();});
  Add(Lang.SwitchName,delegate{
    Lang.Toggle(); if(speech!=null)speech.Close();
    Dispatcher.BeginInvoke(new Action(FillMenu));
  });
 }
 internal Prism(Profile selected){
  profile=selected;palette=profile.Palette;
   WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;
  AllowsTransparency=true;Background=Brushes.Transparent;Topmost=true;ShowInTaskbar=false;
  Width=172;Height=Width*208/192;Rect r=SystemParameters.WorkArea;
  Left=r.Right-Width-24;Top=r.Bottom-Height-12;
  LoadFrames();
  var grid=new Grid();grid.Children.Add(bubbles);grid.Children.Add(face);grid.Children.Add(napLayer);Content=grid;
  RenderOptions.SetBitmapScalingMode(grid,BitmapScalingMode.Linear);
  ContextMenu=new ContextMenu();
  identity=new MenuItem{IsEnabled=false};ContextMenu.Items.Add(identity);
  ApplyName();
  ContextMenu.Items.Add(new Separator());
  FillMenu();
  InstallSpinInput();
  PreviewMouseWheel+=(o,e)=>{if(IsMouseOver){WheelColor(e.Delta);e.Handled=true;}};
  MouseLeftButtonDown+=(o,e)=>{
   Pt raw;if(!GetCursorPos(out raw))return;
   held=true;drag=false;Touch(clock.ElapsedMilliseconds);
   down=ScreenDip(raw);hit=down-new Vector(Left,Top);prevX=Left;CaptureMouse();
  };
  MouseMove+=(o,e)=>{
   Pt raw;if(!held||!GetCursorPos(out raw))return;
   MovePet(ScreenDip(raw),Bounds(raw),clock.ElapsedMilliseconds);
  };
  MouseLeftButtonUp+=(o,e)=>{
   if(!held)return;
   bool moved=drag;held=drag=false;ReleaseMouseCapture();
   if(moved)FinishDrag(clock.ElapsedMilliseconds);else Tap(clock.ElapsedMilliseconds);
  };
  LostMouseCapture+=delegate{if(held&&drag)FinishDrag(clock.ElapsedMilliseconds);held=drag=false;};
  KeyDown+=(o,e)=>{if(e.Key==Key.Escape)Close();};

  Loaded+=delegate{
   Point center=PointToScreen(new Point(Width/2,Height/2));
   area=Bounds(new Pt{X=(int)center.X,Y=(int)center.Y});Clamp();Touch(clock.ElapsedMilliseconds);
   Play(firstGreeting?3:0);StartGreetings("Gift-v1");CompositionTarget.Rendering+=Tick;
  };
  Closed+=delegate{CompositionTarget.Rendering-=Tick;};
 }
}
