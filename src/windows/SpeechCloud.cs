using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Interop;
using System.Windows.Automation;

// A non-activating, owned speech bubble. No tray or system notifications.
sealed class SpeechCloud : Window {
 readonly PetMessage item;
 public bool SpinHint {get;set;}
 readonly TextBlock note;
 readonly Canvas surface;
 readonly System.Windows.Shapes.Path tail;
 readonly double boxHeight;
 readonly Border card;
 long opened=-1,keepUntil=-1;
 bool under,translated;
 double tailCenter=-1;
 static SolidColorBrush ColorOf(byte r,byte g,byte b) {
  var bsh=new SolidColorBrush(Color.FromRgb(r,g,b));bsh.Freeze();return bsh;
 }
 static Image Symbol(bool sunrise){
  var group=new DrawingGroup();
  using(var dc=group.Open()){
   var ink=sunrise?ColorOf(245,161,51):ColorOf(118,104,207);
   dc.DrawEllipse(sunrise?ColorOf(255,242,214):ColorOf(237,233,255),null,new Point(16,16),16,16);
   if(sunrise){
    var pen=new Pen(ink,1.6){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
    for(int j=0;j<8;j++){
     double v=j*Math.PI/4,dx=Math.Cos(v),dy=Math.Sin(v);
     dc.DrawLine(pen,new Point(16+7.5*dx,16+7.5*dy),new Point(16+10*dx,16+10*dy));
    }
    dc.DrawEllipse(ink,null,new Point(16,16),5.4,5.4);
    dc.DrawEllipse(Brushes.White,null,new Point(14.5,14),1.1,1.1);
   }else{
    dc.DrawGeometry(ink,null,Geometry.Parse("M 14,6 C 2,10 6,28 19,25 Q 24,24 26,18 C 17,21 11,15 14,6 Z"));
    dc.DrawGeometry(ColorOf(227,158,54),null,Geometry.Parse("M 21,6 Q 21,11 26,11 Q 21,11 21,16 Q 21,11 16,11 Q 21,11 21,6 Z"));
   }
  }
  group.Freeze();
  return new Image{Width=32,Height=32,Source=new DrawingImage(group)};
 }
 static TextBlock Label(string text,double size,bool bold) {
  return new TextBlock{
   Text=text,FontSize=size,FontWeight=bold?FontWeights.SemiBold:FontWeights.Normal,
   Foreground=ColorOf(46,51,94),FontFamily=new FontFamily("Segoe UI, Microsoft YaHei UI"),
   TextWrapping=TextWrapping.NoWrap
  };
 }
 public SpeechCloud(Window owner,PetMessage message) {
  item=message;
  Owner=owner;ShowActivated=false;ShowInTaskbar=false;Focusable=false;
  ResizeMode=ResizeMode.NoResize;WindowStyle=WindowStyle.None;AllowsTransparency=true;
  Topmost=owner.Topmost;Background=Brushes.Transparent;
  Title=item.Text;
  WindowStartupLocation=WindowStartupLocation.Manual;
  Opacity=0;
  UseLayoutRounding=true;
  SourceInitialized+=delegate{((HwndSource)PresentationSource.FromVisual(this)).AddHook(NoActivate);};
  var line=Label(item.Text,item.Spanish?16:15,true);
  var words=new StackPanel{VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(11,0,0,0)};
  words.Children.Add(line);
  if(item.Spanish){
   note=Label(item.Translation,13,false);
   note.Margin=new Thickness(0,3,0,0);
   note.Foreground=ColorOf(91,110,152);
   AutomationProperties.SetAutomationId(note,"Translation");
   words.Children.Add(note);
  }
  var row=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
  row.Children.Add(Symbol(item.Spanish));row.Children.Add(words);
  row.Measure(new Size(double.PositiveInfinity,double.PositiveInfinity));
  double contentWidth=row.DesiredSize.Width;
  if(note!=null)note.Visibility=Visibility.Collapsed;
  boxHeight=item.Spanish?67:53;
  Width=Math.Ceiling(contentWidth)+54;Height=boxHeight+28;
  var white=ColorOf(251,252,255);
  card=new Border{
   Width=Width-18,Height=boxHeight,Background=white,BorderBrush=ColorOf(220,225,250),BorderThickness=new Thickness(1),
   Padding=new Thickness(14,0,13,0),CornerRadius=new CornerRadius(18),Child=row,
   Effect=new DropShadowEffect{BlurRadius=10,ShadowDepth=2,Direction=270,Opacity=.18,Color=Color.FromRgb(58,56,119)}
  };
  tail=new System.Windows.Shapes.Path{Fill=white,Stroke=card.BorderBrush,StrokeThickness=1};
  surface=new Canvas{Width=Width,Height=Height};
  surface.Children.Add(card);Canvas.SetLeft(card,9);Canvas.SetTop(card,14);
  surface.Children.Add(tail);
  Content=surface;
  MouseEnter+=delegate{Translate(true);};
  MouseLeftButtonDown+=delegate{Close();};
 }
 static IntPtr NoActivate(IntPtr hwnd,int msg,IntPtr wParam,IntPtr lParam,ref bool handled) {
  if(msg==0x21){handled=true;return new IntPtr(3);}
  return IntPtr.Zero;
 }
 void Translate(bool show){
  if(note==null||translated==show)return;
  translated=show;
  note.Visibility=show?Visibility.Visible:Visibility.Collapsed;
  FitCard();
 }
 void FitCard(){
  card.Height=translated?boxHeight:53;
  // Expand away from the pet, leaving the pointer fixed on the desktop.
  Canvas.SetTop(card,under?14:14+boxHeight-card.Height);
 }
 public void Anchor(Window pet, Rect area){
  double center=pet.Left+pet.Width*.5;
  double x=Math.Round(Math.Max(area.Left,Math.Min(center-Width/2,area.Right-Width)));
  double y=Math.Round(pet.Top-Height+pet.Height*.12);
  bool below=y<area.Top;
  if(below)y=Math.Min(area.Bottom-Height,Math.Round(pet.Top+pet.Height-6));
  if(Left!=x)Left=x;
  if(Top!=y)Top=y;
  if(Topmost!=pet.Topmost)Topmost=pet.Topmost;
  double tip=Math.Round(Math.Max(36,Math.Min(Width-36,center-x)));
  if(tip!=tailCenter||under!=below){
   under=below;tailCenter=tip;FitCard();
   tail.Data=Geometry.Parse(below?"M 0,9 L 9,0 L 18,9":"M 0,0 L 9,9 L 18,0");
   Canvas.SetLeft(tail,tip-9);Canvas.SetTop(tail,below?6:boxHeight+13);
  }
 }
 public void Advance(long t,bool overPet){
  if(opened<0)opened=t;
  if(item.Spanish){
   if(overPet||IsMouseOver)keepUntil=t+300;
   Translate(t<keepUntil);
  }
  long age=t-opened;
  int life=SpinHint?5800:item.Spanish?15000:11000;
  if(age>=life){Close();return;}
  double u=Math.Max(0,Math.Min(1,Math.Min(age/190.0,(life-age)/450.0)));
  double opacity=u*u*(3-2*u);
  if(Opacity!=opacity)Opacity=opacity;
 }
#if CHECK
 internal long Started{get{return opened;}}
 internal string Caption{get{return note==null||!translated?"":note.Text;}}
#endif
}
