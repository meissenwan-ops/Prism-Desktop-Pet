using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

partial class Prism {
 readonly BitmapSource[] turns=new BitmapSource[SpinSteps];
 // Decode and premultiply once at startup. Turning only swaps the image source.
 void LoadTurns(){
  const int columns=8, w=384, h=416;
  var atlas=Coat.Load("turn");
  if(atlas.PixelWidth!=columns*w||atlas.PixelHeight*columns!=SpinSteps*h)
   throw new InvalidOperationException("Unexpected turntable sheet");
  var sheet=new FormatConvertedBitmap(atlas,PixelFormats.Pbgra32,null,0);
  uint[] pixels=new uint[w*h];
  for(int i=0;i<SpinSteps;i++){
   sheet.CopyPixels(new Int32Rect(i%columns*w,i/columns*h,w,h),pixels,w*4,0);
   var frame=BitmapSource.Create(w,h,96,96,PixelFormats.Pbgra32,null,pixels,w*4);
   frame.Freeze();
   turns[i]=frame;
  }
 }
 void ShowPose(int id,Point mouse,long t,double dt,uint[] coat=null){
  int step=SpinFrame(t);
  if(step<0){if(!TryDetail(id,mouse,t,dt,coat))LookAt(id,mouse,t,dt,coat);return;}
  if(face.Source!=turns[step])face.Source=turns[step];
  displayed=-1;
 }
}
