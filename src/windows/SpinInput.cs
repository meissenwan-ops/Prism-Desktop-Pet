using System;
using System.Windows;
using System.Windows.Input;

partial class Prism {
 // One full turn is 240 device-independent pixels. The unrounded start
 // angle survives a release so a second drag can continue at the screen edge.
 const double SpinDistance = 240;
 const int SpinSteps = 96;
 const long InspectTime = 3000, ReturnTime = 520;
 double spinStartX, spinStartAngle, spinAngle, spinReleaseAngle;
 long spinReleaseTime;
 bool spinDown, spinMoved, spinVisible, suppressSpinMenu;
 MouseButton? spinButton;

 void BeginSpin(double screenX,long t){
  if(!puff||spinDown||held||drag||falling)return;
  if(spinVisible)SpinFrame(t);
  spinStartAngle=spinAngle;spinStartX=screenX;
  spinMoved=false;spinDown=true;
  Touch(t);
 }

 void UpdateSpin(double screenX,long t){
  if(!spinDown)return;
  if(!puff){ResetSpin();return;}
  double delta=screenX-spinStartX;
  if(!spinMoved){
   if(Math.Abs(delta)<5)return;
   HideSpinHint();spinMoved=true;spinVisible=true;
   taps=0;lastTap=-2000;Play(0);
  }
  double turns=spinStartAngle+delta/SpinDistance;
  spinAngle=turns-Math.Floor(turns);
  Touch(t);
 }

 bool EndSpin(long t){
  if(!spinDown)return false;
  bool moved=spinMoved;
  spinMoved=false;spinDown=false;
  if(spinVisible){
   // Return along the shorter arc even if the user turned several times.
   spinReleaseAngle=spinAngle-Math.Round(spinAngle);
   spinReleaseTime=t;
  }
  Touch(t);
  return moved;
 }

 void UncaptureSpin(){
  if(!spinButton.HasValue)return;
  spinButton=null;
  if(IsMouseCaptured)ReleaseMouseCapture();
 }

 void ResetSpin(){
  if(spinMoved&&spinButton==MouseButton.Right)suppressSpinMenu=true;
  spinAngle=spinStartAngle=spinReleaseAngle=0;
  spinVisible=spinDown=spinMoved=false;
  UncaptureSpin();
 }

 int SpinFrame(long t){
  if(!puff){
   if(spinVisible||spinDown)ResetSpin();
   return -1;
  }
  if(!spinVisible)return -1;
  if(!spinDown){
   long age=t-spinReleaseTime-InspectTime;
   if(age>=ReturnTime){ResetSpin();return -1;}
   if(age>0){
    double u=age/(double)ReturnTime;
    spinAngle=spinReleaseAngle*(1-u*u*(3-2*u));
   }
  }
  int frame=(int)Math.Round(spinAngle*SpinSteps,MidpointRounding.AwayFromZero);
  return (frame+SpinSteps)%SpinSteps;
 }

 void InstallSpinInput(){
  PreviewMouseDown+=(sender,e)=>{
   if(spinDown){e.Handled=true;return;}
   if(e.ChangedButton==MouseButton.Right)suppressSpinMenu=false;
   bool shifted=e.ChangedButton==MouseButton.Left&&(Keyboard.Modifiers&ModifierKeys.Shift)!=0;
   if(e.ChangedButton==MouseButton.Left&&!shifted){
    if(spinVisible)ResetSpin();
    return;
   }
   if(!puff||held||drag||falling||ContextMenu.IsOpen||(!shifted&&e.ChangedButton!=MouseButton.Right))return;
   if(Mouse.Captured!=null||!CaptureMouse())return;
   spinButton=e.ChangedButton;
   BeginSpin(Left+e.GetPosition(this).X,clock.ElapsedMilliseconds);
   if(!spinDown){UncaptureSpin();return;}
   e.Handled=true;
  };
  PreviewMouseMove+=(sender,e)=>{
   if(!spinDown)return;
   UpdateSpin(Left+e.GetPosition(this).X,clock.ElapsedMilliseconds);
   e.Handled=true;
  };
  PreviewMouseUp+=(sender,e)=>{
   if(!spinDown||spinButton!=e.ChangedButton)return;
   long t=clock.ElapsedMilliseconds;
   UpdateSpin(Left+e.GetPosition(this).X,t);
   bool moved=EndSpin(t);
   bool right=e.ChangedButton==MouseButton.Right;
   if(right)suppressSpinMenu=moved;
   UncaptureSpin();
   // Let WPF open its normal menu on a right click with only hand jitter.
   if(right&&!moved)return;
   e.Handled=true;
   if(!moved&&puff){ResetSpin();Tap(t);}
  };
  PreviewMouseWheel+=(sender,e)=>{if(spinDown)e.Handled=true;};
  ContextMenuOpening+=(sender,e)=>{
   // Cursor coordinates are both -1 for the keyboard-invoked context menu.
   if((spinMoved||suppressSpinMenu)&&(e.CursorLeft!=-1||e.CursorTop!=-1))e.Handled=true;
  };
  LostMouseCapture+=delegate{if(spinButton.HasValue&&!IsMouseCaptured)ResetSpin();};
  Deactivated+=delegate{if(spinDown)ResetSpin();};
  Closed+=delegate{ResetSpin();};
 }
}
