using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Prism {
 const int puffBase=dragonBase+8;
 bool puff {get{return form==3;}}
 static readonly EyePair[] puffEyes={
  new EyePair(80.8,115,107.5,115,12.8,12.8),
  null,
  new EyePair(81.7,107.4,108.6,112.4,12.8,12.8),
  new EyePair(81.2,115.6,109.6,113.5,12.8,12.8)
 };
 // The two black beads sit off-centre in the source photograph.
 static readonly Point[] beads={
  new Point(84.35,115.31),new Point(105.36,114.87),
  new Point(),new Point(),
  new Point(86.11,108.34),new Point(106.82,112.18),
  new Point(84.98,115.68),new Point(107.49,113.31)
 };
 // Hide the neutral pompom baked into the source. The new curved tail
 // is rendered behind the original body, matching the first turntable view.
 // Bounds are in the 192 x 208 pose. The blink reuses the resting outline.
 static readonly Int32Rect[] sideTail={
  new Int32Rect(122,130,44,38),Int32Rect.Empty,
  new Int32Rect(113,135,48,38),new Int32Rect(126,129,42,35)
 };
 static void OccludeSideTail(uint[] pixels,int pose){
  Int32Rect box=sideTail[pose];
  for(int y=box.Y;y<box.Y+box.Height;y++){
   // The jumping pose's white foot cord slopes across the lower corner.
   int left=box.X+(pose==3?Math.Max(0,y-156):0);
   for(int x=left;x<box.X+box.Width;x++){
    int i=y*192+x;
    uint c=pixels[i];
    // Blue minus red separates blue strands from the old neutral pompom.
    // Use premultiplied channels so wisps fade without a white fringe.
    int blue=(byte)c-(byte)(c>>16);
    if(blue>=32)continue;
    pixels[i]=blue<=12?0u:Lerp(0u,c,(uint)((blue-12)*256/20));
   }
  }
 }
 static void PlaceTail(uint[] pixels,uint[] tail,int pose){
  // The waving pose leans left. When the feet lift, the tuft lifts slightly too.
  int dx=pose==2?-3:pose==3?1:0,dy=pose==2?4:pose==3?-3:0;
  for(int y=0;y<208;y++)for(int x=0;x<192;x++){
   uint back=tail[y*192+x];
   if(back==0||(uint)(x+dx)>=192||(uint)(y+dy)>=208)continue;
   int i=(y+dy)*192+x+dx;
   uint a=pixels[i]>>24;
   // Premultiplied source-over keeps fine flyaway strands on top of the tuft.
   if(a<255)pixels[i]+=Lerp(0,back,((255-a)*256+127)/255);
  }
 }
 void LoadPuff(){
  LoadTurns();
  var tailImage=Coat.Load("tail");
  if(tailImage.PixelWidth!=192||tailImage.PixelHeight!=208)throw new InvalidOperationException("Unexpected tail layer");
  var tail=new uint[N];
  new FormatConvertedBitmap(tailImage,PixelFormats.Pbgra32,null,0).CopyPixels(tail,768,0);
  var sheet=Coat.Load("puff");
  if(sheet.PixelWidth!=1254||sheet.PixelHeight!=1254)throw new InvalidOperationException("Unexpected puffball sheet");
  int[] xs={66,669,66,670},tops={21,21,18,28};
  uint[] resting=null;
  for(int pose=0;pose<4;pose++){
   var tile=new CroppedBitmap(sheet,new Int32Rect(xs[pose],pose/2*627,520,620));
   var scaled=new TransformedBitmap(tile,new ScaleTransform(.30,.30));
   var image=new FormatConvertedBitmap(scaled,PixelFormats.Pbgra32,null,0);
   uint[] pixels=new uint[N];
   image.CopyPixels(new Int32Rect(0,0,156,Math.Min(186,208-tops[pose])),pixels,768,tops[pose]*192+18);
   if(pose!=1){OccludeSideTail(pixels,pose);PlaceTail(pixels,tail,pose);}
   if(pose==0)resting=pixels;
   if(pose==1){
    // Match the resting outline exactly across a blink.
    var closed=pixels;pixels=(uint[])resting.Clone();
    CopyEye(pixels,closed,62,95,66,40);
   }
   Cache(puffBase+pose,pixels);
  }
 }
 int PuffPose(long t,int row,long elapsed,ref double tx,ref double ty,ref double scale){
  int pose=0;
  double breath=Math.Sin(t*.0028);
  ty=breath*1.55;scale+=breath*.006;
  if(row==4){
   double p=Math.Min(1,Math.Max(0,elapsed/540.0));
   double arc=Math.Sin(p*Math.PI);
   ty-=25*arc;scale+=.017*arc;
   if(p>.09&&p<.91)pose=3;
  }else if(row==3){
   double p=Math.Min(1,Math.Max(0,elapsed/336.0));
   pose=2;tx=2.5*Math.Sin(p*2*Math.PI);ty-=5*Math.Sin(p*Math.PI);
  }else if(drag||row==1||row==2){
   pose=3;ty-=2;tx=1.3*Math.Sin(t*.011);
  }else if(row==5){
   pose=1;scale-=.024*Math.Sin(Math.Max(0,elapsed)*Math.PI/2800);
  }else if(row==6){
   pose=2;ty-=1.8*Math.Sin(t*.008);
  }else{
   long clockTime=Math.Max(0,t-dragonAt);
   int beat=(int)(clockTime%13100);
   if((beat>=3620&&beat<3770)||(beat>=8360&&beat<8500)||(beat>=11200&&beat<11330))pose=1;
   if(t<glance){tx+=1.5*Math.Sin(gaze*Math.PI/8);ty-=1.2*Math.Cos(gaze*Math.PI/8);}
  }
  return puffBase+pose;
 }
 uint SampleBead(double sx,double sy){
  int x=(int)sx,y=(int)sy,p=y*192+x;
  uint fx=(uint)((sx-x)*256+.5),fy=(uint)((sy-y)*256+.5);
  return Lerp(Lerp(originalEyes[p],originalEyes[p+1],fx),
              Lerp(originalEyes[p+192],originalEyes[p+193],fx),fy);
 }
 // Simulate a round bead sliding behind a fixed glossy white shell.
 // Maintain a rigid pupil silhouette, including its tiny reflected highlight.
 void MoveBead(int pose,int side,double cx,double cy,double vx,double vy){
  Point src=beads[2*pose+side];
  double aimX=cx+vx*6.7+(side==0?1.05:-1.05),aimY=cy+vy*6.25;
  for(int y=(int)cy-12;y<=cy+12;y++)for(int x=(int)cx-12;x<=cx+12;x++){
   double ox=x-src.X,oy=y-src.Y,old=ox*ox+oy*oy;
   double nx=x-aimX,ny=y-aimY,dist=nx*nx+ny*ny;
   int i=y*192+x;
   uint c=originalEyes[i];
   if(old<27.04){
    // Continue the white shell's shading across the original pupil.
    uint l=SampleBead(src.X-5.7,y),r=SampleBead(src.X+5.7,y);
    uint white=Lerp(l,r,(uint)(128+ox*22));
    c=Lerp(c,white,(uint)(256*Bubbles.Ease((27.04-old)/8.0)));
   }
   if(dist<23.04){
    uint black=SampleBead(src.X+nx,src.Y+ny);
    c=Lerp(c,black,(uint)(256*Bubbles.Ease((23.04-dist)/6.8)));
   }
   looking[i]=c;
  }
 }
 void LookPuff(int id,EyePair pair,double vx,double vy){
  MoveBead(id-puffBase,0,pair.lx,pair.ly,vx,vy);
  MoveBead(id-puffBase,1,pair.rx,pair.ry,vx,vy);
 }
}
