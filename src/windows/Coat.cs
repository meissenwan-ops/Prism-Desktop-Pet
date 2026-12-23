using System;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Reflection;

// Work in unassociated BGRA so partial fur coverage is preserved.
static class Coat {
 public static BitmapSource Load(string key){
  using(var stream=Assembly.GetExecutingAssembly().GetManifestResourceStream(key)){
   var bmp=BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
   bmp.Freeze();return bmp;
  }
 }
 public static BitmapSource[] Samples(){
  var sheet=Load("detail");
  var samples=new BitmapSource[3];
  for(int i=0;i<samples.Length;i++){
   samples[i]=new CroppedBitmap(sheet,new System.Windows.Int32Rect(i*576,0,576,624));
   samples[i].Freeze();
  }
  return samples;
 }
 public static BitmapSource Tint(BitmapSource source,int hue){
  return Paint(source,hue,false);
 }
 // The action atlas contains both front and side profiles. Locate the dark
 // irises in each pose so that the same ice-blue eye colour follows the head.
 static void PinkFrame(byte[] px,int w,int h) {
  int[] eyes=new int[w*h];
  double[] pupil=new double[w*h];
  int left=0,top=h,bottom=0;
  for(int x=0;x<w;x++) {
   int n=0,a=h,z=0;
   for(int y=h/4;y<h-15;y++){
    int q=(y*w+x)*4;
    if(px[q+3]>=242&&px[q+2]<53&&px[q+1]<36&&px[q]<87) {
     n++;a=Math.Min(a,y);z=y;
    }
   }
   if(n>=4){
    if(bottom==0)left=x;
    top=Math.Min(top,a);bottom=Math.Max(bottom,z);
   }else if(bottom!=0){
    int width=x-left,ht=bottom-top+1;
    if(width>=4&&(ht>=14||(ht>=9&&width>=9&&width<=13&&top>125&&left>=65&&left<123))){
     double cx=(x-1+left)/2.0,cy=(top+bottom)/2.0+1.3;
     double rx=width*.5+.5,ry=ht*.5+1.7;
     for(int v=top;v<=bottom+4;v++)for(int u=Math.Max(0,left-1);u<Math.Min(w,x+1);u++){
      double dx=(u-cx)/rx,dy=(v-cy)/ry;
      double d=dx*dx+dy*dy;
      if(d<1.05){
       eyes[v*w+u]=(int)(Math.Max(0,Math.Min(1,(1.05-d)*5))*255);
       double radius=(dx*dx*rx*rx+dy*dy*ry*ry);
       pupil[v*w+u]=Math.Min(1,Math.Max(0,(11-radius)*.30))*Math.Min(1,width/13.0);
      }
     }
    }
    top=h;bottom=0;
   }
  }

  for(int p=0;p<px.Length;p+=4){
   if(px[p+3]==0)continue;
   int r=px[p+2],g=px[p+1],b=px[p];
   double light=.22*r+.6*g+.18*b;
   double rr=r,gg=g,bb=b;
   if(b>r+4 && b>g-8 && b>42){
    double weight=Math.Min(1.0,(b-r-4)/27.0)*Math.Min(1.0,(b-42)/54.0);
    rr+=(Math.Min(254,177+.43*light)-r)*weight;
    gg+=(Math.Min(249,138+.57*light)-g)*weight;
    bb+=(Math.Min(252,156+.52*light)-b)*weight;
   }
   double eye=eyes[p/4]/255.0;
   if(eye>0&&light<228){
    double depth=pupil[p/4]*Math.Min(1,Math.Max(0,(197-light)/42));
    double iris=130+.34*light;
    rr+=((iris*(1-depth)+(20+.08*light)*depth)-rr)*eye;
    gg+=((Math.Min(253,iris+25)*(1-depth)+(29+.08*light)*depth)-gg)*eye;
    bb+=((Math.Min(255,iris+55)*(1-depth)+(48+.08*light)*depth)-bb)*eye;
   }
   px[p+2]=(byte)rr;px[p+1]=(byte)gg;px[p]=(byte)bb;
  }
 }
 public static BitmapSource Paint(BitmapSource source,int hue,bool blush){
  if(hue==0&&!blush)return source;
  var img=new FormatConvertedBitmap(source,PixelFormats.Bgra32,null,0);
  int w=img.PixelWidth,h=img.PixelHeight;
  byte[] px=new byte[w*h*4];img.CopyPixels(px,w*4,0);
  if(blush)PinkFrame(px,w,h);
  for(int p=0;p<px.Length;p+=4){
   if(px[p+3]==0)continue;
   int r=px[p+2],g=px[p+1],b=px[p];
   if(hue!=0){
    int hi=Math.Max(r,Math.Max(g,b)),lo=Math.Min(r,Math.Min(g,b)),delta=hi-lo;
    if(delta!=0){
     double sector=(hi==r?(g-b)/(double)delta:hi==g?2+(b-r)/(double)delta:4+(r-g)/(double)delta);
     sector=(sector+6+hue/60.0)%6;
     int t=lo+(int)Math.Round(delta*(1-Math.Abs(sector%2-1)));
     switch((int)sector){
      case 0:r=hi;g=t;b=lo;break;
      case 1:r=t;g=hi;b=lo;break;
      case 2:r=lo;g=hi;b=t;break;
      case 3:r=lo;g=t;b=hi;break;
      case 4:r=t;g=lo;b=hi;break;
      default:r=hi;g=lo;b=t;break;
     }
    }
   }
   px[p]=(byte)b;px[p+1]=(byte)g;px[p+2]=(byte)r;
  }
  var result=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,px,w*4);
  result.Freeze();return result;
 }
}
