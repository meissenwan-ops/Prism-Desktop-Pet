using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Threading;
using System.IO;
using System.Reflection;

partial class Prism {
 Profile profile;
 MenuItem identity;
 void ApplyName(){
  Title="Prism · "+profile.Name;
  identity.Header=new TextBlock{Text=profile.Name,FontWeight=FontWeights.SemiBold,Foreground=Brushes.MidnightBlue};
  face.ToolTip=new TextBlock{Text=profile.Name,FontFamily=new FontFamily("Microsoft YaHei UI"),FontSize=14};
  ToolTipService.SetInitialShowDelay(face,500);
  ToolTipService.SetShowDuration(face,2300);
 }
 static string UniqueId(){
  return @"Local\Prism.Gift.2026.1."+System.Security.Principal.WindowsIdentity.GetCurrent().User.Value
#if CHECK
    +".Test."+System.Diagnostics.Process.GetCurrentProcess().Id
#endif
    ;
 }
 static void Report(string message){
#if CHECK
   File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"errors.txt"),message+Environment.NewLine);
#else
   MessageBox.Show(message,"Prism",MessageBoxButton.OK,MessageBoxImage.Information);
#endif
 }
 [STAThread] static int Main(string[] args){
  try{
   bool owner;
   using(var gate=new Mutex(true,UniqueId(),out owner)){
    if(!owner){Report(Lang.T("Prism 已经打开了，请在桌面上找找你的小鲸鱼。"));return 0;}
    var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
#if CHECK
    if(args.Length==1&&args[0]=="--verify"){
      LocaleTests.Run();
      return Verify.Run(app);
    }
#endif
    Profile chosen;
    try{chosen=Profile.Read();}
    catch(Exception){Report(Lang.T("无法读取这台电脑上的领养记录。请使用最初领养它的 Windows 账户。原记录已保留。"));return 2;}
    bool fresh=chosen==null;
    if(fresh){
     var pics=Coat.Samples();
     Welcome setup=new Welcome(pics);
     while(true){
#if CHECK
     Verify.Watch(setup);
#endif
     if(setup.ShowDialog()==true)break;
      if(!setup.LanguageChanged)return 0;
      var next=new Welcome(pics);next.Restore(setup);setup=next;
     }
     try{chosen=Profile.Create(setup.PetName,setup.Palette,setup.Hues);}
     catch(Exception){Report(Lang.T("无法保存领养记录，请确认当前账户可以写入本地应用数据文件夹。已有记录不会被覆盖。"));return 3;}
    }
    var pet=new Prism(chosen);
    app.MainWindow=pet;
    app.ShutdownMode=ShutdownMode.OnMainWindowClose;
    if(fresh)pet.firstGreeting=true;
    return app.Run(pet);
   }
  }
#if CHECK
  catch(Exception ex){
   Report(ex.ToString());
#else
  catch(Exception){
   Report(Lang.T("Prism 暂时无法启动。请把程序保存到本机后重新打开。"));
#endif
   return 1;
  }
 }
}
