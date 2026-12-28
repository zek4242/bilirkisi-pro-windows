using System;
using System.Data;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

partial class Pilot {
 DispatcherTimer adminFlyoutTimer;
 Grid adminPageOverlay;
 List<UIElement> mainPageElements;
 List<Visibility> mainPageVisibility;
 string activeAdminSection;
 string activeMemberTab="members";
 void InitAdminMenu(){
  var menu=C<Button>("AdminMenu");var fly=C<Popup>("AdminFlyout");
  menu.MouseEnter+=(s,e)=>{if(IsProAdmin()&&AdminAvailable()){if(adminFlyoutTimer!=null)adminFlyoutTimer.Stop();fly.IsOpen=true;}};
  menu.MouseLeave+=(s,e)=>ScheduleAdminFlyoutClose();
  menu.Click+=(s,e)=>{if(!IsProAdmin()||!AdminAvailable())return;fly.IsOpen=!fly.IsOpen;};
  UIElement flyChild=fly.Child as UIElement;
  if(flyChild!=null){flyChild.MouseEnter+=(s,e)=>{if(adminFlyoutTimer!=null)adminFlyoutTimer.Stop();};flyChild.MouseLeave+=(s,e)=>ScheduleAdminFlyoutClose();}
  foreach(string name in new[]{"AdminOverview","AdminMembers","AdminBroadcast"}){
   var b=C<Button>(name);b.Click+=(s,e)=>{fly.IsOpen=false;OpenAdminSection(Convert.ToString(b.Tag));};
  }
  C<Button>("AdminMessages").Click+=(s,e)=>{fly.IsOpen=false;MessagesWindow();};
  adminFlyoutTimer=new DispatcherTimer{Interval=TimeSpan.FromMilliseconds(300)};
  adminFlyoutTimer.Tick+=(s,e)=>{adminFlyoutTimer.Stop();UIElement child=fly.Child as UIElement;if(!menu.IsMouseOver&&(child==null||!child.IsMouseOver))fly.IsOpen=false;};
  foreach(string n in new[]{"Home","New","Files","DeliveredFiles","Due","Pay","Delete","Export","Queue","Backup","Exit"})
   try{C<Button>(n).Click+=(s,e)=>RestoreMainPage();}catch{}
 }
 void ScheduleAdminFlyoutClose(){if(adminFlyoutTimer==null)return;adminFlyoutTimer.Stop();adminFlyoutTimer.Start();}
 void UpdateAdminMenuVisibility(){
  bool show=authenticated&&IsProAdmin()&&AdminAvailable();
  C<Button>("AdminMenu").Visibility=show?Visibility.Visible:Visibility.Collapsed;
  if(!show){C<Popup>("AdminFlyout").IsOpen=false;RestoreMainPage();}
 }
 void RestoreMainPage(){
  if(adminPageOverlay==null)return;
  var host=C<Grid>("CenterPanel");
  try{C<ScrollViewer>("CenterScroll").VerticalScrollBarVisibility=ScrollBarVisibility.Auto;}catch{}
  host.Children.Remove(adminPageOverlay);adminPageOverlay=null;
  if(mainPageElements!=null)for(int i=0;i<mainPageElements.Count;i++)mainPageElements[i].Visibility=mainPageVisibility[i];
  activeAdminSection=null;
 }
 void OpenAdminSection(string section){
  if(!authenticated||!IsProAdmin()||!AdminAvailable()){ProDialog.Show(w,"Yönetici yetkisi gerekli.");return;}
  var host=C<Grid>("CenterPanel");
  try{C<ScrollViewer>("CenterScroll").VerticalScrollBarVisibility=ScrollBarVisibility.Disabled;}catch{}
  if(adminPageOverlay==null){
   mainPageElements=new List<UIElement>();mainPageVisibility=new List<Visibility>();
   foreach(UIElement element in host.Children){mainPageElements.Add(element);mainPageVisibility.Add(element.Visibility);element.Visibility=Visibility.Collapsed;}
   adminPageOverlay=BuildAdminPage();Grid.SetRow(adminPageOverlay,0);Grid.SetRowSpan(adminPageOverlay,host.RowDefinitions.Count);host.Children.Add(adminPageOverlay);
  }
  activeAdminSection=section;RenderAdminSection(section);
 }
 Grid BuildAdminPage(){
  var page=new Grid{Background=B("#071A2B"),Margin=new Thickness(0,0,0,8)};
  page.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  page.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  page.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
  var top=new Grid{Margin=new Thickness(8,8,8,12)};
  top.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
  top.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
  var crumb=Label("BİLİRKİŞİ PRO   /   YÖNETİM MERKEZİ",B("#D9B65B"),12);crumb.FontWeight=FontWeights.Bold;top.Children.Add(crumb);
  var status=new Border{Background=B("#123C3A"),CornerRadius=new CornerRadius(12),Padding=new Thickness(12,6,12,6),VerticalAlignment=VerticalAlignment.Top};
  status.Child=Label("●  YÖNETİCİ OTURUMU",B("#7FE1B8"),11);Grid.SetColumn(status,1);top.Children.Add(status);
  page.Children.Add(top);
  var rule=new Border{Height=1,Background=B("#29475C"),Margin=new Thickness(8,0,8,0)};Grid.SetRow(rule,1);page.Children.Add(rule);
  return page;
 }
 void RenderAdminSection(string section){
  if(adminPageOverlay==null)return;
  while(adminPageOverlay.Children.Count>2)adminPageOverlay.Children.RemoveAt(2);
  string title="",desc="";
  switch(section){
   case "overview":title="Genel Bakış";desc="Bu bilgisayardaki Bilirkişi Pro kurulumunun yönetim özeti.";break;
   case "members":title="Üye Yönetimi";desc="Bu kurulumda kayıtlı yerel hesaplar.";break;
   case "broadcast":title="Toplu Bildirim Gönder";desc="Pro Yönetici tek bir sicile özel mesaj veya bütün üyelere toplu bildirim gönderebilir.";break;
   default:return;
  }
  var content=new Grid{Margin=new Thickness(18,14,18,10)};
  content.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  content.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  content.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
  var head=new StackPanel{Margin=new Thickness(0,0,0,14)};
  head.Children.Add(Label("YÖNETİM PANELİ  /  "+title.ToUpperInvariant(),B("#D9B65B"),11));
  var heading=Label(title,Brushes.White,29);heading.FontWeight=FontWeights.Bold;head.Children.Add(heading);
  var sub=Label(desc,B("#A9C0D0"),13);sub.TextWrapping=TextWrapping.Wrap;sub.Margin=new Thickness(0,4,0,0);head.Children.Add(sub);
  content.Children.Add(head);
  var accent=new Border{Height=2,Background=B("#B58B36"),Margin=new Thickness(0,0,0,15)};Grid.SetRow(accent,1);content.Children.Add(accent);
  var body=new StackPanel();var scroll=new ScrollViewer{Content=body,VerticalScrollBarVisibility=(section=="members"&&(activeMemberTab=="members"||activeMemberTab=="roles"))?ScrollBarVisibility.Disabled:ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,CanContentScroll=false};Grid.SetRow(scroll,2);content.Children.Add(scroll);
  switch(section){
   case "overview":
    var cards=new UniformGrid{Columns=2,Rows=3,Margin=new Thickness(-4,-4,-4,12)};
    AddAdminCard(cards,"KAYITLI HESAP",Scalar("SELECT COUNT(*) FROM users"),"Yerel kullanıcı hesabı","♙",B("#17658A"));
    AddAdminCard(cards,"TOPLAM DOSYA",Scalar("SELECT COUNT(*) FROM cases WHERE owner_sicil='"+sessionName.Replace("'","''")+"'"),"Veritabanındaki tüm dosyalar","▣",B("#8B641E"));
    AddAdminCard(cards,"TESLİM EDİLEN",Scalar("SELECT COUNT(*) FROM cases WHERE owner_sicil='"+sessionName.Replace("'","''")+"' AND delivered IS NOT NULL AND delivered<>''"),"Teslim tarihi bulunan dosyalar","✓",B("#14765E"));
    AddAdminCard(cards,"DEVAM EDEN",Scalar("SELECT COUNT(*) FROM cases WHERE owner_sicil='"+sessionName.Replace("'","''")+"' AND (delivered IS NULL OR delivered='')"),"Henüz teslim edilmemiş dosyalar","◷",B("#276A9A"));
    AddAdminCard(cards,"ÖDEME KAYDI",Scalar("SELECT COUNT(*) FROM payments p JOIN cases c ON c.id=p.case_id WHERE c.owner_sicil='"+sessionName.Replace("'","''")+"'"),"Yerel ödeme hareketleri","₺",B("#65519A"));
    AddAdminCard(cards,"YÖNETİCİ",sessionName,"Oturum açan yetkili sicil","◆",B("#8A6B25"));
    body.Children.Add(cards);
    body.Children.Add(InfoCard("GÜVENLİK DURUMU","Yönetici menüsü yalnızca yönetici sicili ve geçerli özel aktivasyon doğrulandığında gösterilir. Bu ekran yerel PRO 124 veritabanını görüntüler."));
    break;
   case "members":
    RenderMemberTabs(body);
    break;
   case "broadcast":RenderBroadcast(body);break;
  }
  Grid.SetRow(content,2);adminPageOverlay.Children.Add(content);
 }
 void RenderMemberTabs(Panel body){
  var tabs=new Grid{Margin=new Thickness(0,0,0,7)};
  for(int i=0;i<2;i++)tabs.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
  for(int i=0;i<2;i++)tabs.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
  AddMemberTab(tabs,"Üyeler","members",0,0);
  AddMemberTab(tabs,"Üyelik Onayları","approvals",1,0);
  AddMemberTab(tabs,"Rol ve Yönetici Sicilleri","roles",0,1);
  AddMemberTab(tabs,"＋ ÜYE EKLE","add",1,1);
  body.Children.Add(tabs);
  var divider=new Border{Height=1,Background=B("#294A62"),Margin=new Thickness(0,0,0,12)};body.Children.Add(divider);
  if(activeMemberTab=="members")RenderMembersList(body);
  else if(activeMemberTab=="approvals"){
   body.Children.Add(FeatureUnavailable("ÜYELİK ONAYLARI","Üyeler Pro Yönetici tarafından oluşturulduğu için bu yerel sürümde bekleyen çevrimiçi başvuru kuyruğu bulunmuyor."));
  }else if(activeMemberTab=="add")RenderAddMember(body);
  else RenderMemberRoles(body);
 }
 void AddMemberTab(Grid host,string caption,string key,int col,int row){
  bool selected=activeMemberTab==key;
  var b=new Button{Content=caption,Tag=key,Margin=new Thickness(3),Padding=new Thickness(8,7,8,7),MinHeight=38,FontSize=12,FontWeight=FontWeights.SemiBold,Foreground=Brushes.White,Background=selected?B("#17435A"):B("#102B40"),BorderBrush=selected?B("#D9B65B"):B("#294A62"),BorderThickness=new Thickness(selected?1.8:1),HorizontalContentAlignment=HorizontalAlignment.Center,Cursor=Cursors.Hand};
  b.Click+=(s,e)=>{activeMemberTab=key;RenderAdminSection("members");};
  Grid.SetColumn(b,col);Grid.SetRow(b,row);host.Children.Add(b);
 }
 void RenderAddMember(Panel body){
  body.Children.Add(InfoCard("YENİ ÜYE HESABI","Sicil numarasını, geçici şifreyi ve rolü belirleyin. Üye ilk girişinde geçici şifreyi değiştirerek kendi şifresini oluşturacaktır."));
  var form=new Border{Background=B("#102B40"),BorderBrush=B("#294A62"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(12),Padding=new Thickness(18),Margin=new Thickness(0,4,0,8)};
  var stack=new StackPanel();form.Child=stack;
  stack.Children.Add(Label("Sicil numarası",white,13));
  var sicil=new TextBox{Height=42,FontSize=16,Background=B("#0C2337"),Foreground=white,BorderBrush=B("#41637A"),Padding=new Thickness(10),Margin=new Thickness(0,4,0,12),VerticalContentAlignment=VerticalAlignment.Center};stack.Children.Add(sicil);
  sicil.PreviewTextInput+=(s,e)=>e.Handled=e.Text.Any(c=>c<'0'||c>'9');
  DataObject.AddPastingHandler(sicil,(s,e)=>{var value=e.SourceDataObject.GetData(DataFormats.UnicodeText) as string;if(value==null||value.Any(c=>c<'0'||c>'9'))e.CancelCommand();});
  stack.Children.Add(Label("Geçici şifre (en az 8 karakter)",white,13));
  var temp=new PasswordBox{Height=42,FontSize=15,Background=B("#0C2337"),Foreground=white,BorderBrush=B("#41637A"),Padding=new Thickness(10),Margin=new Thickness(0,4,0,12)};stack.Children.Add(temp);
  stack.Children.Add(Label("Kullanıcı rolü",white,13));
  var role=new ListBox{Height=96,FontSize=14,Background=B("#102B40"),Foreground=white,BorderBrush=B("#D8B75A"),BorderThickness=new Thickness(1),Margin=new Thickness(0,4,0,14),Padding=new Thickness(2),SelectionMode=SelectionMode.Single};
  var addRoleStyle=new Style(typeof(ListBoxItem));addRoleStyle.Setters.Add(new Setter(Control.BackgroundProperty,B("#102B40")));addRoleStyle.Setters.Add(new Setter(Control.ForegroundProperty,white));addRoleStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(9,5,9,5)));var addRoleSelected=new Trigger{Property=ListBoxItem.IsSelectedProperty,Value=true};addRoleSelected.Setters.Add(new Setter(Control.BackgroundProperty,B("#1B4963")));addRoleSelected.Setters.Add(new Setter(Control.ForegroundProperty,B("#E5C66D")));addRoleStyle.Triggers.Add(addRoleSelected);role.ItemContainerStyle=addRoleStyle;
  role.Items.Add("Standart Üye");role.Items.Add("Yönetici");role.Items.Add("Pro Yönetici");role.SelectedIndex=0;stack.Children.Add(role);
  var note=Label("İlk girişte kullanıcıdan yeni bir kişisel şifre belirlemesi istenir.",B("#A9C0D0"),12);note.TextWrapping=TextWrapping.Wrap;note.Margin=new Thickness(0,0,0,12);stack.Children.Add(note);
  var err=Label("",B("#FF9BA8"),12);err.TextWrapping=TextWrapping.Wrap;stack.Children.Add(err);
  var create=Button("Üyeyi Oluştur");create.Height=46;create.FontSize=15;create.FontWeight=FontWeights.Bold;create.Background=B("#008C80");stack.Children.Add(create);
  create.Click+=(s,e)=>{try{
   string n=sicil.Text.Trim(),password=temp.Password,selected=Convert.ToString(role.SelectedItem);
   if(n.Length==0||n.Any(c=>c<'0'||c>'9'))throw new Exception("Sicil numarası yalnızca rakamlardan oluşmalıdır.");
   if(n=="74835")throw new Exception("74835 sicili sistemin sabit Pro Yönetici hesabıdır.");
   if(password.Length<8)throw new Exception("Geçici şifre en az 8 karakter olmalıdır.");
   if(SetupDB.Q("SELECT id FROM users WHERE name=?",n).Rows.Count>0)throw new Exception("Bu sicil numarası zaten kayıtlı.");
   string dbRole=selected=="Yönetici"?"admin":selected=="Pro Yönetici"?"proadmin":"user";
   SetupDB.Q("INSERT INTO users(name,hash,role,must_change_password) VALUES(?,?,?,1)",n,SetupDB.Hash(password),dbRole);
   ProDialog.Show(w,"Üye hesabı başarıyla oluşturuldu. Sicil: "+n+". İlk girişte geçici şifresini değiştirerek kendi şifresini belirleyecek.");
   sicil.Clear();temp.Clear();role.SelectedIndex=0;err.Text="";
   activeMemberTab="members";RenderAdminSection("members");
  }catch(Exception ex){err.Text=ex.Message;}};
  body.Children.Add(form);
 }
 void RenderMembersList(Panel body){
  DataTable rows=SetupDB.Q(@"SELECT
   name AS 'Sicil numarası',
   COALESCE(NULLIF(display_name,''),CASE name
    WHEN '74826' THEN 'MEHMET ALİ ŞAHİN'
    WHEN '74835' THEN 'ZEKİ AYDOĞAN'
    WHEN '74841' THEN 'LÜTFİ GÜLSÜN'
    WHEN '74846' THEN 'ÖMER ULU'
    WHEN '74862' THEN 'BEKİR ATA'
    WHEN '74863' THEN 'SEFA POÇAN'
    WHEN '74868' THEN 'İBRAHİM TÜRKOĞLU'
    WHEN '74889' THEN 'ŞÜKRÜ İNAN'
    WHEN '74895' THEN 'HATİCE KARAYILDIRIM'
    WHEN '115787' THEN 'HİKMET KARAKOCA'
    ELSE 'İsim bilgisi girilmemiş'
   END) AS 'Adı Soyadı',
   CASE WHEN role='admin' THEN 'Yönetici' WHEN role='proadmin' THEN 'Pro Yönetici' ELSE 'Standart Üye' END AS 'Rol',
   CASE WHEN must_change_password=1 THEN 'İlk giriş bekleniyor' ELSE 'Aktif' END AS 'Durum'
   FROM users ORDER BY CAST(name AS INTEGER),name");
  body.Children.Add(InfoCard("KAYITLI ÜYELER","Sicil numarası, ad soyad, rol ve hesap durumu."));
  var table=new DataGrid{AutoGenerateColumns=false,IsReadOnly=true,CanUserAddRows=false,CanUserDeleteRows=false,
   HeadersVisibility=DataGridHeadersVisibility.Column,Background=B("#0C2236"),Foreground=Brushes.White,
   RowBackground=B("#102B40"),AlternatingRowBackground=B("#15364D"),
   GridLinesVisibility=DataGridGridLinesVisibility.Horizontal,MinHeight=270,Height=278,
   RowHeight=24,ColumnHeaderHeight=28,Margin=new Thickness(0,5,0,0),HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
  ScrollViewer.SetVerticalScrollBarVisibility(table,ScrollBarVisibility.Disabled);
  table.Columns.Add(new DataGridTextColumn{Header="Sicil numarası",Binding=new System.Windows.Data.Binding("[Sicil numarası]"),IsReadOnly=true,Width=new DataGridLength(1.05,DataGridLengthUnitType.Star)});
  table.Columns.Add(new DataGridTextColumn{Header="Adı Soyadı",Binding=new System.Windows.Data.Binding("[Adı Soyadı]"),IsReadOnly=true,Width=new DataGridLength(2.0,DataGridLengthUnitType.Star)});
  table.Columns.Add(new DataGridTextColumn{Header="Rol",Binding=new System.Windows.Data.Binding("[Rol]"),IsReadOnly=true,Width=new DataGridLength(1.1,DataGridLengthUnitType.Star)});
  table.Columns.Add(new DataGridTextColumn{Header="Durum",Binding=new System.Windows.Data.Binding("[Durum]"),IsReadOnly=true,Width=new DataGridLength(1.35,DataGridLengthUnitType.Star)});
  table.ItemsSource=rows.DefaultView;
  if(IsProAdmin()){
   // PRO temalı özel sağ-tık menüsü: WPF varsayılan ikon sütunundaki beyaz çizgi/artifaktı kaldırır.
   var menu=new ContextMenu{Background=B("#102B40"),Foreground=Brushes.White,BorderBrush=B("#D8B75A"),BorderThickness=new Thickness(1),Padding=new Thickness(0),HasDropShadow=true,SnapsToDevicePixels=true,OverridesDefaultStyle=true};
   // WPF ContextMenu varsayılan sol ikon sütununu kullanmaz; bu sütun önceki sürümlerde beyaz şerit oluşturuyordu.
   var menuHost=new FrameworkElementFactory(typeof(StackPanel));menuHost.SetValue(Panel.IsItemsHostProperty,true);
   var menuBorder=new FrameworkElementFactory(typeof(Border));menuBorder.SetValue(Border.BackgroundProperty,B("#102B40"));menuBorder.SetValue(Border.BorderBrushProperty,B("#D8B75A"));menuBorder.SetValue(Border.BorderThicknessProperty,new Thickness(1));menuBorder.SetValue(Border.CornerRadiusProperty,new CornerRadius(7));menuBorder.SetValue(Border.PaddingProperty,new Thickness(4));menuBorder.AppendChild(menuHost);
   menu.Template=new ControlTemplate(typeof(ContextMenu)){VisualTree=menuBorder};
   var menuItemStyle=(Style)System.Windows.Markup.XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='{x:Type MenuItem}'>
    <Setter Property='OverridesDefaultStyle' Value='True'/><Setter Property='Foreground' Value='#F3F6FA'/><Setter Property='Background' Value='#102B40'/><Setter Property='Padding' Value='10,8'/><Setter Property='Margin' Value='1'/><Setter Property='MinWidth' Value='205'/><Setter Property='HorizontalContentAlignment' Value='Stretch'/>
    <Setter Property='Template'><Setter.Value><ControlTemplate TargetType='{x:Type MenuItem}'><Border x:Name='itemBorder' Background='{TemplateBinding Background}' CornerRadius='5' Padding='{TemplateBinding Padding}'><ContentPresenter ContentSource='Header' RecognizesAccessKey='True' VerticalAlignment='Center' HorizontalAlignment='Stretch'/></Border><ControlTemplate.Triggers><Trigger Property='IsHighlighted' Value='True'><Setter TargetName='itemBorder' Property='Background' Value='#1B4963'/><Setter TargetName='itemBorder' Property='BorderBrush' Value='#D8B75A'/><Setter TargetName='itemBorder' Property='BorderThickness' Value='1'/></Trigger><Trigger Property='IsEnabled' Value='False'><Setter Property='Opacity' Value='.5'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>");
   var roleHeader=new StackPanel{Orientation=Orientation.Horizontal};roleHeader.Children.Add(new TextBlock{Text="⚙",Foreground=B("#E5C66D"),FontSize=16,Width=28,VerticalAlignment=VerticalAlignment.Center});roleHeader.Children.Add(new TextBlock{Text="Rolü Değiştir",Foreground=Brushes.White,FontSize=13,VerticalAlignment=VerticalAlignment.Center});
   var resetHeader=new StackPanel{Orientation=Orientation.Horizontal};resetHeader.Children.Add(new TextBlock{Text="♙",Foreground=B("#E5C66D"),FontSize=16,Width=28,VerticalAlignment=VerticalAlignment.Center});resetHeader.Children.Add(new TextBlock{Text="Şifre Sıfırla",Foreground=Brushes.White,FontSize=13,VerticalAlignment=VerticalAlignment.Center});
   var roleItem=new MenuItem{Header=roleHeader,Style=menuItemStyle};
   var resetItem=new MenuItem{Header=resetHeader,Style=menuItemStyle};
   menu.Items.Add(roleItem);menu.Items.Add(resetItem);table.ContextMenu=menu;
   table.PreviewMouseRightButtonDown+=(sender,args)=>{
    var dep=args.OriginalSource as DependencyObject;
    var row=ItemsControl.ContainerFromElement(table,dep) as DataGridRow;
    if(row!=null){table.SelectedItem=row.Item;row.IsSelected=true;table.CurrentItem=row.Item;table.Focus();args.Handled=false;}
   };
   roleItem.Click+=(sender,args)=>{
    var selected=table.SelectedItem as DataRowView;
    if(selected==null){ProDialog.Show(w,"Önce işlem yapmak istediğiniz üyeyi seçin.");return;}
    string sicil=Convert.ToString(selected["Sicil numarası"]);
    if(sicil=="74835"){ProDialog.Show(w,"74835 sicili Pro Yönetici olarak sabitlenmiştir.");return;}
    string current=Convert.ToString(selected["Rol"]);
    var dlg=new Window{Owner=w,Title="Üye Rolünü Değiştir",Width=410,Height=310,MinWidth=410,MinHeight=310,MaxWidth=410,MaxHeight=310,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize,Background=B("#0B2133"),Foreground=white};
    var panel=new StackPanel{Margin=new Thickness(20)};
    panel.Children.Add(Label(Convert.ToString(selected["Adı Soyadı"])+"  •  "+sicil,gold,15));
    panel.Children.Add(Label("Yeni rol",white,12));
    var role=new ListBox{Height=108,Margin=new Thickness(0,5,0,12),Background=B("#102B40"),Foreground=Brushes.White,BorderBrush=B("#D8B75A"),BorderThickness=new Thickness(1),Padding=new Thickness(2),SelectionMode=SelectionMode.Single};
    var roleItems=new Style(typeof(ListBoxItem));roleItems.Setters.Add(new Setter(Control.BackgroundProperty,B("#102B40")));roleItems.Setters.Add(new Setter(Control.ForegroundProperty,Brushes.White));roleItems.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(9,6,9,6)));roleItems.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty,HorizontalAlignment.Stretch));
    var roleHover=new Trigger{Property=ListBoxItem.IsSelectedProperty,Value=true};roleHover.Setters.Add(new Setter(Control.BackgroundProperty,B("#1B4963")));roleHover.Setters.Add(new Setter(Control.ForegroundProperty,B("#E5C66D")));roleItems.Triggers.Add(roleHover);role.ItemContainerStyle=roleItems;
    role.Items.Add("Standart Üye");role.Items.Add("Yönetici");role.Items.Add("Pro Yönetici");role.SelectedItem=current;panel.Children.Add(role);
    var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};
    var cancel=Button("İptal");cancel.Width=95;cancel.Click+=(a,b)=>dlg.Close();
    var save=Button("Kaydet");save.Width=110;save.Margin=new Thickness(8,5,0,5);
    save.Click+=(a,b)=>{
     try{
      if(!IsProAdmin())throw new Exception("Bu işlem yalnızca Pro Yönetici tarafından yapılabilir.");
      string chosen=Convert.ToString(role.SelectedItem);
      string dbRole=chosen=="Yönetici"?"admin":chosen=="Pro Yönetici"?"proadmin":"user";
      if(sicil==sessionName&&dbRole!="proadmin")throw new Exception("Açık olan Pro Yönetici hesabının rolü düşürülemez.");
      SetupDB.Q("UPDATE users SET role=? WHERE name=?",dbRole,sicil);
      selected["Rol"]=chosen;dlg.DialogResult=true;dlg.Close();
     }catch(Exception ex){ProDialog.Show(dlg,ex.Message);}
    };
    buttons.Children.Add(cancel);buttons.Children.Add(save);panel.Children.Add(buttons);dlg.Content=panel;ProChrome.Show(dlg);
   };
   resetItem.Click+=(sender,args)=>{
    var selected=table.SelectedItem as DataRowView;
    if(selected==null){ProDialog.Show(w,"Önce işlem yapmak istediğiniz üyeyi seçin.");return;}
    string sicil=Convert.ToString(selected["Sicil numarası"]);
    var dlg=new Window{Owner=w,Title="Kullanıcı Şifresini Sıfırla",Width=450,Height=238,MinWidth=450,MinHeight=238,MaxWidth=450,MaxHeight=238,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize,Background=B("#0B2133"),Foreground=white,ShowInTaskbar=false};
    var panel=new Grid{Margin=new Thickness(22,16,22,14)};
    panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
    panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
    panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
    panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
    panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
    panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
    var identity=Label(Convert.ToString(selected["Adı Soyadı"]) + "  •  " + sicil,gold,16);identity.Margin=new Thickness(2,0,2,10);identity.FontWeight=FontWeights.SemiBold;Grid.SetRow(identity,0);panel.Children.Add(identity);
    var prompt=Label("Yeni geçici şifre (en az 8 karakter)",white,12);prompt.Margin=new Thickness(2,0,2,5);Grid.SetRow(prompt,1);panel.Children.Add(prompt);
    var inputGrid=new Grid{Height=38,Margin=new Thickness(0,0,0,8)};
    var pass=new PasswordBox{Height=38,Padding=new Thickness(10,7,42,7),Background=B("#102B40"),Foreground=white,CaretBrush=Brushes.White,BorderBrush=B("#52758C"),BorderThickness=new Thickness(1),FontSize=14};
    var visiblePass=new TextBox{Height=38,Padding=new Thickness(10,7,42,7),Background=B("#102B40"),Foreground=white,CaretBrush=Brushes.White,BorderBrush=B("#52758C"),BorderThickness=new Thickness(1),FontSize=14,Visibility=Visibility.Collapsed};
    var eye=new Button{Content="◉",Width=34,Height=30,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,4,0),Background=B("#173B54"),Foreground=B("#E5C66D"),BorderBrush=B("#52758C"),Cursor=Cursors.Hand,ToolTip="Şifreyi göster / gizle"};
    inputGrid.Children.Add(pass);inputGrid.Children.Add(visiblePass);inputGrid.Children.Add(eye);eye.Click+=(a,b)=>{if(pass.Visibility==Visibility.Visible){visiblePass.Text=pass.Password;pass.Visibility=Visibility.Collapsed;visiblePass.Visibility=Visibility.Visible;visiblePass.Focus();visiblePass.CaretIndex=visiblePass.Text.Length;}else{pass.Password=visiblePass.Text;visiblePass.Visibility=Visibility.Collapsed;pass.Visibility=Visibility.Visible;pass.Focus();}};
    Grid.SetRow(inputGrid,2);panel.Children.Add(inputGrid);
    var hint=Label("Kullanıcı sonraki girişinde bu geçici şifreyle giriş yapıp kendi şifresini belirleyecektir.",B("#A9C0D0"),11);hint.Margin=new Thickness(2,0,2,5);hint.TextWrapping=TextWrapping.Wrap;Grid.SetRow(hint,3);panel.Children.Add(hint);
    var status=Label("",B("#FF9BA8"),11);status.Margin=new Thickness(2,0,2,0);status.TextWrapping=TextWrapping.Wrap;Grid.SetRow(status,4);panel.Children.Add(status);
    var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(0,10,0,0)};
    var cancel=Button("İptal");cancel.Width=105;cancel.Height=36;cancel.Margin=new Thickness(0,0,10,0);cancel.Click+=(a,b)=>dlg.Close();cancel.IsCancel=true;
    var save=Button("Şifreyi Sıfırla");save.Width=145;save.Height=36;save.Margin=new Thickness(0);save.IsDefault=true;
    save.Click+=(a,b)=>{
     try{
      if(!IsProAdmin())throw new Exception("Bu işlem yalnızca Pro Yönetici tarafından yapılabilir.");
      string newPassword=pass.Visibility==Visibility.Visible?pass.Password:visiblePass.Text;
      if(newPassword.Length<8)throw new Exception("Şifre en az 8 karakter olmalıdır.");
      if(ProDialog.Show(dlg,sicil+" sicilinin şifresi sıfırlansın mı?","Şifre sıfırlama",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
      SetupDB.Q("UPDATE users SET hash=?,must_change_password=1 WHERE name=?",SetupDB.Hash(newPassword),sicil);
      selected["Durum"]="İlk giriş bekleniyor";dlg.DialogResult=true;dlg.Close();
     }catch(Exception ex){status.Text=ex.Message;}
    };
    buttons.Children.Add(cancel);buttons.Children.Add(save);Grid.SetRow(buttons,5);panel.Children.Add(buttons);
    dlg.Content=panel;dlg.Loaded+=(a,b)=>pass.Focus();ProChrome.Show(dlg);
   };
  }
  body.Children.Add(table);
  if(rows.Rows.Count==0)body.Children.Add(InfoCard("KAYIT BULUNAMADI","Henüz kayıtlı üye bulunmuyor."));
 }
 void RenderMemberRoles(Panel body){
  body.Children.Add(InfoCard("ROL YÖNETİMİ","Standart Üye, Yönetici veya Pro Yönetici rollerini bu sekmeden atayabilirsiniz. Rol değiştirmek için üye satırına sağ tıklayın. 74835 sicili Pro Yönetici olarak sabitlenmiştir."));
  DataTable rows=SetupDB.Q("SELECT name AS name,COALESCE(NULLIF(display_name,''),'—') AS display_name,role AS role FROM users ORDER BY CAST(name AS INTEGER),name");
  foreach(DataRow r in rows.Rows){string sicil=Convert.ToString(r["name"]),role=Convert.ToString(r["role"]);if(sicil=="74835")role="proadmin";r["role"]=role=="admin"?"Yönetici":role=="proadmin"?"Pro Yönetici":"Standart Üye";}
  var table=new DataGrid{AutoGenerateColumns=false,IsReadOnly=true,CanUserAddRows=false,CanUserDeleteRows=false,HeadersVisibility=DataGridHeadersVisibility.Column,Background=B("#0C2236"),Foreground=Brushes.White,RowBackground=B("#102B40"),AlternatingRowBackground=B("#15364D"),GridLinesVisibility=DataGridGridLinesVisibility.Horizontal,MinHeight=250,Height=268,RowHeight=24,ColumnHeaderHeight=28,Margin=new Thickness(0,5,0,5),HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
  ScrollViewer.SetVerticalScrollBarVisibility(table,ScrollBarVisibility.Disabled);
  table.Columns.Add(new DataGridTextColumn{Header="Sicil numarası",Binding=new System.Windows.Data.Binding("name"),IsReadOnly=true,Width=new DataGridLength(1,DataGridLengthUnitType.Star)});
  table.Columns.Add(new DataGridTextColumn{Header="Adı Soyadı",Binding=new System.Windows.Data.Binding("display_name"),IsReadOnly=true,Width=new DataGridLength(1.5,DataGridLengthUnitType.Star)});
  table.Columns.Add(new DataGridTextColumn{Header="Rol",Binding=new System.Windows.Data.Binding("role"),IsReadOnly=true,Width=new DataGridLength(1,DataGridLengthUnitType.Star)});
  table.ItemsSource=rows.DefaultView;
  var managers=SetupDB.Q("SELECT name FROM users WHERE role IN ('admin','proadmin') ORDER BY name");
  var managerCard=InfoCard("YÖNETİCİ SİCİLLERİ",managers.Rows.Count==0?"Bu kurulumda kayıtlı yönetici rolü bulunmuyor.":string.Join("  •  ",managers.Rows.Cast<DataRow>().Select(r=>Convert.ToString(r[0]))));
  managerCard.Padding=new Thickness(9,5,9,5);managerCard.Margin=new Thickness(0,2,0,2);
  Action refreshManagers=()=>{var current=SetupDB.Q("SELECT name FROM users WHERE role IN ('admin','proadmin') ORDER BY name");((StackPanel)managerCard.Child).Children[1].SetValue(ContentControl.ContentProperty,current.Rows.Count==0?"Bu kurulumda kayıtlı yönetici rolü bulunmuyor.":string.Join("  •  ",current.Rows.Cast<DataRow>().Select(r=>Convert.ToString(r[0]))));};
  var menu=new ContextMenu{Background=B("#102B40"),Foreground=Brushes.White,BorderBrush=B("#D8B75A"),BorderThickness=new Thickness(1),Padding=new Thickness(0),HasDropShadow=true,SnapsToDevicePixels=true,OverridesDefaultStyle=true};
  var menuHost=new FrameworkElementFactory(typeof(StackPanel));menuHost.SetValue(Panel.IsItemsHostProperty,true);
  var menuBorder=new FrameworkElementFactory(typeof(Border));menuBorder.SetValue(Border.BackgroundProperty,B("#102B40"));menuBorder.SetValue(Border.BorderBrushProperty,B("#D8B75A"));menuBorder.SetValue(Border.BorderThicknessProperty,new Thickness(1));menuBorder.SetValue(Border.CornerRadiusProperty,new CornerRadius(7));menuBorder.SetValue(Border.PaddingProperty,new Thickness(4));menuBorder.AppendChild(menuHost);menu.Template=new ControlTemplate(typeof(ContextMenu)){VisualTree=menuBorder};
  var menuItemStyle=(Style)System.Windows.Markup.XamlReader.Parse(@"<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='{x:Type MenuItem}'><Setter Property='OverridesDefaultStyle' Value='True'/><Setter Property='Foreground' Value='#F3F6FA'/><Setter Property='Background' Value='#102B40'/><Setter Property='Padding' Value='12,8'/><Setter Property='MinWidth' Value='180'/><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='{x:Type MenuItem}'><Border x:Name='itemBorder' Background='{TemplateBinding Background}' CornerRadius='4' Padding='{TemplateBinding Padding}'><ContentPresenter ContentSource='Header' RecognizesAccessKey='True' VerticalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsHighlighted' Value='True'><Setter TargetName='itemBorder' Property='Background' Value='#1B4963'/><Setter TargetName='itemBorder' Property='BorderBrush' Value='#D8B75A'/><Setter TargetName='itemBorder' Property='BorderThickness' Value='1'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>");
  var changeRoleItem=new MenuItem{Header="Rolü Değiştir",Style=menuItemStyle};menu.Items.Add(changeRoleItem);table.ContextMenu=menu;
  table.PreviewMouseRightButtonDown+=(sender,args)=>{var dep=args.OriginalSource as DependencyObject;var row=ItemsControl.ContainerFromElement(table,dep) as DataGridRow;if(row!=null){table.SelectedItem=row.Item;row.IsSelected=true;table.CurrentItem=row.Item;table.Focus();args.Handled=false;}};
  changeRoleItem.Click+=(sender,args)=>{
   var selected=table.SelectedItem as DataRowView;if(selected==null){ProDialog.Show(w,"Önce işlem yapmak istediğiniz üyeyi seçin.");return;}
   string sicil=Convert.ToString(selected["name"]);if(sicil=="74835"){ProDialog.Show(w,"74835 sicili Pro Yönetici olarak sabitlenmiştir.");return;}
   string current=Convert.ToString(selected["role"]);
   var dlg=new Window{Owner=w,Title="Üye Rolünü Değiştir",Width=410,Height=315,MinWidth=410,MinHeight=315,MaxWidth=410,MaxHeight=315,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize,Background=B("#0B2133"),Foreground=Brushes.White,ShowInTaskbar=false};
   var panel=new Grid{Margin=new Thickness(20)};panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});panel.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
   var identity=Label(Convert.ToString(selected["display_name"])+"  •  "+sicil,B("#E5C66D"),15);identity.Margin=new Thickness(0,0,0,12);Grid.SetRow(identity,0);panel.Children.Add(identity);
   var prompt=Label("Yeni rol",Brushes.White,12);Grid.SetRow(prompt,1);panel.Children.Add(prompt);
   var role=new ListBox{Height=108,Margin=new Thickness(0,5,0,12),Background=B("#102B40"),Foreground=Brushes.White,BorderBrush=B("#D8B75A"),BorderThickness=new Thickness(1),Padding=new Thickness(2),SelectionMode=SelectionMode.Single};
   var itemStyle=new Style(typeof(ListBoxItem));itemStyle.Setters.Add(new Setter(Control.BackgroundProperty,B("#102B40")));itemStyle.Setters.Add(new Setter(Control.ForegroundProperty,Brushes.White));itemStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(9,6,9,6)));itemStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty,HorizontalAlignment.Stretch));var hi=new Trigger{Property=ListBoxItem.IsSelectedProperty,Value=true};hi.Setters.Add(new Setter(Control.BackgroundProperty,B("#1B4963")));hi.Setters.Add(new Setter(Control.ForegroundProperty,B("#E5C66D")));itemStyle.Triggers.Add(hi);role.ItemContainerStyle=itemStyle;
   role.Items.Add("Standart Üye");role.Items.Add("Yönetici");role.Items.Add("Pro Yönetici");role.SelectedItem=current;Grid.SetRow(role,2);panel.Children.Add(role);
   var buttons=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right};var cancel=Button("İptal");cancel.Width=90;cancel.Click+=(a,b)=>dlg.Close();var save=Button("Kaydet");save.Width=105;save.Margin=new Thickness(8,0,0,0);save.Click+=(a,b)=>{try{if(!IsProAdmin())throw new Exception("Bu işlem yalnızca Pro Yönetici tarafından yapılabilir.");string chosen=Convert.ToString(role.SelectedItem);if(String.IsNullOrWhiteSpace(chosen))throw new Exception("Bir rol seçin.");string dbRole=chosen=="Yönetici"?"admin":chosen=="Pro Yönetici"?"proadmin":"user";if(sicil==sessionName&&dbRole!="proadmin")throw new Exception("Açık olan Pro Yönetici hesabının rolü düşürülemez.");SetupDB.Q("UPDATE users SET role=? WHERE name=?",dbRole,sicil);selected["role"]=chosen;dlg.DialogResult=true;dlg.Close();refreshManagers();}catch(Exception ex){ProDialog.Show(dlg,"Rol kaydedilemedi: "+ex.Message);}};buttons.Children.Add(cancel);buttons.Children.Add(save);Grid.SetRow(buttons,3);panel.Children.Add(buttons);dlg.Content=panel;ProChrome.Show(dlg);
  };
  body.Children.Add(table);body.Children.Add(managerCard);
 }
 Border InfoCard(string title,string text){
  var b=new Border{Background=B("#102B40"),BorderBrush=B("#294A62"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(10),Padding=new Thickness(10,7,10,7),Margin=new Thickness(0,2,0,5)};
  var p=new StackPanel();var h=Label(title,B("#D9B65B"),11);h.FontWeight=FontWeights.Bold;p.Children.Add(h);var t=Label(text,B("#D4E2EA"),13);t.TextWrapping=TextWrapping.Wrap;t.Margin=new Thickness(0,3,0,0);p.Children.Add(t);b.Child=p;return b;
 }
 Border FeatureUnavailable(string title,string text){
  var card=InfoCard(title,text);card.Padding=new Thickness(20);card.BorderBrush=B("#6C5930");card.Background=B("#152B3D");
  var stack=(StackPanel)card.Child;stack.Children.Insert(0,Label("◈",B("#E4C15A"),30));return card;
 }
 void AddAdminCard(Panel host,string title,string value,string detail,string glyph,Brush accent){
  var card=new Border{Background=B("#102B40"),BorderBrush=B("#294A62"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(11),Padding=new Thickness(14),Margin=new Thickness(4)};
  var grid=new Grid();grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(42)});grid.ColumnDefinitions.Add(new ColumnDefinition());
  var icon=new Border{Width=34,Height=34,CornerRadius=new CornerRadius(9),Background=accent,VerticalAlignment=VerticalAlignment.Top,Child=new TextBlock{Text=glyph,Foreground=Brushes.White,FontSize=19,FontWeight=FontWeights.Bold,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}};
  grid.Children.Add(icon);var stack=new StackPanel{Margin=new Thickness(10,0,0,0)};Grid.SetColumn(stack,1);
  var l=Label(title,B("#9FB8C9"),10);l.FontWeight=FontWeights.Bold;stack.Children.Add(l);
  var v=Label(value,B("#F4D36D"),25);v.FontWeight=FontWeights.Bold;v.Margin=new Thickness(0,3,0,0);stack.Children.Add(v);
  if(!string.IsNullOrEmpty(detail)){var d=Label(detail,B("#A9C0D0"),11);d.TextWrapping=TextWrapping.Wrap;stack.Children.Add(d);}
  grid.Children.Add(stack);card.Child=grid;host.Children.Add(card);
 }
 string Scalar(string sql){try{var t=SetupDB.Q(sql);return t.Rows.Count==0?"0":Convert.ToString(t.Rows[0][0]);}catch{return "—";}}
}
