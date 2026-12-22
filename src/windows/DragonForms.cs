using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Prism {
 readonly Bubbles bubbles=new Bubbles();
 readonly NapLayer napLayer=new NapLayer();
 const int DrowsyAfter=19000, SleepAfter=23000;
 // Merely tracking the pointer must never reset this clock. A tap or
 // dragging the animal wakes it, even when the user keeps holding it.
 long RestAge(long t){return held?0:Math.Max(0,t-lastTouch);}
 double GazeAwake(long t){
  if(!dragon)return 1;
  return Bubbles.Ease((DrowsyAfter-RestAge(t))/1900.0);
 }
 void TickNap(long t){
  long asleep=RestAge(t)-SleepAfter;
  if(!dragon || asleep<0 || held || drag || falling || t<pawUntil){
   napLayer.Hide();
   return;
  }
  double mouthX=form==1?71.5:73;
  // Face transform is anchored at (.5, .96). Follow the same breathing and hovering.
  double x=96+(mouthX-96)*squash.ScaleX+dx;
  double y=199.68+(149-199.68)*squash.ScaleY+dy;
  napLayer.Tick(asleep,x,y);
 }
 // The selected whale palette is independent of the temporary creature.
 int form=0;
 bool dragon { get { return form==1||form==2; } }

 void HideSpinHint(){
  if(speech!=null&&speech.SpinHint)speech.Close();
 }
 void ChangeForm(int next,long t){
  HideSpinHint();
  if(spinVisible||spinDown)ResetSpin();
  form=next;dragonAt=t;lastTap=-2000;taps=0;pawUntil=0;
  Touch(t);Play(0);bubbles.Pop(t);
  if(puff&&IsVisible&&speech==null){
   Say(new PetMessage("按住右键左右拖我，试试转 360°！"));
   speech.SpinHint=true;
  }
 }
 // Preserve the resting silhouette when a blink switches cells in the atlas.
 // Only the two eye regions move. Feather a narrow border on these opaque patches.
 static void CopyEye(uint[] target,uint[] source,int left,int top,int width,int height){
  for(int row=0;row<height;row++)for(int col=0;col<width;col++){
   int p=(top+row)*192+left+col;
   int margin=Math.Min(Math.Min(row,height-row-1),Math.Min(col,width-col-1));
   if(margin>=3){target[p]=source[p];continue;}
   int weight=margin+1;
   uint combined=0;
   for(int bit=0;bit<32;bit+=8){
    int a=(byte)(target[p]>>bit),b=(byte)(source[p]>>bit);
    combined|=(uint)((a*(4-weight)+b*weight+2)/4)<<bit;
   }
   target[p]=combined;
  }
 }
 static int Blink(long age){
  // A short closure and a softer reopening at nonuniform intervals.
  int beat=(int)(age%19000);
  int elapsed=beat-(beat>=16340?16340:beat>=11420?11420:beat>=7850?7850:4030);
  if(elapsed<0||elapsed>=224)return 0;
  return elapsed<53||elapsed>=143?3:1;
 }
 void LoadDragons(){
  for(int kind=0;kind<2;kind++){
   var sheet=Coat.Load(kind==0?"boy":"girl");
   if(sheet.PixelWidth!=1254||sheet.PixelHeight!=1254)throw new InvalidOperationException("Missing dragon poses");
   uint[] rest=null;
   for(int pose=0;pose<4;pose++){
    var tile=new CroppedBitmap(sheet,new Int32Rect(pose%2*627,pose/2*627,627,627));
    // Keep the paws registered while blinking. Lift the waving pose off the baseline.
    const int side=174;
    var small=new TransformedBitmap(tile,new ScaleTransform(side/627.0,side/627.0));
    var img=new FormatConvertedBitmap(small,PixelFormats.Pbgra32,null,0);
    int top=pose==2?29:(pose==3?44:45);
    int left=(192-img.PixelWidth)/2;
    var pixels=new uint[N];
    img.CopyPixels(new Int32Rect(0,0,img.PixelWidth,Math.Min(208-top,img.PixelHeight)),pixels,768,top*192+left);
    if(pose==0)rest=pixels;
    else if(pose==1||pose==3){
     uint[] eyePose=pixels;
     pixels=(uint[])rest.Clone();
     CopyEye(pixels,eyePose,42,129,27,22);
     CopyEye(pixels,eyePose,71,116,29,26);
    }
    Cache(dragonBase+kind*4+pose,pixels);
   }
  }
 }
 int DragonPose(long t,ref double tx,ref double ty,ref double scale){
  long quiet=RestAge(t);

  int pose=0;
  if(t<pawUntil){
   pose=2;
   double u=Math.Max(0,1-(pawUntil-t)/1080.0);
   ty-=4.6*Math.Sin(u*Math.PI);
   tx+=1.35*Math.Sin(4*u*Math.PI)*Math.Sin(Math.PI*u);
  } else if(quiet>=SleepAfter)pose=1;
  else if(quiet>=DrowsyAfter){
   // A slow blink and a small nod before the final, sustained closure.
   long sleepy=quiet-DrowsyAfter;
   pose=sleepy>=500&&sleepy<950?1:3;
   ty+=1.35*(Bubbles.Ease(sleepy/760.0)-Bubbles.Ease((sleepy-840)/890.0));
  }
  else pose=Blink(quiet);
  double breath=Math.Sin(t*.00265-Math.Max(0,quiet-SleepAfter)*.001);
  ty+=breath*.78;
  scale+=breath*.005;
  if(drag)ty-=4;
  else if(t<glance&&quiet<DrowsyAfter&&t>=pawUntil){
   double attention=GazeAwake(t);
   tx+=attention*1.8*Math.Sin(gaze*Math.PI/8);ty-=attention*1.5*Math.Cos(gaze*Math.PI/8);
  }
  return dragonBase+(form-1)*4+pose;
 }
}
