using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Prism {
 const int HD=3, DW=192*HD, DH=208*HD;
 readonly BitmapSource[] detail=new BitmapSource[12];
 readonly uint[] sharpBase=new uint[DW*DH], sharpPixels=new uint[DW*DH], springBase=new uint[N];
 WriteableBitmap detailSurface;
 int lastDetail=-1;
 double lastDX,lastDY;
 void LoadDetail(){
  var sheet=Coat.Load("detail");
  if(sheet.PixelWidth!=DW*4||sheet.PixelHeight!=DH*3)throw new InvalidOperationException("Detail sheet");
  for(int k=0;k<detail.Length;k++){
   var tile=new CroppedBitmap(sheet,new Int32Rect(k%4*DW,k/4*DH,DW,DH));
   var source=k<3?Coat.Tint(tile,profile.HueFor(k)):tile;
   detail[k]=new FormatConvertedBitmap(source,PixelFormats.Pbgra32,null,0);
   detail[k].Freeze();
  }
  sprites[0].CopyPixels(springBase,768,0);
  detailSurface=new WriteableBitmap(DW,DH,96*HD,96*HD,PixelFormats.Pbgra32,null);
 }
 static int DetailIndex(int id){
  if(id==0)return 0;
  if(id==88)return 1;
  if(id==176)return 2;
  if(id==puffBase)return 3;
  return id>=dragonBase&&id<puffBase?4+id-dragonBase:-1;
 }
 static uint OffsetChannel(uint v,int delta){
  int value=(int)(v&255)+delta;
  return (uint)(value<0?0:value>255?255:value);
 }
 // Transfer the changing coat color, keeping the full-resolution alpha and fur.
 void FlowDetail(uint[] coat){
  for(int i=0;i<N;i++){
   uint p=coat[i],q=springBase[i];
   if((q>>24)<220)continue;
   int db=(byte)p-(byte)q,dg=(byte)(p>>8)-(byte)(q>>8),dr=(byte)(p>>16)-(byte)(q>>16);
   int start=i/192*HD*DW+i%192*HD;
   for(int r=0;r<HD;r++)for(int c=0;c<HD;c++){
    int j=start+r*DW+c;uint a=sharpBase[j];
    if((a>>24)==255)sharpPixels[j]=0xff000000u|OffsetChannel(a,db)|(OffsetChannel(a>>8,dg)<<8)|(OffsetChannel(a>>16,dr)<<16);
   }
  }
 }
 void DetailEye(double cx,double cy,double rx,double ry,double vx,double vy,int sign,bool pom){
  double mx=Math.Min(4.2,.36*rx)*(1-(rx>=8.5?.46*Math.Max(0,sign*vx):0));
  double my=Math.Min(2.7,.265*ry);
  if(pom){mx=6.1;my=5.8;}
  for(int y=(int)((cy-ry)*HD);y<=(cy+ry)*HD;y++){
   double b=(y/(double)HD-cy)/ry;
   for(int x=(int)((cx-rx)*HD);x<=(cx+rx)*HD;x++){
    double a=(x/(double)HD-cx)/rx;
    double weight=Math.Min(1,1.42*(1-a*a-b*b));
    if(weight<=0)continue;
    double u=x-vx*mx*HD*weight,v=y-vy*my*HD*weight;
    int ix=(int)u,iy=(int)v,k=iy*DW+ix;
    uint fx=(uint)((u-ix)*256+.5),fy=(uint)((v-iy)*256+.5);
    sharpPixels[y*DW+x]=Lerp(Lerp(sharpBase[k],sharpBase[k+1],fx),Lerp(sharpBase[k+DW],sharpBase[k+DW+1],fx),fy);
   }
  }
 }
 bool TryDetail(int id,Point mouse,long t,double dt,uint[] coat){
  int k=DetailIndex(id);
  if(k<0)return false;
  var eyes=Sockets(id);
  displayed=id;sourcePose=-1;
  if(eyes==null){
   if(face.Source!=detail[k])face.Source=detail[k];
   if(dragon&&GazeAwake(t)==0)lookX=lookY=0;
   return true;
  }
  Aim(eyes,mouse,dt);
  double awake=GazeAwake(t),vx=lookX*awake,vy=lookY*awake;
  bool changed=lastDetail!=k||face.Source!=detailSurface;
  if(!changed&&coat==null&&Math.Abs(lastDX-vx)<.003&&Math.Abs(lastDY-vy)<.003)return true;
  if(changed){
   detail[k].CopyPixels(sharpBase,DW*4,0);
   Array.Copy(sharpBase,sharpPixels,sharpBase.Length);
  }
  if(coat!=null)FlowDetail(coat);
  DetailEye(eyes.lx,eyes.ly,eyes.radiusX,eyes.radiusY,vx,vy,1,k==3);
  DetailEye(eyes.rx,eyes.ry,eyes.rightWidth,eyes.rightHeight,vx,vy,-1,k==3);
  detailSurface.WritePixels(new Int32Rect(0,0,DW,DH),sharpPixels,DW*4,0);
  if(face.Source!=detailSurface)face.Source=detailSurface;
  lastDetail=k;lastDX=vx;lastDY=vy;
  return true;
 }
}
