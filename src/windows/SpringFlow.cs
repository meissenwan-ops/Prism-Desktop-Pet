using System;
using System.Windows.Media.Imaging;

partial class Prism {
 // Six colour samples, one silhouette. All phases are driven by elapsed
 // milliseconds so a dropped render tick never slows the whole loop.
 const int SpringInterval=2400, SpringPeriod=6*SpringInterval;
 sealed class SpringFlow {
  readonly uint[][] keys=new uint[6][];
  readonly uint[] pose=new uint[N], output=new uint[N];
  readonly int[] indices=new int[N], reference=new int[N], coverage=new int[N];
  int count,last=-1;
  public SpringFlow(BitmapSource[] images) {
   for(int k=0;k<6;k++){
    keys[k]=new uint[N];images[k].CopyPixels(keys[k],768,0);
   }
  }
  static int Channel(int a,int b,int c,int d,int w0,int w1,int w2,int w3){
   return (a*w0+b*w1+c*w2+d*w3+2048)>>12;
  }
  static uint ClampByte(int v,int alpha){return (uint)(v<0?0:v>alpha?alpha:v);}
  static int Chroma(uint p){
   int r=(byte)(p>>16),g=(byte)(p>>8),b=(byte)p;
   return Math.Max(r,Math.Max(g,b))-Math.Min(r,Math.Min(g,b));
  }
  static double Feather(double x,double y,double rx,double ry){
   double d=x*x/(rx*rx)+y*y/(ry*ry);
   return Math.Max(0,Math.Min(1,(d-1)*1.8));
  }
  // Register the dye pattern to the current pose. Only colour differences
  // are transferred. Alpha, small strands, eyes and smile belong to the pose.
  void Prepare(int id,BitmapSource sprite){
   last=id;count=0;
   sprite.CopyPixels(pose,768,0);Array.Copy(pose,output,N);
   EyePair eyes=Sockets(id);
   int dx=eyes==null?0:(int)Math.Round((eyes.lx+eyes.rx)*.5-96);
   int dy=eyes==null?0:(int)Math.Round((eyes.ly+eyes.ry)*.5-134);
   for(int p=0;p<N;p++){
    uint src=pose[p];int alpha=(int)(src>>24);
    if(alpha<6)continue;
    int x=p%192,y=p/192,sx=x-dx,sy=y-dy;
    if(sx<0||sx>=192||sy<0||sy>=208)continue;
    int q=sy*192+sx;
    double amount=Math.Min(1,Math.Max(0,(Chroma(src)*255.0/alpha-12)/28));
    if(amount<=0)continue;
    if(eyes!=null){
     amount*=Feather(x-eyes.lx,y-eyes.ly,eyes.radiusX+2.6,eyes.radiusY+2);
     amount*=Feather(x-eyes.rx,y-eyes.ry,eyes.rightWidth+2.6,eyes.rightHeight+2);
    }
    amount*=Feather(sx-96,sy-141,10,6);
    if(id!=0)amount*=Math.Min(1,Math.Max(0,(Chroma(keys[0][q])-12)/26.0));
    if(amount<=0)continue;
    int minAlpha=255;
    for(int k=0;k<6;k++)minAlpha=Math.Min(minAlpha,(int)(keys[k][q]>>24));
    if(minAlpha<210)continue;
    indices[count]=p;reference[count]=q;
    coverage[count++]=(int)Math.Round(256*amount*alpha/255);
   }
  }
  // Periodic Catmull-Rom in colour space. The final sample curves back to
  // the first with equal velocity on both sides of the seam.
  public uint[] Frame(int id,long t,BitmapSource sprite){
   if(last!=id)Prepare(id,sprite);
   int phase=(int)(t%SpringPeriod),i=phase/SpringInterval;
   double u=(phase%SpringInterval)/(double)SpringInterval;
   int w0=(int)Math.Round(-2048*u*(1-u)*(1-u));
   int w2=(int)Math.Round(2048*u*(1+4*u-3*u*u));
   int w3=(int)Math.Round(-2048*u*u*(1-u));
   int w1=4096-w0-w2-w3;
   uint[] a=keys[(i+5)%6],b=keys[i],c=keys[(i+1)%6],d=keys[(i+2)%6];
   for(int n=0;n<count;n++){
    int p=indices[n],q=reference[n],amt=coverage[n];
    uint src=pose[p],baseColor=keys[0][q],v0=a[q],v1=b[q],v2=c[q],v3=d[q];
    int alpha=(byte)(src>>24);
    int db=Channel((byte)v0,(byte)v1,(byte)v2,(byte)v3,w0,w1,w2,w3)-(byte)baseColor;
    int dg=Channel((byte)(v0>>8),(byte)(v1>>8),(byte)(v2>>8),(byte)(v3>>8),w0,w1,w2,w3)-(byte)(baseColor>>8);
    int dr=Channel((byte)(v0>>16),(byte)(v1>>16),(byte)(v2>>16),(byte)(v3>>16),w0,w1,w2,w3)-(byte)(baseColor>>16);
    output[p]=(src&0xff000000) | ClampByte((byte)src+((db*amt+128)>>8),alpha)
     | (ClampByte((byte)(src>>8)+((dg*amt+128)>>8),alpha)<<8)
     | (ClampByte((byte)(src>>16)+((dr*amt+128)>>8),alpha)<<16);
   }
   return output;
  }
 }
 SpringFlow springFlow;
 uint[] SpringPixels(int id,long t){
  if(springFlow==null||id<0||id>=64||id>0&&id<8)return null;
  return springFlow.Frame(id,t,sprites[id]);
 }
}
