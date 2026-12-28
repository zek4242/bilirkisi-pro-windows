using System;using System.IO;using System.Text;using System.Security.Cryptography;using System.Web.Script.Serialization;using System.Collections.Generic;using System.Windows;using System.Windows.Controls;using System.Windows.Controls.Primitives;using System.Linq;
partial class Pilot {
 bool adminSession; string sessionRole="user"; Grid proAdminLanding; List<UIElement> proHiddenElements; List<Visibility> proHiddenVisibility; string PrivateFolder=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"BilirkisiYonetim");
 bool AdminAvailable(){return true;}
 bool IsProAdmin(){return sessionRole=="proadmin";}
 bool CanAccessQueue(){return authenticated&&(sessionRole=="admin"||sessionRole=="proadmin");}
 void ApplyRoleVisibility(){
  // Standart Üye: normal dosya takibi.
  // Yönetici: normal dosya takibi + Sıra Kimde.
  // Pro Yönetici: uygulamanın tamamı ve Yönetim Paneli.
  foreach(string name in new[]{"Home","New","Files","DeliveredFiles","Due","Pay","Export","Delete","Bell","TopSettings","Messages"})
   try{C<FrameworkElement>(name).Visibility=Visibility.Visible;}catch{}
  foreach(string name in new[]{"Backup","Settings","History","Edit"})C<Button>(name).Visibility=Visibility.Collapsed;
  C<Button>("Queue").Visibility=CanAccessQueue()?Visibility.Visible:Visibility.Collapsed;
  C<Button>("AdminMenu").Visibility=IsProAdmin()?Visibility.Visible:Visibility.Collapsed;
  C<Button>("Messages").Visibility=Visibility.Visible;
  C<Button>("Exit").Visibility=Visibility.Collapsed;
  C<ScrollViewer>("CenterScroll").Visibility=Visibility.Visible;
  C<ContentControl>("EntryScroll").Visibility=entryOpen?Visibility.Visible:Visibility.Collapsed;
 }
 void QueueWindow(){
  if(!CanAccessQueue())return;
  try{
   string path=Path.Combine(PrivateFolder,"private-queue.bin");
   var json=new JavaScriptSerializer();
   var counts=File.Exists(path)?json.Deserialize<Dictionary<string,int>>(Encoding.UTF8.GetString(ProtectedData.Unprotect(File.ReadAllBytes(path),null,DataProtectionScope.CurrentUser))):new Dictionary<string,int>();
   string[] names={"Mehmet Ali Şahin","Zeki Aydoğan","Lütfi Gülsün","Ömer Ulu","Bekir Ata","Sefa Poçan","İbrahim Türkoğlu","Şükrü İnan","Hatice Karayıldırım","Hikmet Karakoca"};
   string[] sicils={"74826","74835","74841","74846","74862","74863","74868","74889","74895","115787"};
   double workH=SystemParameters.WorkArea.Height,workW=SystemParameters.WorkArea.Width;
   double h=Math.Min(560,workH*.82),wd=Math.Min(760,workW*.88);
   var d=new Window{Owner=w,Title="Sıra Kimde?",Width=wd,Height=Math.Max(470,h-38),MinWidth=Math.Min(650,wd),MinHeight=Math.Min(450,h-38),MaxWidth=wd,MaxHeight=Math.Min(workH*.90,h),Background=B("#081C2D"),Foreground=white,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.CanResize};
   var root=new Grid{Margin=new Thickness(14)};
   root.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
   root.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
   root.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
   root.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
   root.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
   d.Content=root;
   root.Children.Add(Label("Dosya dağılımı",gold,20));
   var sub=Label("10 kişi • Sicil numarasına göre küçükten büyüğe sıralı",white,11);sub.Margin=new Thickness(0,3,0,7);Grid.SetRow(sub,1);root.Children.Add(sub);
   var rows=new UniformGrid{Rows=10,Columns=1,Margin=new Thickness(0,0,0,5)};Grid.SetRow(rows,2);root.Children.Add(rows);
   var boxes=new List<TextBox>();var bars=new List<ProgressBar>();
   for(int i=0;i<names.Length;i++){
    string name=names[i];int initial;string value=counts.TryGetValue(name,out initial)?Math.Max(0,initial).ToString():"0";
    var row=new Grid{Margin=new Thickness(0,1.5,0,1.5)};
    row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(255)});
    row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
    row.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(72)});
    var label=new TextBlock{Text=(i+1).ToString("00")+"   "+sicils[i]+"  -  "+name,FontSize=12.5,VerticalAlignment=VerticalAlignment.Center,TextTrimming=TextTrimming.CharacterEllipsis,Margin=new Thickness(4,0,6,0)};Grid.SetColumn(label,0);row.Children.Add(label);
    var bar=new ProgressBar{Height=9,Margin=new Thickness(4,0,7,0),Foreground=B("#00A995"),Background=B("#123650"),VerticalAlignment=VerticalAlignment.Center};Grid.SetColumn(bar,1);row.Children.Add(bar);bars.Add(bar);
    var box=new TextBox{Height=29,MaxLength=9,AllowDrop=false,Background=B("#123650"),Foreground=white,TextAlignment=TextAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center,FontSize=12,Text=value,Padding=new Thickness(3)};Grid.SetColumn(box,2);row.Children.Add(box);boxes.Add(box);
    box.PreviewTextInput+=(x,y)=>y.Handled=y.Text.Any(c=>c<'0'||c>'9');
    DataObject.AddPastingHandler(box,(x,y)=>{string paste=y.DataObject.GetData(DataFormats.UnicodeText) as string;if(String.IsNullOrEmpty(paste)||paste.Any(c=>c<'0'||c>'9')||box.Text.Length-box.SelectionLength+paste.Length>box.MaxLength)y.CancelCommand();});
    box.GotKeyboardFocus+=(x,y)=>box.SelectAll();box.LostKeyboardFocus+=(x,y)=>{if(String.IsNullOrWhiteSpace(box.Text))box.Text="0";};
    rows.Children.Add(new Border{Child=row,Background=B("#102E48"),BorderBrush=B("#28536D"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(7),Padding=new Thickness(7,1,7,1)});
   }
   var status=Label("",B("#83E4C1"),14);status.Margin=new Thickness(3,3,3,5);Grid.SetRow(status,3);root.Children.Add(status);
   Action refresh=()=>{var nums=boxes.Select(b=>{int n;return int.TryParse(b.Text,out n)?Math.Max(0,n):0;}).ToArray();for(int i=0;i<bars.Count;i++){bars[i].Maximum=Math.Max(1,nums.Max());bars[i].Value=nums[i];}status.Text="Toplam dosya: "+nums.Sum(n=>(long)n);};
   foreach(var box in boxes)box.TextChanged+=(x,y)=>{string v=box.Text;if(v.Length>1&&v[0]=='0'&&v.All(c=>c>='0'&&c<='9')){string clean=v.TrimStart('0');if(clean.Length==0)clean="0";box.Text=clean;box.CaretIndex=clean.Length;}refresh();};
   refresh();Func<string> snapshot=()=>String.Join("|",boxes.Select(b=>{int n;return int.TryParse(b.Text,out n)?n.ToString():"0";}).ToArray());string saved=snapshot();
   d.Closing+=(x,y)=>{if(snapshot()!=saved&&ProDialog.Show(d,"Kaydedilmemiş değişiklikler var. Kaydetmeden çıkılsın mı?","Sıra Kimde?",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)y.Cancel=true;};
   var save=Button("Kaydet");save.Height=32;save.Margin=new Thickness(0,2,0,0);Grid.SetRow(save,4);root.Children.Add(save);
   save.Click+=(x,y)=>{try{if(!CanAccessQueue())throw new Exception("Sıra Kimde erişim yetkisi gerekli.");var result=new Dictionary<string,int>();for(int i=0;i<names.Length;i++){int n;if(!int.TryParse(String.IsNullOrEmpty(boxes[i].Text)?"0":boxes[i].Text,out n)||n<0)throw new Exception("Negatif olmayan tam sayı girin.");result[names[i]]=n;}var tmp=path+".tmp";Directory.CreateDirectory(PrivateFolder);File.WriteAllBytes(tmp,ProtectedData.Protect(Encoding.UTF8.GetBytes(json.Serialize(result)),null,DataProtectionScope.CurrentUser));if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);saved=snapshot();refresh();status.Text="Kaydedildi • "+status.Text;}catch(Exception ex){status.Text=ex.Message;}};
   ProChrome.Show(d);
  }catch(Exception ex){ProDialog.Show(w,ex.Message);}
 }
}