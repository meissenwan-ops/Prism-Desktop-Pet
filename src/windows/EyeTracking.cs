using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

// Eye sockets are in the original 192x208 pose, including the lift offset of a jump.
// Only the iris region is sampled. The surrounding lid, coat and hair remain fixed.
partial class Prism {
 sealed class EyePair {
  public readonly double lx,ly,rx,ry,radiusX,radiusY,rightWidth,rightHeight;
  public EyePair(double ax,double ay,double bx,double by,double width,double height,double rw=0,double rh=0){
   lx=ax;ly=ay;rx=bx;ry=by;radiusX=width;radiusY=height;
   rightWidth=rw==0?width:rw;rightHeight=rh==0?height:rh;
  }
 }
 static readonly EyePair[] springEyes=BuildWhaleEyes(true);
 static readonly EyePair[] blueEyes=BuildWhaleEyes(false);
 static readonly EyePair roseEyes=new EyePair(68.6,130.6,122.4,130.5,11.8,11.4);
 static readonly EyePair[] whiteEyes={
  new EyePair(57.5,140,82.5,129.8,5.7,3.5,5.9,4.1),null,
  new EyePair(60.6,104,86.6,97.5,5.8,3.7,6.1,4.0),null,
  new EyePair(58,139.7,83.3,128.8,6.5,4.9,6.8,5.4),null,
  new EyePair(61.3,100,90,92.6,6.4,4.7,6.5,5.1),null
 };
 static void Row(EyePair[] dst,int r,double width,double height,double rw,double rh,params int[] anchors){
  for(int p=0;p<anchors.Length;p+=4){
   if(anchors[p]!=0)dst[r*8+p/4]=new EyePair(anchors[p],anchors[p+1],anchors[p+2],anchors[p+3],width,height,rw,rh);
  }
 }
 static EyePair[] BuildWhaleEyes(bool spring){
  var a=new EyePair[88];
  if(spring){
   Row(a,0,10.7,11.2,0,0, 70,134,122,134, 70,134,121,134, 70,134,122,134,
       70,134,122,134, 71,134,122,134, 70,134,122,134);
   Row(a,1,9.5,9.8,6,8, 95,146,137,141, 95,147,137,142, 97,151,138,144, 97,147,138,141,
       98,146,139,141, 96,146,137,141, 97,151,138,144, 96,146,136,141);
   Row(a,2,5.5,8,10,10, 58,136,96,142, 59,142,96,147, 56,146,94,151, 59,143,96,148,
       60,136,99,142, 59,143,97,147, 57,147,95,151, 58,142,96,148);
   Row(a,3,10.6,11,0,0, 72,133,122,134, 72,133,123,133, 70,134,120,132, 72,134,122,133);
   Row(a,4,10.6,10.8,0,0, 71,140,122,140, 72,133,121,133, 71,131,120,131, 72,134,121,134, 70,135,120,135);
   Row(a,5,9.5,8.8,0,0, 71,136,120,136);
   a[47]=a[40];
   Row(a,6,9,8,0,0, 75,131,120,128, 74,132,118,129, 74,130,118,125, 74,125,116,119, 74,129,115,120, 77,132,119,127);
   Row(a,7,8,10,0,0, 76,136,118,136, 76,143,118,143, 76,136,116,136, 76,144,117,143, 76,136,117,136, 76,136,118,136);
   Row(a,8,9,8,0,0, 72,134,120,133, 73,137,119,147, 72,145,116,157, 77,131,129,143, 0,0,0,0, 71,132,119,132);
  }else{
   Row(a,0,11.6,11.5,0,0, 69,129,122,129, 70,126,122,126,
      0,0,0,0, 0,0,0,0, 0,0,0,0, 69,128,122,127);
   Row(a,1,8.7,10,3.8,8, 107,136,142,130, 108,138,143,132, 107,141,141,135, 106,139,139,133,
      106,137,140,131, 108,139,142,132, 108,140,142,135, 105,138,139,132);
   Row(a,2,3.4,7.4,8.5,9.2, 48,135,74,135, 44,134,70,139, 39,137,64,141, 40,136,65,140,
      49,133,75,135, 42,136,68,139, 39,139,63,143, 39,137,64,142);
   Row(a,3,11.4,11.3,0,0, 69,128,123,127, 71,127,124,127, 68,127,122,127, 69,127,123,127);
   Row(a,4,10.6,10.4,0,0, 71,137,122,137, 71,128,121,128, 70,128,121,128, 70,133,122,133, 70,136,122,136);
   for(int i=0;i<8;i++)a[40+i]=a[Math.Min(i,7-i)];
   Row(a,6,10,9,0,0, 71,127,122,122, 73,125,120,118, 72,120,119,114, 72,115,118,110, 72,117,118,113, 71,126,119,119);
   Row(a,7,9,10,0,0, 75,138,122,137, 75,140,121,138, 74,141,120,140, 75,142,121,140, 75,141,120,140, 74,139,121,137);
  }
  return a;
 }
 static EyePair Sockets(int id){
  if(id>=puffBase)return puffEyes[id-puffBase];
  if(id>=dragonBase)return whiteEyes[id-dragonBase];
  if(id==176)return roseEyes;
  return id<88?springEyes[id]:blueEyes[id%88];
 }
 readonly uint[] originalEyes=new uint[N],looking=new uint[N];
 WriteableBitmap eyeSurface;
 int sourcePose=-1;
 double lookX,lookY,renderX,renderY;
 static uint Lerp(uint a,uint b,uint w){
  uint iw=256-w;
  uint rb=((a&0x00ff00ff)*iw+(b&0x00ff00ff)*w+0x00800080)>>8;
  uint ag=(((a>>8)&0x00ff00ff)*iw+((b>>8)&0x00ff00ff)*w+0x00800080);
  return (rb&0x00ff00ff)|(ag&0xff00ff00);
 }
 void RotateEye(double cx,double cy,double rx,double ry,double vx,double vy,double inward){
  // Resting whales already look slightly toward the nose. Keep the glints
  // visible as the iris approaches the shorter, inner edge of each socket.
  double inner=rx>=8.5?Math.Max(0,inward*vx):0;
  double maxX=Math.Min(4.2,.36*rx)*(1-.46*inner);
  double maxY=Math.Min(2.70,.265*ry);
  for(int y=(int)(cy-ry);y<=cy+ry;y++){
   double ny=(y-cy)/ry;
   for(int x=(int)(cx-rx);x<=cx+rx;x++){
    double nx=(x-cx)/rx;
    double edge=1-nx*nx-ny*ny;
    if(edge<=0)continue;
    // The pupil and specular glints travel together. The rim stays put.
    double strength=Math.Min(1,edge*1.42);
    double px=x-vx*maxX*strength,py=y-vy*maxY*strength;
    int ix=(int)px,iy=(int)py,k=iy*192+ix;
    uint fx=(uint)((px-ix)*256+.5),fy=(uint)((py-iy)*256+.5);
    looking[y*192+x]=Lerp(Lerp(originalEyes[k],originalEyes[k+1],fx),
       Lerp(originalEyes[k+192],originalEyes[k+193],fx),fy);
   }
  }
 }
 void Aim(EyePair eyes,Point mouse,double dt){
  double mx=(eyes.lx+eyes.rx)*.5,my=(eyes.ly+eyes.ry)*.5;
  double ax=mouse.X*192/Width-(96+(mx-96)*squash.ScaleX+dx);
  double ay=mouse.Y*208/Height-(199.68+(my-199.68)*squash.ScaleY+dy);
  // Both eyes share the visual target. Distance softens travel near the nose.
  double inv=1/Math.Sqrt(ax*ax+ay*ay+54*54);
  double smooth=1-Math.Exp(-dt/69.0);
  lookX+=(ax*inv-lookX)*smooth;lookY+=(ay*inv-lookY)*smooth;
 }
 void LookAt(int id,Point mouse,long t,double dt,uint[] coat=null){
  EyePair eyes=Sockets(id);
  if(coat!=null&&eyeSurface==null)eyeSurface=new WriteableBitmap(192,208,96,96,PixelFormats.Pbgra32,null);
  if(eyes==null&&coat!=null){
   eyeSurface.WritePixels(new Int32Rect(0,0,192,208),coat,768,0);
   if(face.Source!=eyeSurface)face.Source=eyeSurface;
   displayed=id;sourcePose=-1;return;
  }
  if(eyes==null){
   if(displayed!=id||face.Source!=sprites[id])face.Source=sprites[id];
   if(dragon&&GazeAwake(t)==0)lookX=lookY=0;
   displayed=id;return;
  }
  Aim(eyes,mouse,dt);
  double awake=GazeAwake(t),vx=lookX*awake,vy=lookY*awake;
  if(coat==null&&id==displayed&&sourcePose==id&&face.Source==eyeSurface&&Math.Abs(renderX-vx)<.006&&Math.Abs(renderY-vy)<.006)return;
  if(eyeSurface==null)eyeSurface=new WriteableBitmap(192,208,96,96,PixelFormats.Pbgra32,null);
  if(coat!=null){
   Array.Copy(coat,originalEyes,N);Array.Copy(coat,looking,N);
   sourcePose=-1;
  }else if(id!=sourcePose){
   sprites[id].CopyPixels(originalEyes,768,0);Array.Copy(originalEyes,looking,N);
   sourcePose=id;
  }
  if(id>=puffBase)LookPuff(id,eyes,vx,vy);
  else{
   RotateEye(eyes.lx,eyes.ly,eyes.radiusX,eyes.radiusY,vx,vy,1);
   RotateEye(eyes.rx,eyes.ry,eyes.rightWidth,eyes.rightHeight,vx,vy,-1);
  }
  eyeSurface.WritePixels(new Int32Rect(0,0,192,208),looking,768,0);
  if(face.Source!=eyeSurface)face.Source=eyeSurface;
  displayed=id;renderX=vx;renderY=vy;
 }
}
