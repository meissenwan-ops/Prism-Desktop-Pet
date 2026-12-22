using System;
using System.IO;
using System.Globalization;
using System.Text;
using System.Security.Cryptography;

// Name and colour are fixed after adoption.
sealed class Profile {
 public readonly string Name;
 public readonly int Palette;
 public readonly int Hue;
#if CHECK
 internal static string Folder=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"isolated-user");
#else
 static readonly string Folder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"PrismCompanion","Gift-v1");
#endif
 static string Record {get{return Path.Combine(Folder,"adoption.dat");}}
 static readonly byte[] Scope=Encoding.UTF8.GetBytes("PrismCompanion.Gift.1");
 private Profile(string name,int palette,int hue){
  if(!ValidName(name)||palette<0||palette>2||hue < -180||hue>180)throw new InvalidDataException();
  Name=name.Trim();Palette=palette;Hue=hue;
 }
 public static bool ValidName(string name){
  if(String.IsNullOrWhiteSpace(name)||name.Length>96)return false;
  string n=name.Trim();
  bool visible=false;
  for(int i=0;i<n.Length;i++){
   UnicodeCategory k=CharUnicodeInfo.GetUnicodeCategory(n,i);
   if(k==UnicodeCategory.Control||k==UnicodeCategory.LineSeparator||k==UnicodeCategory.ParagraphSeparator||k==UnicodeCategory.Surrogate)return false;
   if(k==UnicodeCategory.Format&&n[i]!='\u200D')return false;
   if(k!=UnicodeCategory.Format&&k!=UnicodeCategory.SpaceSeparator&&k!=UnicodeCategory.NonSpacingMark&&k!=UnicodeCategory.EnclosingMark&&n[i]!='\u2800')visible=true;
   if(char.IsHighSurrogate(n[i]))i++;
  }
  return visible&&StringInfo.ParseCombiningCharacters(n).Length<=12;
 }
 internal static Profile Read(){
  byte[] data;
  try{data=File.ReadAllBytes(Record);}
  catch(FileNotFoundException){return null;}
  catch(DirectoryNotFoundException){return null;}
  byte[] raw=ProtectedData.Unprotect(data,Scope,DataProtectionScope.CurrentUser);
  using(var input=new BinaryReader(new MemoryStream(raw),new UTF8Encoding(false,true))){
   if(input.ReadByte()!=1)throw new InvalidDataException();
   return new Profile(input.ReadString(),input.ReadInt32(),input.ReadInt32());
  }
 }
 void Store(bool rename){
  Directory.CreateDirectory(Folder);
  string tmp=Path.Combine(Folder,Guid.NewGuid().ToString("N")+".tmp");
  try{
   using(var mem=new MemoryStream()){
    using(var w=new BinaryWriter(mem,Encoding.UTF8,true)){
     w.Write((byte)1);w.Write(Name);w.Write(Palette);w.Write(Hue);
    }
    byte[] data=ProtectedData.Protect(mem.ToArray(),Scope,DataProtectionScope.CurrentUser);
    using(var file=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
     file.Write(data,0,data.Length);file.Flush(true);
    }
   }
   if(rename)File.Replace(tmp,Record,null);
   else File.Move(tmp,Record);
  }finally{if(File.Exists(tmp))File.Delete(tmp);}
 }
 public static Profile Create(string name,int palette,int hue){
  var result=new Profile(name,palette,hue);
  result.Store(false);
  return result;
 }
}
