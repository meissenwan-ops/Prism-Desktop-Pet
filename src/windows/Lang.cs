using System;
using System.IO;
using System.Globalization;
static class Lang {
 static string FileName { get {
#if CHECK
  return Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"test-language");
#else
  return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PrismCompanion","Gift-v1","ui-language");
#endif
 }}
 internal static bool English = Read();
 static bool Read(){
  try{
   var code=File.ReadAllText(FileName).Trim();
   if(code=="en"||code=="zh")return code=="en";
  }catch(IOException){}catch(UnauthorizedAccessException){}
  return CultureInfo.CurrentUICulture.TwoLetterISOLanguageName!="zh";
 }
 internal static void Toggle(){
  English=!English;
  try {
   Directory.CreateDirectory(Path.GetDirectoryName(FileName));
   File.WriteAllText(FileName,English?"en":"zh");
  }catch(IOException){}catch(UnauthorizedAccessException){}
 }
 internal static string SwitchName {get{return English?"简体中文":"English";}}
 internal static string T(string cn){
  if(!English||cn==null)return cn;
  switch(cn){
   case "春水流光": return "Spring Tide";
   case "深蓝毛绒": return "Deep Blue";
   case "浅樱粉": return "Blossom Pink";
   case "1–12 个字符": return "1–12 characters";
   case "Prism  ·  小鲸鱼领养": return "Prism · Adopt a whale";
   case "分别调整三套配色": return "Customize your colors";
   case "选中一只再调色，最后选中的配色将作为初始配色。": return "Adjust each look separately. The last one you select is your starting look.";
   case "确认名字和三套配色": return "Review all three colors";
   case "初始配色": return "Starting look";
   case "我已核对名字和三套配色，确认后不能再修改。": return "I’ve checked the name and all three colors. I understand they’re final.";
   case "核对名字和三套配色": return "Review name and colors";
   case "确认并锁定": return "Confirm and lock";
   case "选择初始配色": return "Choose a starting color";
   case "微调色相": return "Adjust hue";
   case "重置": return "Reset";
   case "它叫什么名字？": return "Name your whale";
   case "小鲸鱼的名字": return "Pet name";
   case "名字和色相确认后固定。领养后可用滚轮切换三套配色。": return "Name and hue are permanent. Scroll over the whale to switch colors.";
   case "下一步，看看效果": return "Preview";
   case "请输入 1–12 个有效字符": return "Enter 1–12 valid characters";
   case "   ·   色相 ": return "   ·   Hue ";
   case "准备带它回家？": return "Ready to bring your whale home?";
   case "名字和色相确认后不可修改。你仍然可以用滚轮切换三套配色。": return "The name and hue cannot be changed after adoption. You can still switch among all three colors with the scroll wheel.";
   case "返回修改": return "Back";
   case "确认配色并领养": return "Confirm adoption";
   case "已选中": return "Selected";
   case "未选中": return "Not selected";
   case "小号": return "Small";
   case "中号": return "Medium";
   case "大号": return "Large";
   case "切换置顶": return "Toggle always on top";
   case "退出 Prism": return "Quit Prism";
   case "Prism 已经打开了，请在桌面上找找你的小鲸鱼。": return "Prism is already running. Look for your whale on the desktop.";
   case "无法读取这台电脑上的领养记录。请使用最初领养它的 Windows 账户。原记录已保留。": return "We could not read your adoption record. Open Prism with the original Windows account. Your record has been kept.";
   case "无法保存领养记录，请确认当前账户可以写入本地应用数据文件夹。已有记录不会被覆盖。": return "We could not save the adoption. Check write access to your local app data folder. Existing records are safe.";
   case "Prism 暂时无法启动。请把程序保存到本机后重新打开。": return "Prism could not start. Save the app to a local folder and try again.";
   case "按住右键左右拖我，试试转 360°！": return "Right-drag me sideways for a 360° spin!";
   case "早安，亲爱的！": return "Good morning, dear!";
   case "早呀，我的小太阳！": return "Hello, sunshine!";
   case "祝你今天过得开心！": return "Have a lovely day!";
   case "早安！昨晚睡得好吗？": return "Morning! Did you sleep well?";
   case "今天我们一起闪闪发光！": return "Let’s shine today!";
   case "早呀，我在这儿陪你。": return "Morning! I’m here with you.";
   case "见到你真开心！": return "So happy to see you!";
   case "早安，小星星！": return "Morning, little star!";
   case "快下班了，加油！": return "Almost done. You’ve got this!";
   case "再坚持一小会儿，马上下班啦！": return "Hang in there, it’s almost time!";
   case "今天辛苦啦，快到下班时间了。": return "Great work today. Almost there!";
   case "还有一小会儿，陪你一起收尾。": return "Let’s wrap up together.";
   case "快下班啦，记得把文件存好哦！": return "Almost time to go. Save your work!";
   default:return cn;
  }
 }
}
