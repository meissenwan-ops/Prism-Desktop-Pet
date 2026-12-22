using System;
using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Threading;

// All dates and times come from the recipient's own Windows clock.
sealed class PetMessage {
 readonly string textValue, translationValue;
 public string Text {get{return Lang.T(textValue);}}
 public string Translation {get{return Lang.T(translationValue);}}
 public bool Spanish {get{return Translation!=null;}}
 public PetMessage(string text,string translated=null) {textValue=text;translationValue=translated;}
}
sealed class GreetingPlan {
 readonly string folder;
 string morning,afternoon;
 static readonly PetMessage[] greetings={
  new PetMessage("¡Buenos días, cariño!", "早安，亲爱的！"),
  new PetMessage("¡Hola, rayito de sol!", "早呀，我的小太阳！"),
  new PetMessage("¡Que tengas un lindo día!", "祝你今天过得开心！"),
  new PetMessage("¡Buenos días! ¿Dormiste bien?", "早安！昨晚睡得好吗？"),
  new PetMessage("¡Hoy vamos a brillar!", "今天我们一起闪闪发光！"),
  new PetMessage("¡Buenos días! Aquí estoy.", "早呀，我在这儿陪你。"),
  new PetMessage("¡Qué alegría verte!", "见到你真开心！"),
  new PetMessage("¡Buenos días, estrella!", "早安，小星星！")
 };
 static readonly PetMessage[] cheers={
  new PetMessage("快下班了，加油！"),
  new PetMessage("再坚持一小会儿，马上下班啦！"),
  new PetMessage("今天辛苦啦，快到下班时间了。"),
  new PetMessage("还有一小会儿，陪你一起收尾。"),
  new PetMessage("快下班啦，记得把文件存好哦！")
 };
 public GreetingPlan(string folder) {
  this.folder=folder;
  morning=Read("morning");
  afternoon=Read("evening");
 }
 string FileFor(string slot){return Path.Combine(folder,slot+".txt");}
 string Read(string slot){
  try{return File.ReadAllText(FileFor(slot)).Trim();}
  catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
  return "";
 }
 static string Stamp(DateTime now){return now.ToString("yyyyMMdd",CultureInfo.InvariantCulture);}
 public PetMessage Due(DateTime now){
  int minutes=60*now.Hour+now.Minute;
  int day=(int)(now.Date-new DateTime(2020,1,1)).TotalDays;
  // Catch up after the laptop wakes, only during the relevant part of the day.
  if(minutes>=570 && minutes<720 && morning!=Stamp(now))
   return greetings[Math.Abs(day%greetings.Length)];
  if(minutes>=1065 && minutes<1080 && now.DayOfWeek!=DayOfWeek.Saturday &&
     now.DayOfWeek!=DayOfWeek.Sunday && afternoon!=Stamp(now))
   return cheers[Math.Abs(day%cheers.Length)];
  return null;
 }
 public void Shown(DateTime now,PetMessage message){
  string stamp=Stamp(now);
  if(message.Spanish)morning=stamp;else afternoon=stamp;
  try{
   Directory.CreateDirectory(folder);
   File.WriteAllText(FileFor(message.Spanish?"morning":"evening"),stamp);
  }catch(IOException){}catch(UnauthorizedAccessException){}catch(System.Security.SecurityException){}
 }
}

partial class Prism {
 GreetingPlan reminders;
 SpeechCloud speech;
 DispatcherTimer checkTime;
 void StartGreetings(string edition){
  if(checkTime!=null)return;
  string basePath=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
#if CHECK
  basePath=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"isolated-user");
#endif
  reminders=new GreetingPlan(Path.Combine(basePath,"PrismCompanion",edition,"Hello"));
  checkTime=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromSeconds(1)};
  checkTime.Tick+=CheckTime;
  checkTime.Start();
  Closed+=delegate{
   checkTime.Stop();checkTime.Tick-=CheckTime;
   if(speech!=null&&speech.IsVisible)speech.Close();
  };
 }
 void CheckTime(object sender,EventArgs args){ OfferGreeting(DateTime.Now); }
 void OfferGreeting(DateTime now){
  if(!IsVisible||!IsEnabled||held||drag||falling||ContextMenu.IsOpen||speech!=null)return;

  var item=reminders.Due(now);
  if(item==null)return;
  Pt pointer;
  if(!GetCursorPos(out pointer))return;
  Say(item);
  reminders.Shown(now,item);
 }
 void Say(PetMessage item){
  if(speech!=null)speech.Close();
  var cloud=new SpeechCloud(this,item);
  speech=cloud;
  cloud.Closed+=delegate{if(speech==cloud)speech=null;};
  cloud.Anchor(this,area);
  cloud.Show();
 }
 void FollowMessage(long t){
  if(speech==null)return;
  speech.Anchor(this,area);
  speech.Advance(t,IsMouseOver);
 }
}
