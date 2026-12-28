using System;using System.IO;using System.Linq;using System.Windows;using System.Windows.Controls;using System.Windows.Markup;using System.Net;using System.Text;using System.Web.Script.Serialization;using System.Diagnostics;using System.Collections.Generic;using System.Security.Cryptography;
partial class Pilot {
 string sessionName;
 Window SettingsDialog(string file){Window d;using(var f=File.OpenRead(Path.Combine(Dir,file)))d=(Window)XamlReader.Load(f);d.Owner=w;d.Icon=Img("Bilirkisi.ico");d.MaxHeight=SystemParameters.WorkArea.Height;return d;}
 void Settings(){if(!authenticated)return;var d=SettingsDialog("Settings.xaml");var versionLabel=d.FindName("CurrentVersion") as TextBlock;if(versionLabel!=null)versionLabel.Text="Yüklü sürüm: v"+BuildVersion.Version;string action="";foreach(string n in new[]{"Security","Data","PrivateBackup","Panels","SwitchAccount","Close","CheckUpdates"}){string key=n;var b=(Button)d.FindName(key);if((key=="Panels"||key=="PrivateBackup")&&(!IsProAdmin()||!AdminAvailable()))b.Visibility=Visibility.Collapsed;b.Click+=(s,e)=>{action=key;d.Close();};}ProChrome.Show(d);try{if(action=="Security")ChangePassword();else if(action=="Data")BackupSettings();else if(action=="PrivateBackup")PrivateBackupWindow();else if(action=="Panels")PanelSettings();else if(action=="SwitchAccount")SwitchSession();else if(action=="CheckUpdates")CheckForUpdates();}catch(Exception ex){ProDialog.Show(w,ex.Message,"Ayarlar");}}

