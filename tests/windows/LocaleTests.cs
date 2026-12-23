using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation.Peers;

using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Threading;

static class LocaleTests {
 static T Find<T>(DependencyObject ui,string id) where T:FrameworkElement {
  if(ui is T && AutomationProperties.GetAutomationId(ui)==id)return (T)ui;
  for(int k=0;k<VisualTreeHelper.GetChildrenCount(ui);k++){
   var child=Find<T>(VisualTreeHelper.GetChild(ui,k),id);if(child!=null)return child;
  }
  return null;
 }
 internal static void Run(){
  Lang.English=false;
  var samples=Coat.Samples();
  var a=new Welcome(samples);a.Opacity=.01;a.Show();a.UpdateLayout();
  var n=Find<TextBox>(a,"PetName"); n.Text="Stella";
  Find<Slider>(a,"Hue").Value=17;
  Find<Button>(a,"Color1").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Find<Slider>(a,"Hue").Value=-49;
  Find<Button>(a,"Color2").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Find<Slider>(a,"Hue").Value=92;
  Find<Button>(a,"Color0").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Prism.Check(a.Hue==17 && a.Hues[1]==-49 && a.Hues[2]==92);
  Find<Button>(a,"Language").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Prism.Check(a.LanguageChanged&&Lang.English);
  var b=new Welcome(samples);b.Restore(a);b.Opacity=.01;b.Show();b.UpdateLayout();
  Prism.Check(b.PetName=="Stella"&&b.Hue==17&&b.Title.Contains("Adopt"));
  Verify.Capture(b,"en-setup");
  Find<Button>(b,"Continue").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));b.UpdateLayout();
  Verify.Capture(b,"en-review");
  var ok=Find<Button>(b,"Confirm");
  Prism.Check(!ok.IsEnabled && b.Hues[1]==-49 && b.Hues[2]==92);
  Find<CheckBox>(b,"Acknowledge").IsChecked=true;Prism.Check(ok.IsEnabled);
  Find<Button>(b,"Back").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Find<Button>(b,"Continue").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
  Prism.Check(!ok.IsEnabled);
  b.Close();
  var plan=new GreetingPlan(AppDomain.CurrentDomain.BaseDirectory);
  var msg=plan.Due(new DateTime(2026,12,22,9,30,0));
  Prism.Check(msg.Spanish && !String.IsNullOrEmpty(msg.Translation) && msg.Translation[0]<128);
  Prism.Check(plan.Due(new DateTime(2026,12,22,17,45,0)).Text[0]<128);
  Lang.Toggle();Prism.Check(!Lang.English&&msg.Translation[0]>128);
  Lang.Toggle();
 }
}
