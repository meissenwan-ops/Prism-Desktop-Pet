using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Media.Imaging;
using System.Windows.Media;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Automation.Peers;


class Verify {
 static string Root {get{return AppDomain.CurrentDomain.BaseDirectory;}}
 public static void Save(BitmapSource picture,string title){
  var enc=new PngBitmapEncoder();enc.Frames.Add(BitmapFrame.Create(picture));
  using(var s=File.Create(Path.Combine(Root,title+".png")))enc.Save(s);
 }
 public static void Capture(Window w,string title){
  w.UpdateLayout();
  var ui=(FrameworkElement)w.Content;
  var b=new RenderTargetBitmap((int)Math.Ceiling(ui.ActualWidth),(int)Math.Ceiling(ui.ActualHeight),96,96,PixelFormats.Pbgra32);
  b.Render(ui);Save(b,title);
 }
 public static void Watch(Welcome w){
  w.ContentRendered+=delegate{Capture(w,"welcome");};
  w.AddHandler(Button.ClickEvent,new RoutedEventHandler(delegate(object sender,RoutedEventArgs e){
   var element=e.OriginalSource as Button;
   if(element!=null&&AutomationProperties.GetAutomationId(element)=="Continue")
    w.Dispatcher.BeginInvoke(DispatcherPriority.ContextIdle,new Action(delegate{if(w.IsVisible)Capture(w,"review");}));
  }));
 }
 public static int Run(Application app){
  Profile.Folder=Path.Combine(Root,"legacy-"+Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(Profile.Folder);
  using(var mem=new MemoryStream()){
   using(var w=new BinaryWriter(mem,Encoding.UTF8,true)){
    w.Write((byte)1);w.Write("Old");w.Write(2);w.Write(-46);
   }
   var data=ProtectedData.Protect(mem.ToArray(),Encoding.UTF8.GetBytes("PrismCompanion.Gift.1"),DataProtectionScope.CurrentUser);
   File.WriteAllBytes(Path.Combine(Profile.Folder,"adoption.dat"),data);
  }
  var older=Profile.Read();
  Prism.Check(older.Name=="Old"&&older.Palette==2&&older.HueFor(0)==-46&&older.HueFor(1)==-46&&older.HueFor(2)==-46);
  Prism.Check(Coat.Samples().Length==3);
  Prism.Check(!Profile.ValidName("  ")&&!Profile.ValidName("1234567890123")&&Profile.ValidName("小海棠"));
  for(int k=0;k<3;k++){
   Profile.Folder=Path.Combine(Root,"case-"+Guid.NewGuid().ToString("N"));
   Prism.Check(Profile.Read()==null);
   var p=Profile.Create("小海棠",k,new[]{42,14,-14});
   bool refused=false;
   try{Profile.Create("二次",0,new[]{59,59,59});}catch(IOException){refused=true;}
   Prism.Check(refused);
   p=Profile.Read();
   Prism.Check(p.Palette==k&&p.HueFor(k)==(42-k*28)&&p.HueFor(0)==42&&p.HueFor(2)==-14&&p.Name=="小海棠");
   var pet=new Prism(p);pet.Opacity=.01;pet.Topmost=false;pet.Show();pet.RunChecks(k);pet.Close();
   var before=File.ReadAllBytes(Path.Combine(Profile.Folder,"adoption.dat"));before[0]^=8;
   File.WriteAllBytes(Path.Combine(Profile.Folder,"adoption.dat"),before);
   bool bad=false;try{Profile.Read();}catch(Exception){bad=true;}
   Prism.Check(bad);
  }
  File.WriteAllText(Path.Combine(Root,"pass.txt"),"PASS: naming, lock, rename, reload, damaged data, 3 palettes, gestures, drop, both long-haired dragons, automatic return, restored palette, bubbles & blinks, 09:30 and 17:45, weekends, duplicates, hover translation, fades, drag trail, eye tracking four directions on six pets, blue rabbit tail, bidirectional 96-frame rotation, resume, hold, return, restored gaze, four-form cycle, drowsy gaze, sleep and wake.");
  return 0;
 }
}
partial class Prism {
 void CheckTrail(){
  double left=Left,top=Top;
  Top=area.Top+area.Height*.36;
  Left=area.Left+area.Width*.3;
  long t=clock.ElapsedMilliseconds;
  held=drag=true;
  TickTrail(t);
  for(int i=1;i<=34;i++){
   Left+=8;Top-=1.5;
   TickTrail(t+i*16);
  }
  Check(TrailWindow!=null&&TrailWindow.IsVisible);
  Check(TrailClickThrough&&VisibleTrailBubbles>0);
  Check(!TrailWindow.ShowActivated&&!TrailWindow.ShowInTaskbar);
  Verify.Capture(TrailWindow,"drag");
  held=drag=false;TickTrail(t+560);
  Check(VisibleTrailBubbles>0);
  TickTrail(t+3000);
  Check(VisibleTrailBubbles==0&&(TrailWindow==null||!TrailWindow.IsVisible));
  Top=top;Left=left;Touch(clock.ElapsedMilliseconds);
 }
 void TestHello(){
  CompositionTarget.Rendering-=Tick;
  var folder=System.IO.Path.Combine(Profile.Folder,"notices");
  var plan=new GreetingPlan(folder);
  var monday=new DateTime(2026,12,21,9,30,0);
  Check(plan.Due(monday.AddSeconds(-1))==null);
  Check(plan.Due(monday.AddHours(1))!=null);
  Check(plan.Due(monday.Date.AddHours(12))==null);
  var first=plan.Due(monday);
  Check(first!=null&&first.Spanish&&first.Text.StartsWith("¡"));
  plan.Shown(monday,first);
  plan=new GreetingPlan(folder);
  Check(plan.Due(monday.AddMinutes(10))==null);
  Check(plan.Due(monday.AddDays(1))!=null);
  Check(plan.Due(monday.AddDays(-1))!=null);
  var end=monday.Date.AddHours(17).AddMinutes(45);
  Check(plan.Due(end.AddSeconds(-1))==null&&plan.Due(end.AddMinutes(15))==null);
  Check(plan.Due(end.AddDays(-1))==null&&plan.Due(end.AddDays(-2))==null);
  Check(plan.Due(end.AddDays(4))!=null&&plan.Due(end.AddMinutes(14))!=null);
  var late=plan.Due(end);
  Check(late!=null&&!late.Spanish);
  plan.Shown(end,late);Check(new GreetingPlan(folder).Due(end)==null);
  var left=Left;var top=Top;
  Left=area.Left+40;Top=area.Bottom-Height-22;
  var scheduled=reminders;
  reminders=new GreetingPlan(System.IO.Path.Combine(Profile.Folder,"simulated-day"));
  OfferGreeting(monday.AddSeconds(-1));Check(speech==null);
  OfferGreeting(monday);Check(speech!=null);
  var c=speech;
  Check(!c.ShowActivated&&c.Top<Top&&c.Left>=area.Left);
  c.Advance(50,false);c.Advance(450,false);
  if(!c.IsMouseOver)Check(c.Caption=="");
  Verify.Capture(c,"hola");
  c.RaiseEvent(new System.Windows.Input.MouseEventArgs(System.Windows.Input.Mouse.PrimaryDevice,Environment.TickCount){RoutedEvent=UIElement.MouseEnterEvent});
  Check(c.Caption==first.Translation);
  Verify.Capture(c,"chinese");
  c.Advance(1000,true);Check(c.Caption==first.Translation);
  c.Advance(1500,false);if(!c.IsMouseOver)Check(c.Caption!=first.Translation);
  c.Advance(14900,false);if(c.Opacity>=1||c.Opacity<=0)throw new Exception("wrong opacity "+c.Opacity+" at "+c.Started);
  c.Advance(15050,false);Check(speech==null);
  Top=area.Top;Left=area.Right-Width;
  OfferGreeting(monday.AddMinutes(1));Check(speech==null);
  OfferGreeting(end.AddDays(-1));Check(speech==null);
  OfferGreeting(end);Check(speech!=null);c=speech;
  Check(c.Top>Top&&c.Left+c.Width<=area.Right+.5);
  c.Advance(0,false);c.Advance(250,false);
  Verify.Capture(c,"leaving");
  c.Advance(11000,false);Check(speech==null);
  OfferGreeting(end.AddMinutes(2));Check(speech==null);
  reminders=scheduled;
  Left=left;Top=top;
  for(int i=0;i<8;i++){
   var item=plan.Due(monday.AddDays(i+1));
   Say(item);c=speech;c.Advance(0,true);c.Advance(400,true);
   Verify.Capture(c,"morning-"+i);
   c.Advance(15001,false);Check(speech==null);
  }
 }
 void TestGaze(int id,string label){
  Check(Sockets(id)!=null&&sprites[id]!=null);
  EyePair pair=Sockets(id);
  var sets=new uint[4][];
  uint[] baseline=new uint[N];sprites[id].CopyPixels(baseline,768,0);
  Point[] targets={new Point(-1500,Height*.64),new Point(1500,Height*.64),new Point(Width/2,-1200),new Point(Width/2,1350)};
  for(int n=0;n<targets.Length;n++){
   for(int j=0;j<25;j++)LookAt(id,targets[n],clock.ElapsedMilliseconds,17);
   Check(displayed==id&&face.Source==eyeSurface);
   if(n==0)Check(renderX<-.96);
   if(n==1)Check(renderX>.96);
   if(n==2)Check(renderY<-.96);
   if(n==3)Check(renderY>.96);
   sets[n]=new uint[N];
   ((BitmapSource)face.Source).CopyPixels(sets[n],768,0);
   Verify.Save((BitmapSource)face.Source,label+"-"+n);
  }
  for(int j=0;j<4;j+=2){
   int changedL=0,changedR=0;
   for(int p=0;p<N;p++){
    if(sets[j][p]==sets[j+1][p])continue;
    int x=p%192,y=p/192;
    if(Math.Abs(x-pair.lx)<=pair.radiusX&&Math.Abs(y-pair.ly)<=pair.radiusY)changedL++;
    else if(Math.Abs(x-pair.rx)<=pair.rightWidth&&Math.Abs(y-pair.ry)<=pair.rightHeight)changedR++;
    else throw new Exception("Outside the eye on "+label);
   }
   Check(changedL>20&&changedR>20);
  }
  Check(Sockets(id)!=null);
  uint[] fresh=new uint[N];sprites[id].CopyPixels(fresh,768,0);
  for(int i=0;i<N;i++)Check(fresh[i]==baseline[i]);
 }
 void TestDragonGaze(int n,int id){
  Check(GazeAwake(lastTouch+16500)==1);
  Check(GazeAwake(lastTouch+18300)<.5&&GazeAwake(lastTouch+18300)>0);
  Check(GazeAwake(lastTouch+19000)==0);
  long entered=lastTouch;
  if(n==1||n==2){
   TestGaze(id,"dragon"+n);
   TestGaze(id+2,"paw"+n);
  }
  LookAt(id+3,new Point(-900,900),entered+19100,17);
  Check(face.Source==sprites[id+3]);
  for(int j=0;j<180;j++)LookAt(id+1,new Point(j%2==0?-1000:900,1400),entered+24000+17*j,17);
  Check(face.Source==sprites[id+1]&&lastTouch==entered&&lookX==0&&lookY==0);
  Touch(clock.ElapsedMilliseconds);
 }
 void TestFrontTail(){
  uint[] idle=null;
  for(int pose=0;pose<=4;pose++){
   var frame=pose==4?turns[0]:sprites[puffBase+pose];
   if(pose==4)frame=new TransformedBitmap(frame,new ScaleTransform(.5,.5));
   var px=new uint[N];frame.CopyPixels(px,768,0);
   if(pose==0)idle=px;
   // Outside the right cheek, above the dangling foot. Without a tail
   // the old front sprites cover at most 2 pixels here, the turntable 39.
   int solid=0,blue=0,cord=0;
   for(int y=135;y<=160;y++)for(int x=142;x<=165;x++){
    int p=y*192+x;
    if(pose==1)Check(px[p]==idle[p]);
    uint c=px[p];if((c>>24)<220)continue;
    solid++;
    int r=(byte)(c>>16),g=(byte)(c>>8),b=(byte)c;
    if(b>=145&&b>=r+24&&g>r+10)blue++;
   }
   if(blue<75||blue*4<solid*3)throw new Exception("Front tail missing or not blue, pose "+pose);
   // The right foot cord next to the new tail must remain visible.
   for(int y=155;y<=173;y++)for(int x=101;x<=137;x++){
    uint c=px[y*192+x];int r=(byte)(c>>16);
    if((c>>24)>=192&&r>=90&&Math.Abs((byte)c-r)<14)cord++;
   }
   Check(cord>=15);
  }
 }
 void TestTurn(long t){
  double x=Left,y=Top;
  BeginSpin(0,t);UpdateSpin(3,t+20);
  Check(!EndSpin(t+25)&&SpinFrame(t+25)==-1);
  BeginSpin(0,t+30);UpdateSpin(60,t+100);
  Check(SpinFrame(t+100)==24);
  UpdateSpin(120,t+200);Check(SpinFrame(t+200)==48);
  UpdateSpin(240,t+300);Check(SpinFrame(t+300)==0);
  for(int i=0;i<96;i++){
   UpdateSpin(240+i*2.5,t+400+i);
   Check(SpinFrame(t+400+i)==i);
   prev=-1;Draw();
   Check(displayed==-1&&face.Source==turns[i]&&turns[i].IsFrozen);
   if(i%24==0)Verify.Save(turns[i],"turn"+i);
  }
  UpdateSpin(-60,t+600);Check(EndSpin(t+600)&&SpinFrame(t+700)==72);
  BeginSpin(150,t+800);UpdateSpin(90,t+900);
  Check(EndSpin(t+900)&&SpinFrame(t+3900)==48);
  Check(SpinFrame(t+4160)==24&&SpinFrame(t+4420)==-1);
  Check(!spinDown&&!spinVisible&&!drag&&!held&&x==Left&&y==Top);
  ShowPose(puffBase,new Point(850,50),t+4500,17);
  Check(displayed==puffBase&&face.Source==detailSurface);
  Touch(t);
 }
 public void RunChecks(int k){
  foreach(int id in new[]{0,88,176,dragonBase,dragonBase+4,puffBase}){
   Check(TryDetail(id,new Point(1750,35),clock.ElapsedMilliseconds,50,SpringPixels(id,300)));
   Check(((BitmapSource)face.Source).PixelWidth==576);
  }
  Check(turns[0].PixelWidth==384);
  Check(profile.HueFor(k)==42-k*28);
  EdgeTests();if(k==0){TestHello();CheckTrail();}
  Check(Title=="Prism · 小海棠");
  if(k==2){
   int[] rr={0,1,2,3,4,5,6,7};
   foreach(int r in rr)for(int j=0;j<count[r];j++)
    Verify.Save(sprites[88+8*r+j],"pink-"+r+"-"+j);
  }
  for(int i=0;i<(k==0 ? 9 : 8);i++){
   for(int j=0;j<count[i];j++)Check(sprites[(k==0?0:88)+8*i+j]!=null);
   Play(i);start=clock.ElapsedMilliseconds-130;
   prev=-1;Draw();Check(face.Source!=null);
   if(i==0||i==3||i==5)Verify.Save((BitmapSource)face.Source,"coat"+k+"-"+i);
  }
  TestGaze(k==0?0:k==1?88:176,"whale"+k);
  TestGaze((k==0?0:88)+25,"wave"+k);
  TestGaze((k==0?0:88)+34,"jump"+k);
  Play(0);long t=clock.ElapsedMilliseconds;
  Tap(t);Check(action==3);Tap(t+160);Check(action==4);Tap(t+320);Check(form==1);
  for(int n=1;n<=2;n++){
   Check(form==n&&palette==k);
   for(int pose=0;pose<4;pose++){
    int id=dragonBase+(n-1)*4+pose;
    Check(sprites[id]!=null);if(k==0)Verify.Save(sprites[id],"d"+n+"-"+pose);
   }
   dragonAt=lastTouch=clock.ElapsedMilliseconds;prev=-1;Draw();
   Check(displayed==dragonBase+(n-1)*4);
   if(k==0){
    bubbles.Tick(3500);Verify.Capture(this,"pet-"+n);
    var canvas=(Grid)Content;
    canvas.Background=new SolidColorBrush(n==1?Color.FromRgb(225,172,181):Color.FromRgb(40,50,87));
    bubbles.Pop(3500);bubbles.Tick(4110);
    Verify.Capture(this,"desktop-"+n);
    canvas.Background=null;
   }
   if(k==0)TestDragonGaze(n,dragonBase+(n-1)*4);
   dragonAt=lastTouch=clock.ElapsedMilliseconds;
   long baseTime=dragonAt;
   double vx=0,vy=0,rescale=1;
   int startId=dragonBase+4*(n-1);
   Check(DragonPose(baseTime+4100,ref vx,ref vy,ref rescale)==startId+1);
   Check(DragonPose(baseTime+21000,ref vx,ref vy,ref rescale)==startId+3);
   Check(DragonPose(baseTime+24000,ref vx,ref vy,ref rescale)==startId+1);
   Check(Blink(4020)==0&&Blink(4060)==3&&Blink(4100)==1&&Blink(4200)==3&&Blink(4300)==0);
   Check(Blink(7910)==1&&Blink(11500)==1&&Blink(16400)==1);
   lastTouch=clock.ElapsedMilliseconds-24300;prev=-1;Draw();Check(napLayer.HasPuff&&displayed==startId+1);
   if(k==0)Verify.Capture(this,"sleep-"+n);
   lastTouch=clock.ElapsedMilliseconds-25700;prev=-1;Draw();Check(napLayer.HasPuff);
   if(k==0)Verify.Capture(this,"puff-"+n);
   lastTouch=clock.ElapsedMilliseconds-28000;prev=-1;Draw();Check(!napLayer.HasPuff);
   lastTouch=clock.ElapsedMilliseconds-31750;prev=-1;Draw();Check(napLayer.HasPuff);
   lastTouch=clock.ElapsedMilliseconds;prev=-1;Draw();Check(!napLayer.HasPuff);
   lastTouch=baseTime;
   Check(DragonPose(baseTime+19700,ref vx,ref vy,ref rescale)==startId+1);
   pawUntil=baseTime+25000;
   Check(DragonPose(baseTime+24500,ref vx,ref vy,ref rescale)==startId+2);
   t+=1000;Tap(t);Tap(t+170);Tap(t+340);
  }
  Check(puff&&!dragon&&palette==k&&form==3);
  if(k==0){TestTurn(t+340);TestFrontTail();}
  for(int n=0;n<4;n++){
   int id=puffBase+n;
   Check(sprites[id]!=null);
   if(k==0){
    Verify.Save(sprites[id],"puffball-"+n);
    if(n!=1)TestGaze(id,"look-puff-"+n);
    else Check(Sockets(id)==null);
   }
  }
  long entered=t+340;
  Idle(entered+91000);
  Check(puff&&form==3&&palette==k);
  double puffX=0,puffY=0,puffScale=1;
  Check(PuffPose(entered+100,0,0,ref puffX,ref puffY,ref puffScale)==puffBase);
  Check(PuffPose(entered+3700,0,0,ref puffX,ref puffY,ref puffScale)==puffBase+1);
  t=entered+1500;
  Tap(t);Check(action==3);
  Check(PuffPose(t,action,90,ref puffX,ref puffY,ref puffScale)==puffBase+2);
  Tap(t+180);Check(action==4);
  Check(PuffPose(t+180,action,210,ref puffX,ref puffY,ref puffScale)==puffBase+3);
  Tap(t+340);Check(form==0&&!puff&&!dragon&&palette==k);
  ChangeForm(2,t);Idle(t+90001);Check(form==0&&palette==k);
  prev=-1;Draw();Check(displayed<dragonBase);
  bubbles.Tick(3500);Verify.Capture(this,"whale-"+k);
  int initial=palette;
  for(int j=0;j<3;j++){
   WheelColor(120);Check(palette==(initial+j+1)%3);
   prev=-1;Draw();Check(face.Source!=null&&form==0);
  }
  Check(palette==initial);
  ChangeForm(1,t);WheelColor(120);Check(form==1&&palette==initial);
  ChangeForm(2,t);Check(dragon);ChangeForm(3,t);Check(puff && speech!=null && speech.SpinHint);
  BeginSpin(0,t);UpdateSpin(60,t+80);Check(speech==null);EndSpin(t+120);
  ChangeForm(0,t);Check(speech==null);
 }
}