 void CheckForUpdates(){
  try{
   SupabaseClient client=SupabaseClient.Load();
   if(client==null||!client.IsConfigured)throw new Exception("Güncelleme sunucusu yapılandırılamadı.");
   Uri projectUri=new Uri(client.ProjectUrl);
   string manifestUrl=client.ProjectUrl.TrimEnd('/')+"/storage/v1/object/public/app-updates/latest.json";
   ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;
   HttpWebRequest request=(HttpWebRequest)WebRequest.Create(manifestUrl);
   request.Method="GET";request.Timeout=15000;request.ReadWriteTimeout=15000;request.UserAgent="Bilir kisi PRO Update Checker";
   string json;
   using(HttpWebResponse response=(HttpWebResponse)request.GetResponse())
   using(StreamReader reader=new StreamReader(response.GetResponseStream(),Encoding.UTF8)){json=reader.ReadToEnd();}
   var serializer=new JavaScriptSerializer();
   var manifest=serializer.Deserialize<Dictionary<string,object>>(json);
   if(manifest==null||!manifest.ContainsKey("latest_version")||!manifest.ContainsKey("download_url")||!manifest.ContainsKey("sha256"))
    throw new Exception("Güncelleme manifestinde sürüm, indirme adresi veya SHA256 eksik.");
   string latest=Convert.ToString(manifest["latest_version"]).Trim();
   string download=Convert.ToString(manifest["download_url"]).Trim();
   string expectedHash=Convert.ToString(manifest["sha256"]).Trim().ToLowerInvariant();
   string notes=manifest.ContainsKey("notes")?Convert.ToString(manifest["notes"]):"Sürüm iyileştirmeleri ve hata düzeltmeleri.";
   Version currentVersion,latestVersion;
   if(!Version.TryParse(BuildVersion.Version,out currentVersion)||!Version.TryParse(latest,out latestVersion))throw new Exception("Sürüm numarası geçersiz.");
   if(expectedHash.Length!=64||expectedHash.Any(c=>!Uri.IsHexDigit(c)))throw new Exception("Sunucudaki SHA256 bilgisi geçersiz; güvenlik nedeniyle indirme durduruldu.");
   Uri downloadUri;
   if(!Uri.TryCreate(download,UriKind.Absolute,out downloadUri)||downloadUri.Scheme!=Uri.UriSchemeHttps||!String.Equals(downloadUri.Host,projectUri.Host,StringComparison.OrdinalIgnoreCase))
    throw new Exception("Güncelleme bağlantısı güvenlik doğrulamasından geçemedi.");
   if(latestVersion<=currentVersion){ProDialog.Show(w,"BİLİRKİŞİ PRO güncel.\nYüklü sürüm: v"+BuildVersion.Version+"\nSunucudaki sürüm: v"+latest,"Sürüm kontrolü");return;}
   string message="Yeni sürüm bulundu: v"+latest+"\nMevcut sürüm: v"+BuildVersion.Version+"\n\nYenilikler:\n"+notes+"\n\nKurulum dosyası indirilecek, SHA256 ile doğrulanacak ve kurulum sihirbazı açılacak. Mevcut veritabanı kurulum öncesinde yedeklenecek ve korunacaktır.\n\nŞimdi indirilsin mi?";
   if(ProDialog.Show(w,message,"BİLİRKİŞİ PRO güncellemesi",MessageBoxButton.YesNo,MessageBoxImage.Information)!=MessageBoxResult.Yes)return;
   string tempDir=Path.Combine(Path.GetTempPath(),"BilirkisiPRO-Updates");Directory.CreateDirectory(tempDir);
   string installerPath=Path.Combine(tempDir,"BilirkisiPro_Kurulum_v"+latest+".exe");if(File.Exists(installerPath))File.Delete(installerPath);
   using(var wc=new WebClient()){wc.Headers[HttpRequestHeader.UserAgent]="Bilir kisi PRO Updater";wc.DownloadFile(downloadUri,installerPath);}
   string actualHash;using(var sha=SHA256.Create())using(var fs=File.OpenRead(installerPath))actualHash=BitConverter.ToString(sha.ComputeHash(fs)).Replace("-","").ToLowerInvariant();
   if(!String.Equals(actualHash,expectedHash,StringComparison.OrdinalIgnoreCase)){try{File.Delete(installerPath);}catch{}throw new Exception("İndirilen kurulum dosyasının SHA256 doğrulaması başarısız. Dosya çalıştırılmadı.");}
   Process installer=Process.Start(new ProcessStartInfo(installerPath){UseShellExecute=true,WorkingDirectory=tempDir});
   if(installer==null)throw new Exception("Windows kurulum programını başlatamadı.");
   ProDialog.Show(w,"Kurulum dosyası indirildi ve SHA256 doğrulandı. Kurulum sihirbazı açılıyor. Program kapatılacak; kurulum ekranındaki yönergeleri izleyin.","Güncelleme hazır");
   w.Close();
  }catch(WebException ex){HttpWebResponse response=ex.Response as HttpWebResponse;string detail=response!=null?"Sunucu HTTP "+(int)response.StatusCode:"İnternet bağlantısı veya güncelleme sunucusu erişilemiyor.";ProDialog.Show(w,"Sürüm kontrolü yapılamadı.\n"+detail+"\n\nİnternet bağlantınızı kontrol edip tekrar deneyin.","Sürüm kontrolü");}
  catch(Exception ex){ProDialog.Show(w,"Güncelleme tamamlanamadı.\n"+ex.Message,"Sürüm kontrolü");}
 }
 void ChangePassword(){var d=new Window{Owner=w,Title="Şifre değiştir",Width=480,SizeToContent=SizeToContent.Height,Background=bg,Foreground=white,WindowStartupLocation=WindowStartupLocation.CenterOwner,Icon=Img("Bilirkisi.ico")};d.Resources.MergedDictionaries.Add(w.Resources);var p=new StackPanel{Margin=new Thickness(24)};d.Content=p;p.Children.Add(Label("Güvenlik • Şifre değiştir",gold,24));var fields=new PasswordBox[3];string[] names={"Mevcut şifre","Yeni şifre","Yeni şifre tekrar"};for(int i=0;i<3;i++){p.Children.Add(Label(names[i],white,14));fields[i]=new PasswordBox{Height=42,Background=B("#0C2337"),Foreground=white,CaretBrush=white,Padding=new Thickness(10,0,10,0),VerticalContentAlignment=VerticalAlignment.Center};p.Children.Add(fields[i]);}var status=Label("",B("#F4A0A8"),14);p.Children.Add(status);var save=Button("Şifreyi değiştir");p.Children.Add(save);save.Click+=(s,e)=>{try{var t=SetupDB.Q("SELECT hash FROM users WHERE name=?",sessionName);if(t.Rows.Count!=1||!SetupDB.Verify(fields[0].Password,(string)t.Rows[0][0]))throw new Exception("Mevcut şifre hatalı.");if(fields[1].Password.Length<6||fields[1].Password!=fields[2].Password)throw new Exception("En az 6 karakter ve eşleşen şifre gerekli.");SetupDB.Q("UPDATE users SET hash=? WHERE name=?",SetupDB.Hash(fields[1].Password),sessionName);ProDialog.Show(d,"Şifre güncellendi.");d.Close();}catch(Exception ex){status.Text=ex.Message;}};var cancel=Button("İptal");p.Children.Add(cancel);cancel.Click+=(s,e)=>d.Close();ProChrome.Show(d);}
 void SwitchSession(){if(ProDialog.Show(w,"Oturum kapatılsın mı?","Hesap değiştir",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;authenticated=false;adminSession=false;sessionRole="user";sessionName=null;C<TextBlock>("ActiveSicil").Text="";C<Button>("Queue").Visibility=Visibility.Collapsed;w.Hide();if(!Login()){w.Close();return;}authenticated=true;C<TextBlock>("ActiveSicil").Text=sessionName;w.Title="BİLİRKİŞİ PRO — "+(sessionRole=="admin"?"Yönetici":sessionRole=="proadmin"?"Pro Yönetici":"Standart Üye");ApplyRoleVisibility();UpdateAdminMenuVisibility();ClearEntry();ApplyPanelOrder();Reload();w.Show();}
 UIElement[] panelElements;
 string PanelPath{get{return Path.Combine(Path.GetDirectoryName(localDb),"admin-layout.txt");}}
 int[] PanelOrder(){try{var v=File.ReadAllText(PanelPath).Split(',').Select(int.Parse).ToArray();if(v.Length==3&&v.OrderBy(i=>i).SequenceEqual(new[]{0,1,2}))return v;}catch{}return new[]{0,1,2};}
 void ApplyPanelOrder(){if(panelElements==null)panelElements=C<Grid>("CenterPanel").Children.Cast<UIElement>().Where(e=>Grid.GetRow(e)>=4&&Grid.GetRow(e)<=6).OrderBy(e=>Grid.GetRow(e)).ToArray();if(panelElements.Length!=3)return;var order=IsProAdmin()&&AdminAvailable()?PanelOrder():new[]{0,1,2};for(int i=0;i<3;i++)Grid.SetRow(panelElements[order[i]],4+i);}
 void PanelSettings(){if(!IsProAdmin()||!AdminAvailable())return;var d=SettingsDialog("Panels.xaml");var list=(ListBox)d.FindName("Order");string[] names={"Devam eden dosyalar","Teslim edilen dosyalar","Süre takibi"};Action<int[]> fill=order=>{list.Items.Clear();foreach(int i in order)list.Items.Add(new ListBoxItem{Content=names[i],Tag=i});list.SelectedIndex=0;};fill(PanelOrder());Action<int> move=delta=>{int i=list.SelectedIndex,j=i+delta;if(i<0||j<0||j>=list.Items.Count)return;var item=list.Items[i];list.Items.RemoveAt(i);list.Items.Insert(j,item);list.SelectedIndex=j;};((Button)d.FindName("Up")).Click+=(s,e)=>move(-1);((Button)d.FindName("Down")).Click+=(s,e)=>move(1);((Button)d.FindName("Reset")).Click+=(s,e)=>fill(new[]{0,1,2});((Button)d.FindName("Save")).Click+=(s,e)=>{try{if(!IsProAdmin()||!AdminAvailable())throw new Exception("Yetki gerekli.");File.WriteAllText(PanelPath,string.Join(",",list.Items.Cast<ListBoxItem>().Select(i=>i.Tag.ToString())));ApplyPanelOrder();d.Close();}catch(Exception ex){ProDialog.Show(d,ex.Message);}};ProChrome.Show(d);}
}
