using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Windows.Documents;
using System.Windows.Data;

partial class Pilot
{
    void PurgeExpiredBroadcasts()
    {
        // Duyurular gönderim zamanından itibaren 7 gün saklanır. Özel mesajlara dokunulmaz.
        SetupDB.Q("DELETE FROM messages WHERE is_broadcast=1 AND julianday(created_at) IS NOT NULL AND julianday('now','localtime')-julianday(created_at)>=7");
    }
    ContextMenu BuildMessagingMenu(FrameworkElement target, bool alignRight, params MenuItem[] items)
    {
        var menu=new ContextMenu{Background=B("#102B40"),Foreground=white,BorderBrush=B("#54758B"),BorderThickness=new Thickness(1),Padding=new Thickness(4),
            HasDropShadow=true,SnapsToDevicePixels=true,OverridesDefaultStyle=true,Placement=alignRight?PlacementMode.Left:PlacementMode.Bottom,PlacementTarget=target,
            HorizontalOffset=0,VerticalOffset=alignRight?0:4};
        var host=new FrameworkElementFactory(typeof(StackPanel));host.SetValue(Panel.IsItemsHostProperty,true);
        var border=new FrameworkElementFactory(typeof(Border));border.SetValue(Border.BackgroundProperty,B("#102B40"));border.SetValue(Border.BorderBrushProperty,B("#54758B"));border.SetValue(Border.BorderThicknessProperty,new Thickness(1));border.SetValue(Border.CornerRadiusProperty,new CornerRadius(7));border.SetValue(Border.PaddingProperty,new Thickness(4));border.AppendChild(host);
        menu.Template=new ControlTemplate(typeof(ContextMenu)){VisualTree=border};
        var itemStyle=new Style(typeof(MenuItem));
        itemStyle.Setters.Add(new Setter(MenuItem.OverridesDefaultStyleProperty,true));
        itemStyle.Setters.Add(new Setter(Control.ForegroundProperty,white));
        itemStyle.Setters.Add(new Setter(Control.BackgroundProperty,B("#102B40")));
        itemStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(12,8,12,8)));
        itemStyle.Setters.Add(new Setter(Control.MinWidthProperty,150.0));
        var itemBorder=new FrameworkElementFactory(typeof(Border));itemBorder.Name="itemBorder";itemBorder.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));itemBorder.SetValue(Border.CornerRadiusProperty,new CornerRadius(4));itemBorder.SetValue(Border.PaddingProperty,new TemplateBindingExtension(Control.PaddingProperty));
        var presenter=new FrameworkElementFactory(typeof(ContentPresenter));presenter.SetValue(ContentPresenter.ContentSourceProperty,"Header");presenter.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);presenter.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Stretch);itemBorder.AppendChild(presenter);
        var itemTemplate=new ControlTemplate(typeof(MenuItem)){VisualTree=itemBorder};
        var hover=new Trigger{Property=MenuItem.IsHighlightedProperty,Value=true};hover.Setters.Add(new Setter(Border.BackgroundProperty,B("#1B4963"),"itemBorder"));hover.Setters.Add(new Setter(Border.BorderBrushProperty,B("#D8B75A"),"itemBorder"));hover.Setters.Add(new Setter(Border.BorderThicknessProperty,new Thickness(1),"itemBorder"));itemTemplate.Triggers.Add(hover);
        itemStyle.Setters.Add(new Setter(Control.TemplateProperty,itemTemplate));
        foreach(var item in items){item.Style=itemStyle;menu.Items.Add(item);}
        return menu;
    }
    string MemberDisplayName(string sicil)
    {
        if(String.IsNullOrWhiteSpace(sicil)) return "";
        try {
            var row=SetupDB.Q("SELECT display_name FROM users WHERE name=?",sicil);
            if(row.Rows.Count>0) {
                string saved=Convert.ToString(row.Rows[0][0]);
                if(!String.IsNullOrWhiteSpace(saved)) return saved.Trim();
            }
        } catch { }
        switch(sicil) {
            case "74826": return "MEHMET ALİ ŞAHİN";
            case "74835": return "ZEKİ AYDOĞAN";
            case "74841": return "LÜTFİ GÜLSÜN";
            case "74846": return "ÖMER ULU";
            case "74862": return "BEKİR ATA";
            case "74863": return "SEFA POÇAN";
            case "74868": return "İBRAHİM TÜRKOĞLU";
            case "74889": return "ŞÜKRÜ İNAN";
            case "74895": return "HATİCE KARAYILDIRIM";
            case "115787": return "HİKMET KARAKOCA";
            default: return sicil;
        }
    }
    static readonly string[] ChatEmojiGlyphs={"😀","😃","😄","😁","😆","😅","😂","🤣","😊","🙂","😉","😍","🥰","😘","😎","🤔","🙄","😢","😭","😡","😱","🥳","🤗","😴","👍","👎","👏","🙏","🤝","✌️","👌","💪","❤️","🧡","💛","💚","💙","💜","🖤","🤍","💔","💕","💞","🔥","🎉","✅","❌","💯","🌹","☕","⚖️","📌","📎","📣","⭐"};
    static string ChatEmojiSearchName(int index){string[] names={"gülen","mutlu","neşeli","diş gösteren","kahkaha","utangaç gülümseme","gülmek","kahkaha gözyaşı","gülümseme","hafif gülümseme","göz kırpma","aşık","kalpli gülümseme","öpücük","gözlüklü","düşünceli","umursamaz","üzgün","ağlayan","kızgın","şaşkın","parti","sarılma","uyku","beğen","beğenme","alkış","dua","tokalaşma","zafer","tamam","kas","kırmızı kalp","turuncu kalp","sarı kalp","yeşil kalp","mavi kalp","mor kalp","siyah kalp","beyaz kalp","kırık kalp","iki kalp","dönen kalpler","ateş","kutlama","onay","iptal","yüzde yüz","gül","kahve","adalet","raptiye","ataş","duyuru","yıldız"};return index>=0&&index<names.Length?names[index]:"";}

    TextBlock BuildChatBody(string text,Brush foreground,double fontSize){
        var block=new TextBlock{Foreground=foreground,FontSize=fontSize,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,5,0,5),FontFamily=new FontFamily("Segoe UI")};
        if(String.IsNullOrEmpty(text)){return block;}
        int pos=0;
        while(pos<text.Length){
            int best=-1,bestLen=0,bestIndex=-1;
            for(int i=0;i<ChatEmojiGlyphs.Length;i++){
                string glyph=ChatEmojiGlyphs[i];int at=text.IndexOf(glyph,pos,StringComparison.Ordinal);
                if(at>=0&&(best<0||at<best||(at==best&&glyph.Length>bestLen))){best=at;bestLen=glyph.Length;bestIndex=i;}
            }
            if(best<0){block.Inlines.Add(new Run(text.Substring(pos)));break;}
            if(best>pos)block.Inlines.Add(new Run(text.Substring(pos,best-pos)));
            string imagePath=Path.Combine(Dir,"Emoji"+bestIndex.ToString("00")+".png");
            if(File.Exists(imagePath)){
                var bmp=new BitmapImage();bmp.BeginInit();bmp.UriSource=new Uri(imagePath,UriKind.Absolute);bmp.CacheOption=BitmapCacheOption.OnLoad;bmp.EndInit();
                var image=new Image{Source=bmp,Width=fontSize+5,Height=fontSize+5,Stretch=Stretch.Uniform,VerticalAlignment=VerticalAlignment.Center};
                block.Inlines.Add(new InlineUIContainer(image){BaselineAlignment=BaselineAlignment.Center});
            }else block.Inlines.Add(new Run(ChatEmojiGlyphs[bestIndex]));
            pos=best+bestLen;
        }
        return block;
    }
    void MessagesWindow()
    {
        if (!authenticated) return;
        // Gönderenin kendi toplu duyurularını da ayrı bir okunma kaydıyla takip et.
        // Böylece yönetici her yeni toplu gönderimde +1 görür; sekmeyi açınca yalnızca kendi sayacı sıfırlanır.
        SetupDB.Q("CREATE TABLE IF NOT EXISTS broadcast_reads(user_sicil TEXT NOT NULL,sender_sicil TEXT NOT NULL,subject TEXT NOT NULL,body TEXT NOT NULL,created_at TEXT NOT NULL,PRIMARY KEY(user_sicil,sender_sicil,subject,body,created_at))");
        bool pro=IsProAdmin();
        var d=new Window { Owner=w, Title="BİLİRKİŞİ PRO — Mesajlaşma Merkezi", Width=Math.Min(1180,SystemParameters.WorkArea.Width*.97), Height=Math.Min(780,SystemParameters.WorkArea.Height*.92),
            MinWidth=Math.Min(900,SystemParameters.WorkArea.Width*.90), MinHeight=Math.Min(600,SystemParameters.WorkArea.Height*.82), WindowStartupLocation=WindowStartupLocation.CenterOwner,
            Background=B("#061A29"), Foreground=white, UseLayoutRounding=true, SnapsToDevicePixels=true };
        d.Resources.MergedDictionaries.Add(w.Resources);
        var root=new Grid{Margin=new Thickness(7)};
        root.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(0.34,GridUnitType.Star),MinWidth=235,MaxWidth=340});
        root.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(0.66,GridUnitType.Star),MinWidth=460});
        root.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
        d.Content=root;
        var left=new Border{Background=B("#0B2234"),BorderBrush=B("#294A62"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(12),Margin=new Thickness(0,0,7,0),Padding=new Thickness(8)};
        Grid.SetRow(left,0);root.Children.Add(left);
        var leftLayout=new Grid();
        leftLayout.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        leftLayout.RowDefinitions.Add(new RowDefinition{Height=new GridLength(1,GridUnitType.Star)});
        leftLayout.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        left.Child=leftLayout;
        var leftHeader=new StackPanel{Margin=new Thickness(2,3,2,7)};
        var topTools=new Grid{Margin=new Thickness(2,2,2,10)};
        topTools.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        topTools.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        var searchBox=new TextBox{Height=38,FontSize=12,Padding=new Thickness(12,0,8,0),TextAlignment=TextAlignment.Left,Margin=new Thickness(0,0,7,0),
            Background=B("#07192C"),Foreground=white,BorderBrush=B("#41637A"),VerticalContentAlignment=VerticalAlignment.Center,HorizontalContentAlignment=HorizontalAlignment.Left,ToolTip="İsim veya sicil numarasıyla sohbet ara"};
        const string searchHint="⌕  Kişi/Sicil ara...";
        searchBox.Text=searchHint;searchBox.Foreground=B("#8FA8B8");
        searchBox.GotFocus+=(s,e)=>{if(searchBox.Text==searchHint){searchBox.Text="";searchBox.Foreground=white;}};
        searchBox.LostFocus+=(s,e)=>{if(String.IsNullOrWhiteSpace(searchBox.Text)){searchBox.Text=searchHint;searchBox.Foreground=B("#8FA8B8");}};
        topTools.Children.Add(searchBox);
        var newMessage=Button("＋ Yeni Mesaj");newMessage.Height=38;newMessage.Padding=new Thickness(10,2,10,2);newMessage.Background=B("#008F7C");newMessage.FontSize=11;
        Grid.SetColumn(newMessage,1);topTools.Children.Add(newMessage);
        leftHeader.Children.Add(topTools);
        var selectionMode=false;
        var threadList=new ListBox{Background=Brushes.Transparent,Foreground=white,BorderThickness=new Thickness(0),Padding=new Thickness(0),
            HorizontalContentAlignment=HorizontalAlignment.Stretch,SelectionMode=SelectionMode.Single,
            ToolTip="Toplu seçim için bir sohbetin üzerine sağ tıklayın ve Seç'i kullanın."};
        threadList.ItemContainerStyle=new Style(typeof(ListBoxItem));
        threadList.ItemContainerStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty,HorizontalAlignment.Stretch));
        threadList.ItemContainerStyle.Setters.Add(new Setter(Control.BackgroundProperty,Brushes.Transparent));
        threadList.ItemContainerStyle.Setters.Add(new Setter(Control.BorderThicknessProperty,new Thickness(0)));
        threadList.ItemContainerStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(0)));
        ScrollViewer.SetVerticalScrollBarVisibility(threadList,ScrollBarVisibility.Auto);
        var tabs=new Grid{Margin=new Thickness(0,0,0,9)};tabs.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});tabs.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        var chatsTab=Button("●  Sohbetler");chatsTab.Height=38;chatsTab.Background=B("#008F7C");chatsTab.Margin=new Thickness(0,0,3,0);tabs.Children.Add(chatsTab);
        var broadcastTab=Button("");broadcastTab.Height=38;broadcastTab.FontSize=11;broadcastTab.Background=B("#173B54");broadcastTab.Margin=new Thickness(3,0,0,0);Grid.SetColumn(broadcastTab,1);
        // Duyurular etiketi ve sayacı tek bir yatay grup olarak ortalanır; rozet metnin üzerine binmez.
        var broadcastTabContent=new Grid{HorizontalAlignment=HorizontalAlignment.Stretch,VerticalAlignment=VerticalAlignment.Stretch};
        var broadcastTabGroup=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        var broadcastTabLabel=new TextBlock{Text="📢  Duyurular",Foreground=white,FontSize=11,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};
        broadcastTabGroup.Children.Add(broadcastTabLabel);
        var broadcastCountBadge=new Border{Background=B("#D93645"),CornerRadius=new CornerRadius(10),MinWidth=19,Height=19,Padding=new Thickness(4,0,4,0),Margin=new Thickness(6,0,0,0),VerticalAlignment=VerticalAlignment.Center,Visibility=Visibility.Collapsed};
        var broadcastCountText=new TextBlock{Foreground=Brushes.White,FontSize=10,FontWeight=FontWeights.Bold,TextAlignment=TextAlignment.Center,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center};
        broadcastCountBadge.Child=broadcastCountText;broadcastTabGroup.Children.Add(broadcastCountBadge);
        broadcastTabContent.Children.Add(broadcastTabGroup);broadcastTab.Content=broadcastTabContent;tabs.Children.Add(broadcastTab);
        Action updateBroadcastBadge=()=>{
            try{
                var countRows=SetupDB.Q(@"SELECT COUNT(*) AS total FROM (
                    SELECT sender_sicil,subject,body,created_at
                    FROM messages
                    WHERE is_broadcast=1 AND recipient_sicil=? AND (read_at IS NULL OR read_at='')
                    GROUP BY sender_sicil,subject,body,created_at
                    UNION
                    SELECT m.sender_sicil,m.subject,m.body,m.created_at
                    FROM messages m
                    WHERE m.is_broadcast=1 AND m.sender_sicil=?
                      AND NOT EXISTS(SELECT 1 FROM broadcast_reads br
                        WHERE br.user_sicil=? AND br.sender_sicil=m.sender_sicil
                          AND br.subject=m.subject AND br.body=m.body AND br.created_at=m.created_at)
                    GROUP BY m.sender_sicil,m.subject,m.body,m.created_at)",sessionName,sessionName,sessionName);
                int count=countRows.Rows.Count>0?Convert.ToInt32(countRows.Rows[0]["total"]):0;
                broadcastCountText.Text=count>99?"99+":count.ToString();
                broadcastCountBadge.Visibility=count>0?Visibility.Visible:Visibility.Collapsed;
            }catch{broadcastCountBadge.Visibility=Visibility.Collapsed;}
        };
        updateBroadcastBadge();
        var broadcastBadgeTimer=new System.Windows.Threading.DispatcherTimer();
        broadcastBadgeTimer.Interval=TimeSpan.FromSeconds(1);
        broadcastBadgeTimer.Tick+=(s,e)=>updateBroadcastBadge();
        broadcastBadgeTimer.Start();
        d.Closed+=(s,e)=>broadcastBadgeTimer.Stop();
        var threadCache=new List<MessageThread>();
        var memberCache=new List<MessageThread>();
        Action loadThreads=null;
        leftHeader.Children.Add(tabs);
        var deleteSelectedButton=Button("⌫  Seçilen Sohbetleri Sil");
        deleteSelectedButton.Height=34;deleteSelectedButton.Margin=new Thickness(0,0,0,7);
        deleteSelectedButton.Background=B("#8D3540");deleteSelectedButton.FontSize=11;
        deleteSelectedButton.Visibility=Visibility.Collapsed;
        deleteSelectedButton.ToolTip="İşaretlediğiniz sohbetlerin özel mesaj geçmişini sil";
        leftHeader.Children.Add(deleteSelectedButton);
        bool showBroadcasts=false;
        bool suppressThreadSelection=false;
        Func<bool> searching=()=>!String.IsNullOrWhiteSpace(searchBox.Text) && searchBox.Text!=searchHint;
        Func<MessageThread,bool> privateConversation=t=>t!=null && !String.IsNullOrWhiteSpace(t.Id)
            && t.Id!="__BROADCAST__" && threadCache.Contains(t);
        Func<List<string>> markedPeers=()=>{
            if(!selectionMode || showBroadcasts || searching())return new List<string>();
            return threadList.SelectedItems.Cast<MessageThread>().Where(privateConversation)
                .Where(t=>t.SelectionBoxVisibility==Visibility.Visible).Select(t=>t.Id).Distinct().ToList();
        };
        Action resetSelection=()=>{
            if(!selectionMode)return;
            threadList.UnselectAll();
            threadList.SelectionMode=SelectionMode.Single;
            selectionMode=false;
            deleteSelectedButton.Visibility=Visibility.Collapsed;
        };
        Action refreshBulkDeleteButton=()=>{
            int count=markedPeers().Count;
            deleteSelectedButton.Content="⌫  Seçilen "+count+" Sohbeti Sil";
            deleteSelectedButton.Visibility=count>0?Visibility.Visible:Visibility.Collapsed;
        };
        threadList.SelectionChanged+=(s,e)=>refreshBulkDeleteButton();
        Grid.SetRow(leftHeader,0);leftLayout.Children.Add(leftHeader);
        var itemTemplate=new DataTemplate(typeof(MessageThread));
        var cardFactory=new FrameworkElementFactory(typeof(Border));cardFactory.SetValue(Border.BackgroundProperty,B("#0D2B40"));
        cardFactory.SetValue(Border.BorderBrushProperty,B("#21465D"));cardFactory.SetValue(Border.BorderThicknessProperty,new Thickness(0,0,0,1));
        cardFactory.SetValue(Border.CornerRadiusProperty,new CornerRadius(0));
        cardFactory.SetValue(Border.PaddingProperty,new Thickness(9,8,9,8));
        cardFactory.SetValue(Border.MarginProperty,new Thickness(0,0,0,1));
        cardFactory.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Stretch);
        var cardDock=new FrameworkElementFactory(typeof(DockPanel));cardDock.SetValue(DockPanel.LastChildFillProperty,true);
        // Görsel çoklu seçim kutusu: kullanıcı Ctrl kısayolunu bilmeden sohbetleri seçebilir.
        var selectCheck=new FrameworkElementFactory(typeof(CheckBox));
        selectCheck.SetValue(UIElement.IsHitTestVisibleProperty,false);
        selectCheck.SetValue(UIElement.FocusableProperty,false);
        selectCheck.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        selectCheck.SetValue(FrameworkElement.MarginProperty,new Thickness(0,0,9,0));
        selectCheck.SetValue(FrameworkElement.WidthProperty,18.0);
        selectCheck.SetValue(FrameworkElement.ToolTipProperty,"Bu sohbeti seç");
        selectCheck.SetBinding(UIElement.VisibilityProperty,new System.Windows.Data.Binding("SelectionBoxVisibility"));
        selectCheck.SetBinding(ToggleButton.IsCheckedProperty,new System.Windows.Data.Binding("IsSelected"){
            RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(ListBoxItem),1),Mode=BindingMode.OneWay});
        selectCheck.SetValue(DockPanel.DockProperty,Dock.Left);
        cardDock.AppendChild(selectCheck);
        var avatar=new FrameworkElementFactory(typeof(Border));avatar.SetValue(Border.WidthProperty,38.0);avatar.SetValue(Border.HeightProperty,38.0);
        avatar.SetValue(Border.CornerRadiusProperty,new CornerRadius(19));avatar.SetValue(Border.BackgroundProperty,B("#24536C"));
        avatar.SetValue(Border.MarginProperty,new Thickness(0,0,9,0));avatar.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        avatar.SetValue(DockPanel.DockProperty,Dock.Left);
        var avatarText=new FrameworkElementFactory(typeof(TextBlock));avatarText.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("Avatar"));
        avatarText.SetValue(TextBlock.ForegroundProperty,Brushes.White);avatarText.SetValue(TextBlock.FontSizeProperty,13.0);
        avatarText.SetValue(TextBlock.FontWeightProperty,FontWeights.SemiBold);avatarText.SetValue(TextBlock.HorizontalAlignmentProperty,HorizontalAlignment.Center);
        avatarText.SetValue(TextBlock.VerticalAlignmentProperty,VerticalAlignment.Center);avatar.AppendChild(avatarText);cardDock.AppendChild(avatar);
        var unreadBadge=new FrameworkElementFactory(typeof(Border));unreadBadge.SetValue(Border.BackgroundProperty,B("#00A884"));
        unreadBadge.SetValue(Border.CornerRadiusProperty,new CornerRadius(10));unreadBadge.SetValue(Border.MinWidthProperty,17.0);
        unreadBadge.SetValue(Border.HeightProperty,17.0);unreadBadge.SetValue(Border.PaddingProperty,new Thickness(4,0,4,0));
        unreadBadge.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        unreadBadge.SetValue(FrameworkElement.MarginProperty,new Thickness(6,0,0,0));unreadBadge.SetValue(DockPanel.DockProperty,Dock.Right);
        unreadBadge.SetBinding(UIElement.VisibilityProperty,new System.Windows.Data.Binding("UnreadCount"){Converter=new IntToVisibilityConverter()});
        var unreadText=new FrameworkElementFactory(typeof(TextBlock));unreadText.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("UnreadCount"));
        unreadText.SetValue(TextBlock.ForegroundProperty,Brushes.White);unreadText.SetValue(TextBlock.FontSizeProperty,9.0);
        unreadText.SetValue(TextBlock.FontWeightProperty,FontWeights.Bold);unreadText.SetValue(TextBlock.HorizontalAlignmentProperty,HorizontalAlignment.Center);
        unreadText.SetValue(TextBlock.VerticalAlignmentProperty,VerticalAlignment.Center);unreadBadge.AppendChild(unreadText);cardDock.AppendChild(unreadBadge);
        var cardStack=new FrameworkElementFactory(typeof(StackPanel));cardStack.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        var topLine=new FrameworkElementFactory(typeof(DockPanel));topLine.SetValue(DockPanel.LastChildFillProperty,true);
        var timeText=new FrameworkElementFactory(typeof(TextBlock));timeText.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("LastDate"));
        timeText.SetValue(TextBlock.ForegroundProperty,B("#A9C0D0"));timeText.SetValue(TextBlock.FontSizeProperty,9.5);
        timeText.SetValue(TextBlock.MarginProperty,new Thickness(6,0,0,0));timeText.SetValue(TextBlock.VerticalAlignmentProperty,VerticalAlignment.Center);
        timeText.SetValue(DockPanel.DockProperty,Dock.Right);topLine.AppendChild(timeText);
        var nameText=new FrameworkElementFactory(typeof(TextBlock));nameText.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("Name"));
        nameText.SetValue(TextBlock.ForegroundProperty,gold);nameText.SetValue(TextBlock.FontSizeProperty,12.5);
        nameText.SetValue(TextBlock.FontWeightProperty,FontWeights.SemiBold);nameText.SetValue(TextBlock.TextTrimmingProperty,TextTrimming.CharacterEllipsis);
        topLine.AppendChild(nameText);cardStack.AppendChild(topLine);
        var messagePreview=new FrameworkElementFactory(typeof(TextBlock));messagePreview.SetBinding(TextBlock.TextProperty,new System.Windows.Data.Binding("Preview"));
        messagePreview.SetValue(TextBlock.ForegroundProperty,B("#D4E0E7"));messagePreview.SetValue(TextBlock.FontSizeProperty,10.5);
        messagePreview.SetValue(TextBlock.TextTrimmingProperty,TextTrimming.CharacterEllipsis);messagePreview.SetValue(TextBlock.MarginProperty,new Thickness(0,3,0,0));
        cardStack.AppendChild(messagePreview);cardDock.AppendChild(cardStack);cardFactory.AppendChild(cardDock);
        itemTemplate.VisualTree=cardFactory;threadList.ItemTemplate=itemTemplate;
        var leftFooter=new Border{Background=B("#0A2031"),BorderBrush=B("#1C3E54"),BorderThickness=new Thickness(0,1,0,0),Padding=new Thickness(12,11,12,10),Margin=new Thickness(0,7,0,0),MinHeight=46};
        var leftFooterText=Label("● Sohbetler  •  Özel okunmamış",B("#C4D5E0"),12);
        leftFooterText.FontWeight=FontWeights.SemiBold;
        leftFooterText.VerticalAlignment=VerticalAlignment.Center;
        leftFooter.Child=leftFooterText;
        // DockPanel'de dolduran son öğe olmalıdır: önce footer'ı alta sabitle, sohbet listesini en son ekleyerek kalan alanı doldurt.
        // Sohbet özeti her zaman sol panelin en alt satırında kalır; listeyle yan yana gelemez.
        Grid.SetRow(threadList,1);leftLayout.Children.Add(threadList);
        Grid.SetRow(leftFooter,2);leftLayout.Children.Add(leftFooter);
        var right=new Border{Background=B("#071D2D"),BorderBrush=B("#294A62"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(12),Margin=new Thickness(7,0,0,0),Padding=new Thickness(10)};
        Grid.SetColumn(right,1);Grid.SetRow(right,0);root.Children.Add(right);
        var chat=new DockPanel{LastChildFill=true};right.Child=chat;
        var chatHeader=new Grid{Margin=new Thickness(7,3,7,10),MinHeight=62};
        chatHeader.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        chatHeader.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        chatHeader.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        chatHeader.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        chatHeader.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        var chatAvatar=new Border{Width=42,Height=42,CornerRadius=new CornerRadius(21),Background=B("#69458D"),Margin=new Thickness(0,0,10,0),VerticalAlignment=VerticalAlignment.Center,
            Child=new TextBlock{Text="?",Foreground=white,FontSize=17,FontWeight=FontWeights.SemiBold,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center}};
        chatHeader.Children.Add(chatAvatar);
        var chatIdentity=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        chatIdentity.Children.Add(Label("Bir kişi veya duyuru seçin",gold,17));
        chatIdentity.Children.Add(Label("Sohbet geçmişi",B("#A9C0D0"),11));
        Grid.SetColumn(chatIdentity,1);chatHeader.Children.Add(chatIdentity);
        string selectedPeer=null;
        var chatActions=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
        var searchActionButton=Button("⌕");searchActionButton.Width=40;searchActionButton.Height=40;searchActionButton.Margin=new Thickness(3,0,3,0);searchActionButton.Background=B("#173B54");searchActionButton.ToolTip="Bu sohbette mesaj ara";chatActions.Children.Add(searchActionButton);
        var optionsActionButton=Button("⋮");optionsActionButton.Width=40;optionsActionButton.Height=40;optionsActionButton.Margin=new Thickness(3,0,3,0);optionsActionButton.Background=B("#173B54");optionsActionButton.ToolTip="Diğer işlemler";chatActions.Children.Add(optionsActionButton);
        Grid.SetColumn(chatActions,2);chatHeader.Children.Add(chatActions);
        var chatSearch=new TextBox{Height=32,FontSize=12,Padding=new Thickness(9,4,9,4),TextAlignment=TextAlignment.Center,Margin=new Thickness(0,7,0,0),Visibility=Visibility.Collapsed,
            Background=B("#07192C"),Foreground=white,BorderBrush=B("#41637A"),VerticalContentAlignment=VerticalAlignment.Center,ToolTip="Bu konuşmadaki mesajlarda ara"};
        Grid.SetRow(chatSearch,1);Grid.SetColumnSpan(chatSearch,3);chatHeader.Children.Add(chatSearch);
        searchActionButton.Click+=(s,e)=>{chatSearch.Visibility=chatSearch.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;if(chatSearch.Visibility==Visibility.Visible){chatSearch.Focus();chatSearch.SelectAll();}else chatSearch.Clear();};
        var refreshMenu=new MenuItem{Header="Sohbetleri yenile"};refreshMenu.Click+=(s,e)=>{updateBroadcastBadge();if(loadThreads!=null)loadThreads();};
        var closeMenu=new MenuItem{Header="Mesajlaşmayı kapat"};closeMenu.Click+=(s,e)=>d.Close();
        var deleteChatMenu=new MenuItem{Header="Sohbeti Sil"};
        var headerMenu=BuildMessagingMenu(optionsActionButton,true,refreshMenu,deleteChatMenu,closeMenu);
        optionsActionButton.ContextMenu=headerMenu;
        optionsActionButton.Click+=(s,e)=>{headerMenu.PlacementTarget=optionsActionButton;headerMenu.IsOpen=true;};
        DockPanel.SetDock(chatHeader,Dock.Top);chat.Children.Add(chatHeader);
        var messagesScroll=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,
            Background=B("#061F2D"),Padding=new Thickness(8),HorizontalAlignment=HorizontalAlignment.Stretch,VerticalAlignment=VerticalAlignment.Stretch};
        var messagesPanel=new StackPanel{Margin=new Thickness(5),HorizontalAlignment=HorizontalAlignment.Stretch};
        messagesScroll.Content=messagesPanel;
        var searchableMessages=new List<Tuple<string,Border>>();
        chatSearch.TextChanged+=(s,e)=>{
            string term=(chatSearch.Text??"").Trim();
            foreach(var match in searchableMessages){match.Item2.BorderBrush=B("#294A62");match.Item2.BorderThickness=new Thickness(1);}
            if(term.Length==0)return;
            var found=searchableMessages.FirstOrDefault(x=>x.Item1.IndexOf(term,StringComparison.CurrentCultureIgnoreCase)>=0);
            if(found!=null){found.Item2.BorderBrush=gold;found.Item2.BorderThickness=new Thickness(2);found.Item2.BringIntoView();}
        };
        chatSearch.KeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Enter){e.Handled=true;string term=(chatSearch.Text??"").Trim();var found=searchableMessages.FirstOrDefault(x=>x.Item1.IndexOf(term,StringComparison.CurrentCultureIgnoreCase)>=0);if(found!=null){found.Item2.BringIntoView();found.Item2.BorderBrush=gold;found.Item2.BorderThickness=new Thickness(2);}else ProDialog.Show(d,"Bu sohbette eşleşen mesaj bulunamadı.");}};
        var bottom=new StackPanel{Margin=new Thickness(0,8,0,0)};
        var composer=new Grid{Visibility=Visibility.Collapsed,Margin=new Thickness(2,0,2,1)};
        composer.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        composer.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        composer.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        var emojiButton=Button("😊");emojiButton.Width=46;emojiButton.Height=46;emojiButton.FontFamily=new System.Windows.Media.FontFamily("Segoe UI Emoji");emojiButton.FontSize=21;emojiButton.Margin=new Thickness(0,0,8,0);emojiButton.Background=B("#173B54");
        Grid.SetColumn(emojiButton,0);composer.Children.Add(emojiButton);
        var composeText=new TextBox{MinHeight=46,MaxHeight=104,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,
            FontFamily=new System.Windows.Media.FontFamily("Segoe UI Emoji"),
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Padding=new Thickness(10,6,10,6),FontSize=13,
            VerticalContentAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,8,0),ToolTip="Mesajınızı yazın. Enter gönderir, Shift+Enter yeni satır açar."};
        Grid.SetColumn(composeText,1);composer.Children.Add(composeText);
        var sendChat=Button("➤");sendChat.Width=48;sendChat.Height=46;sendChat.FontSize=20;sendChat.Background=B("#008F7C");sendChat.ToolTip="Mesajı gönder";
        Grid.SetColumn(sendChat,2);composer.Children.Add(sendChat);
        bottom.Children.Add(composer);
        DockPanel.SetDock(bottom,Dock.Bottom);chat.Children.Add(bottom);
        // Scroll area is the final DockPanel child so it fills the space between header and composer.
        chat.Children.Add(messagesScroll);
        var emojiPopup=new Popup{PlacementTarget=emojiButton,Placement=PlacementMode.Top,StaysOpen=false,AllowsTransparency=true,PopupAnimation=PopupAnimation.Fade};
        var emojiBorder=new Border{Background=B("#0B263A"),BorderBrush=B("#41647B"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(12),Padding=new Thickness(7),Width=278,MaxHeight=220};
        var emojiPanel=new DockPanel();
        // Arama kutusu kaldirildi; kategori ve emoji simgeleri ortalanmis satirlarda gosterilir.
        var emojiCategories=new UniformGrid{Columns=5,Height=34,Margin=new Thickness(0,0,0,6),HorizontalAlignment=HorizontalAlignment.Stretch};
        DockPanel.SetDock(emojiCategories,Dock.Top);emojiPanel.Children.Add(emojiCategories);
        var emojiRows=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};
        var emojiScroll=new ScrollViewer{Content=emojiRows,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,MaxHeight=166,Width=260};
        emojiPanel.Children.Add(emojiScroll);emojiBorder.Child=emojiPanel;emojiPopup.Child=emojiBorder;
        int[][] emojiGroups={Enumerable.Range(0,24).ToArray(),Enumerable.Range(32,11).ToArray(),Enumerable.Range(24,8).ToArray(),Enumerable.Range(43,12).ToArray(),Enumerable.Range(0,ChatEmojiGlyphs.Length).ToArray()};
        string[] emojiCategoryNames={"😊","❤️","👍","✨","▦"};
        int activeEmojiGroup=0;
        Action<int> showEmojiGroup=(group)=>{
            activeEmojiGroup=group;emojiRows.Children.Clear();
            int[] emojiIndexes=emojiGroups[group];
            const int columns=6;
            for(int offset=0;offset<emojiIndexes.Length;offset+=columns){
                var emojiRow=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
                foreach(int emojiIndex in emojiIndexes.Skip(offset).Take(columns)){
                    string coloredEmoji=ChatEmojiGlyphs[emojiIndex];
                    if(!coloredEmoji.Contains("\uFE0F") && coloredEmoji.Any(ch=>(ch >= '\uD800' && ch <= '\uDBFF') || (ch >= '\u2600' && ch <= '\u27FF'))) coloredEmoji += "\uFE0F";
                    var eb=new Button{Width=34,Height=34,Margin=new Thickness(1.5),Padding=new Thickness(1),Background=B("#153A51"),BorderBrush=B("#294F66"),ToolTip=coloredEmoji,UseLayoutRounding=true,FontSize=19,HorizontalContentAlignment=HorizontalAlignment.Center,VerticalContentAlignment=VerticalAlignment.Center};
                    string emojiFile=Path.Combine(Dir,"Emoji"+emojiIndex.ToString("00")+".png");
                    if(File.Exists(emojiFile)){
                        var bmp=new BitmapImage();bmp.BeginInit();bmp.UriSource=new Uri(emojiFile,UriKind.Absolute);bmp.CacheOption=BitmapCacheOption.OnLoad;bmp.EndInit();
                        eb.Content=new Image{Source=bmp,Width=26,Height=26,Stretch=Stretch.Uniform,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
                    }else eb.Content=new TextBlock{Text=coloredEmoji,FontFamily=new FontFamily("Segoe UI Emoji"),FontSize=21,Foreground=white,VerticalAlignment=VerticalAlignment.Center,HorizontalAlignment=HorizontalAlignment.Center,TextAlignment=TextAlignment.Center};
                    eb.Click+=(ss,ee)=>{int pos=composeText.SelectionStart;composeText.Text=composeText.Text.Insert(pos,coloredEmoji);composeText.SelectionStart=pos+coloredEmoji.Length;composeText.Focus();emojiPopup.IsOpen=false;};
                    emojiRow.Children.Add(eb);
                }
                emojiRows.Children.Add(emojiRow);
            }
            for(int i=0;i<emojiCategories.Children.Count;i++){
                var cb=emojiCategories.Children[i] as Button;if(cb!=null)cb.Background=B(i==group?"#008F7C":"#153A51");
            }
        };
        for(int i=0;i<emojiCategoryNames.Length;i++){
            int group=i;var categoryButton=Button(emojiCategoryNames[i]);categoryButton.FontSize=19;categoryButton.Height=36;categoryButton.Margin=new Thickness(2);categoryButton.Padding=new Thickness(0);categoryButton.HorizontalContentAlignment=HorizontalAlignment.Center;categoryButton.VerticalContentAlignment=VerticalAlignment.Center;categoryButton.Background=B(i==0?"#008F7C":"#153A51");categoryButton.ToolTip=new[]{"Yüz ifadeleri","Kalpler","El hareketleri","Semboller ve nesneler","Tüm emojiler"}[i];
            categoryButton.Click+=(ss,ee)=>showEmojiGroup(group);emojiCategories.Children.Add(categoryButton);
        }
        showEmojiGroup(0);
        emojiButton.ToolTip="Emoji paneli (Ctrl+E)";
        emojiButton.Click+=(s,e)=>{emojiPopup.IsOpen=!emojiPopup.IsOpen;};
        d.PreviewKeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.E&&System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Control)){e.Handled=true;emojiPopup.IsOpen=!emojiPopup.IsOpen;}};
        Action sendInChat=()=>{
            if(String.IsNullOrWhiteSpace(selectedPeer))return;
            string body=composeText.Text.Trim();if(body.Length==0)return;
            try{
                if(SetupDB.Q("SELECT name FROM users WHERE name=?",selectedPeer).Rows.Count!=1)throw new Exception("Alıcı sicili bulunamadı.");
                SetupDB.Q("INSERT INTO messages(sender_sicil,recipient_sicil,subject,body,created_at,is_broadcast) VALUES(?,?,?,?,?,0)",
                    sessionName,selectedPeer,"Mesaj",body,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                composeText.Clear();

                // Mesajdan sonra arama filtresini kaldır ve sohbet listesini
                // UI olayları tamamlandıktan sonra yeniden yükle. Böylece yeni sohbet
                // sekme değiştirilmeye gerek kalmadan anında sol listede görünür.
                string sentPeer=selectedPeer;
                showBroadcasts=false;
                chatsTab.Background=B("#008C80");
                broadcastTab.Background=B("#173B54");
                searchBox.Clear();
                System.Windows.Application.Current.Dispatcher.BeginInvoke(
                    new Action(()=>{
                        try{
                            showBroadcasts=false;
                            chatsTab.Background=B("#008C80");
                            broadcastTab.Background=B("#173B54");
                            if(loadThreads!=null)loadThreads();
                            var refreshedThread=threadList.Items.Cast<MessageThread>()
                                .FirstOrDefault(x=>x.Id==sentPeer);
                            if(refreshedThread==null){
                                // Veritabanı liste sorgusu gecikirse yeni sohbeti görünür tut.
                                var member=memberCache.FirstOrDefault(x=>x.Id==sentPeer);
                                if(member!=null){
                                    refreshedThread=new MessageThread{Id=member.Id,Name=member.Name,
                                        Sicil=member.Sicil,Preview=member.Sicil+" · "+body,
                                        LastDate=DateTime.Now.ToString("HH:mm"),Avatar=member.Avatar};
                                    threadCache.Add(refreshedThread);
                                    threadList.Items.Add(refreshedThread);
                                }
                            }
                            if(refreshedThread!=null){
                                threadList.SelectedItem=null;
                                threadList.SelectedItem=refreshedThread;
                                threadList.ScrollIntoView(refreshedThread);
                            }
                        }catch(Exception refreshError){
                            System.Diagnostics.Debug.WriteLine("Sohbet listesi yenileme: "+refreshError.Message);
                        }
                    }),System.Windows.Threading.DispatcherPriority.Background);
                composeText.Focus();
            }catch(Exception ex){ProDialog.Show(w,ex.Message);}
        };
        deleteChatMenu.Click+=(s,e)=>{
            string peer=selectedPeer;
            if(String.IsNullOrWhiteSpace(peer))return;
            try{
                SetupDB.Q("DELETE FROM messages WHERE is_broadcast=0 AND ((sender_sicil=? AND recipient_sicil=?) OR (sender_sicil=? AND recipient_sicil=?))",sessionName,peer,peer,sessionName);
                selectedPeer=null;messagesPanel.Children.Clear();searchableMessages.Clear();chatSearch.Clear();
                chatIdentity.Children.Clear();chatIdentity.Children.Add(Label("Bir kişi veya duyuru seçin",gold,16));chatIdentity.Children.Add(Label("Sohbet geçmişi silindi.",B("#A9C0D0"),11));
                composer.Visibility=Visibility.Collapsed;
                loadThreads();
                UpdateBell();
            }catch(Exception ex){ProDialog.Show(w,"Sohbet silinemedi: "+ex.Message);}
        };
        deleteChatMenu.IsEnabled=false;
        optionsActionButton.IsEnabled=true;
        sendChat.Click+=(s,e)=>sendInChat();
        bool replacingShortcut=false;
        var chatShortcuts=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase){
            {":-D","😄"},{":D","😄"},{":-)","🙂"},{":)","🙂"},{":-(","🙁"},{":(","🙁"},{";)","😉"},{":P","😛"},{":O","😮"},{":'(","😢"},{"<3","❤️"},{":*","😘"}
        };
        composeText.TextChanged+=(s,e)=>{
            if(replacingShortcut)return;
            int caret=composeText.CaretIndex;
            if(caret<=0)return;
            foreach(var shortcut in chatShortcuts.OrderByDescending(x=>x.Key.Length)){
                int start=caret-shortcut.Key.Length;
                if(start<0)continue;
                if(String.Compare(composeText.Text,start,shortcut.Key,0,shortcut.Key.Length,StringComparison.OrdinalIgnoreCase)!=0)continue;
                replacingShortcut=true;
                composeText.Text=composeText.Text.Remove(start,shortcut.Key.Length).Insert(start,shortcut.Value);
                composeText.CaretIndex=start+shortcut.Value.Length;
                replacingShortcut=false;
                break;
            }
        };
        composeText.PreviewKeyDown+=(s,e)=>{
            if(e.Key==System.Windows.Input.Key.Enter && !System.Windows.Input.Keyboard.Modifiers.HasFlag(System.Windows.Input.ModifierKeys.Shift)){
                e.Handled=true;
                sendInChat();
            }
        };
        newMessage.Click+=(s,e)=>{d.Close();MessagesSendWindow();};
        Action applyThreadFilter=()=>{
            threadList.Items.Clear();
            string filter=(searchBox.Text??"").Trim();
            if(filter==searchHint)filter="";
            var visible=new List<MessageThread>();
            foreach(var t in threadCache){
                if((t.Id=="__BROADCAST__")!=showBroadcasts)continue;
                string hay=t.Name+" "+t.Sicil+" "+t.Preview;
                if(filter.Length==0||hay.IndexOf(filter,StringComparison.CurrentCultureIgnoreCase)>=0)visible.Add(t);
            }
            // Arama yalnızca daha önce mesajlaşılmış kişileri değil, kayıtlı bütün üyeleri de bulur.
            if(!showBroadcasts && filter.Length>0){
                foreach(var member in memberCache){
                    string hay=member.Name+" "+member.Sicil;
                    if(hay.IndexOf(filter,StringComparison.CurrentCultureIgnoreCase)>=0 && !visible.Any(x=>x.Id==member.Id))visible.Add(member);
                }
            }
            foreach(var item in visible){
                bool isExistingConversation=threadCache.Any(x=>x.Id==item.Id && x.Id!="__BROADCAST__" && !String.IsNullOrWhiteSpace(x.Id));
                item.SelectionBoxVisibility=(selectionMode && isExistingConversation)?Visibility.Visible:Visibility.Collapsed;
                threadList.Items.Add(item);
            }
        };
        Action clearRightConversationPanel=()=>{
            selectedPeer=null;
            deleteChatMenu.IsEnabled=false;
            composer.Visibility=Visibility.Collapsed;
            messagesPanel.Children.Clear();
            searchableMessages.Clear();
            chatSearch.Clear();
            chatSearch.Visibility=Visibility.Collapsed;
            chatIdentity.Children.Clear();
            chatIdentity.Children.Add(Label("Bir kişi veya duyuru seçin",gold,16));
            chatIdentity.Children.Add(Label("Sohbet geçmişi",B("#A9C0D0"),11));
            ((TextBlock)chatAvatar.Child).Text="?";
            chatAvatar.Background=B("#24536C");
        };
        chatsTab.Click+=(s,e)=>{
            resetSelection();
            showBroadcasts=false;
            chatsTab.Background=B("#008C80");
            broadcastTab.Background=B("#173B54");

            // Sekme değişiminde önce eski duyuru seçimini olay işleyicisinden izole et.
            // Böylece eski duyuru balonları Sohbetler paneline yeniden çizilemez.
            suppressThreadSelection=true;
            threadList.UnselectAll();
            threadList.SelectedItem=null;
            clearRightConversationPanel();
            applyThreadFilter();
            suppressThreadSelection=false;

            // Sohbet listesi boşsa panel temiz kalır; doluysa ilk özel sohbet açılır.
            if(threadList.Items.Count>0)threadList.SelectedIndex=0;
        };
        broadcastTab.Click+=(s,e)=>{
            resetSelection();
            showBroadcasts=true;
            broadcastTab.Background=B("#008C80");
            chatsTab.Background=B("#173B54");
            suppressThreadSelection=true;
            threadList.UnselectAll();
            threadList.SelectedItem=null;
            clearRightConversationPanel();
            applyThreadFilter();
            suppressThreadSelection=false;

            // Duyurular sekmesi açıldığında okunmamış durumunu güncelle.
            try{
                SetupDB.Q("UPDATE messages SET read_at=? WHERE is_broadcast=1 AND recipient_sicil=? AND (read_at IS NULL OR read_at='')",
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),sessionName);
                SetupDB.Q(@"INSERT OR IGNORE INTO broadcast_reads(user_sicil,sender_sicil,subject,body,created_at)
                    SELECT ?,sender_sicil,subject,body,created_at FROM messages
                    WHERE is_broadcast=1 AND sender_sicil=?
                    GROUP BY sender_sicil,subject,body,created_at",sessionName,sessionName);
                updateBroadcastBadge();
            }catch(Exception ex){ProDialog.Show(w,"Duyurular okunamadı: "+ex.Message);}

            if(threadList.Items.Count>0)threadList.SelectedIndex=0;
        };
        loadThreads=()=>{
            resetSelection();
            threadCache.Clear();memberCache.Clear();threadList.Items.Clear();
            foreach(DataRow memberRow in SetupDB.Q("SELECT name,COALESCE(NULLIF(display_name,''),name) AS display_name FROM users WHERE name<>? ORDER BY display_name,name",sessionName).Rows){
                string memberSicil=Convert.ToString(memberRow["name"]),memberName=Convert.ToString(memberRow["display_name"]);
                memberCache.Add(new MessageThread{Id=memberSicil,Name=memberName,Sicil=memberSicil,Preview="Yeni sohbet başlat",LastDate="",Avatar=Initials(memberName)});
            }
            string sql=@"SELECT thread_key,MAX(peer_label) AS peer_label,MAX(created_at) AS last_date
                FROM (
                  SELECT CASE WHEN is_broadcast=1 THEN '__BROADCAST__'
                              WHEN sender_sicil=? THEN recipient_sicil ELSE sender_sicil END AS thread_key,
                         CASE WHEN is_broadcast=1 THEN 'DUYURULAR'
                              WHEN sender_sicil=? THEN recipient_sicil ELSE sender_sicil END AS peer_label,
                         created_at
                  FROM messages WHERE sender_sicil=? OR recipient_sicil=?
                ) GROUP BY thread_key ORDER BY last_date DESC";
            var rows=SetupDB.Q(sql,sessionName,sessionName,sessionName,sessionName);
            foreach(DataRow r in rows.Rows){
                string key=Convert.ToString(r["thread_key"]),label=Convert.ToString(r["peer_label"]);
                if(key!="__BROADCAST__"){
                    label=MemberDisplayName(key);
                }
                var last=SetupDB.Q(key=="__BROADCAST__"
                    ?"SELECT subject,body,created_at FROM messages WHERE is_broadcast=1 AND (sender_sicil=? OR recipient_sicil=?) ORDER BY id DESC LIMIT 1"
                    :"SELECT subject,body,created_at FROM messages WHERE is_broadcast=0 AND ((sender_sicil=? AND recipient_sicil=?) OR (sender_sicil=? AND recipient_sicil=?)) ORDER BY id DESC LIMIT 1",
                    key=="__BROADCAST__"?new[]{sessionName,sessionName}:new[]{sessionName,key,key,sessionName});
                string preview="";
                string lastDate=Convert.ToString(r["last_date"]);
                if(last.Rows.Count>0){
                    string subject=Convert.ToString(last.Rows[0]["subject"]);
                    string body=Convert.ToString(last.Rows[0]["body"]);
                    preview=String.IsNullOrWhiteSpace(subject)||subject=="Mesaj"||String.Equals(subject,body,StringComparison.Ordinal)
                        ?body:subject+" — "+body;
                }
                if(preview.Length>68)preview=preview.Substring(0,68)+"…";
                DateTime parsedDate;if(DateTime.TryParse(lastDate,out parsedDate))lastDate=parsedDate.ToString("HH:mm");
                string displayName=key=="__BROADCAST__"?"Duyurular":label;
                string sicil=key=="__BROADCAST__"?"Tüm üyelere":key;
                int unreadCount=0;
                if(key!="__BROADCAST__"){
                    var unreadRows=SetupDB.Q("SELECT COUNT(*) AS total FROM messages WHERE is_broadcast=0 AND sender_sicil=? AND recipient_sicil=? AND (read_at IS NULL OR read_at='')",key,sessionName);
                    if(unreadRows.Rows.Count>0)unreadCount=Convert.ToInt32(unreadRows.Rows[0]["total"]);
                }
                threadCache.Add(new MessageThread{Id=key,Display=label+"\\n"+preview+"\\n"+lastDate,
                    Name=displayName,Sicil=sicil,Preview=(String.IsNullOrWhiteSpace(preview)?sicil:sicil+" · "+preview),LastDate=lastDate,Avatar=key=="__BROADCAST__"?"📣":Initials(displayName),UnreadCount=unreadCount});
            }
            if(!threadCache.Any(x=>x.Id=="__BROADCAST__"))
                threadCache.Add(new MessageThread{Id="__BROADCAST__",Name="Duyurular",Sicil="Toplu bildirimler",Preview="Henüz duyuru bulunmuyor",Avatar="📣"});
            if(!threadCache.Any(x=>x.Id!="__BROADCAST__"))threadCache.Add(new MessageThread{Id="",Name="Henüz mesajınız yok",Sicil="",Preview="Yeni bir mesaj başlatabilirsiniz.",Avatar="?"});
            applyThreadFilter();
            int totalUnread=threadCache.Where(x=>x.Id!="__BROADCAST__").Sum(x=>x.UnreadCount);
            int totalChats=threadCache.Count(x=>x.Id!="__BROADCAST__"&&!String.IsNullOrEmpty(x.Id));
            leftFooterText.Text=totalChats+" Sohbet  •  "+totalUnread+" Özel okunmamış";
            updateBroadcastBadge();
        };
        // Arama her zaman özel sohbet listesinde çalışır; eski Duyurular görünümü
        // arama sonuçları seçilene kadar sağ panelde asılı kalmaz.
        Action clearRightForSearch=()=>{
            selectedPeer=null;
            deleteChatMenu.IsEnabled=false;
            composer.Visibility=Visibility.Collapsed;
            messagesPanel.Children.Clear();searchableMessages.Clear();chatSearch.Clear();
            chatIdentity.Children.Clear();
            chatIdentity.Children.Add(Label("Bir kişi veya duyuru seçin",gold,16));
            chatIdentity.Children.Add(Label("Sohbet geçmişi",B("#A9C0D0"),11));
            ((TextBlock)chatAvatar.Child).Text="?";
            chatAvatar.Background=B("#24536C");
        };
        Action<MessageThread> openThreadFromSearch=target=>{
            if(target==null||String.IsNullOrWhiteSpace(target.Id))return;
            // Aynı satıra tekrar Enter/çift tıklama da SelectionChanged'i tetiklesin.
            threadList.SelectedItem=null;
            threadList.SelectedItem=target;
            threadList.ScrollIntoView(target);
        };
        // Arama metni ile açık sohbet birbirinden bağımsızdır.
        // Aramaya ilk girildiğinde eski duyuru/sohbet görünümü temizlenir;
        // arama metni silindiğinde ise seçilmiş kişi ve sağdaki sohbet korunur.
        bool searchWasActive=false;
        searchBox.TextChanged+=(s,e)=>{
            string query=(searchBox.Text??"").Trim();
            if(query==searchHint)query="";
            resetSelection();
            if(query.Length>0){
                showBroadcasts=false;
                chatsTab.Background=B("#008C80");broadcastTab.Background=B("#173B54");
                if(!searchWasActive)clearRightForSearch();
                searchWasActive=true;
            }else{
                searchWasActive=false;
            }
            applyThreadFilter();
        };
        searchBox.PreviewKeyDown+=(s,e)=>{
            if(e.Key!=System.Windows.Input.Key.Enter)return;
            e.Handled=true;
            string query=(searchBox.Text??"").Trim();
            if(String.IsNullOrWhiteSpace(query)||query==searchHint)return;
            resetSelection();
            showBroadcasts=false;
            chatsTab.Background=B("#008C80");broadcastTab.Background=B("#173B54");
            applyThreadFilter();
            var candidates=threadList.Items.Cast<MessageThread>().Where(x=>!String.IsNullOrWhiteSpace(x.Id)&&x.Id!="__BROADCAST__").ToList();
            var target=candidates.FirstOrDefault(x=>String.Equals(x.Sicil,query,StringComparison.OrdinalIgnoreCase))
                ??candidates.FirstOrDefault(x=>String.Equals(x.Name,query,StringComparison.CurrentCultureIgnoreCase))
                ??candidates.FirstOrDefault(x=>x.Sicil.StartsWith(query,StringComparison.OrdinalIgnoreCase))
                ??candidates.FirstOrDefault(x=>x.Name.IndexOf(query,StringComparison.CurrentCultureIgnoreCase)>=0);
            if(target!=null)openThreadFromSearch(target);
            else ProDialog.Show(d,"Bu isim veya sicil numarasıyla eşleşen kişi bulunamadı.");
        };
        threadList.PreviewMouseDoubleClick+=(s,e)=>{
            if(selectionMode || e.ChangedButton!=System.Windows.Input.MouseButton.Left)return;
            var dep=e.OriginalSource as DependencyObject;
            var row=ItemsControl.ContainerFromElement(threadList,dep) as ListBoxItem;
            var target = row == null ? null : row.DataContext as MessageThread;
            if(target==null||String.IsNullOrWhiteSpace(target.Id))return;
            if(target.Id!="__BROADCAST__"){
                showBroadcasts=false;
                chatsTab.Background=B("#008C80");broadcastTab.Background=B("#173B54");
            }
            openThreadFromSearch(target);
            e.Handled=true;
        };
        // Tek tıklama her zaman seçilen kişiyi açar. Filtreleme sonrası aynı öğe
        // tekrar seçilse bile SelectionChanged olayının atlanmasına izin verme.
        threadList.PreviewMouseLeftButtonUp+=(s,e)=>{
            // Toplu seçim modu yalnızca sağ tık > Seç ile açılır.
            // Bu modda satıra/checkbox'a tıklamak sohbeti açmaz.
            if(selectionMode)return;
            var dep=e.OriginalSource as DependencyObject;
            var row=ItemsControl.ContainerFromElement(threadList,dep) as ListBoxItem;
            var target=row==null?null:row.DataContext as MessageThread;
            if(target==null||String.IsNullOrWhiteSpace(target.Id))return;
            if(threadList.SelectedItem==target){
                threadList.SelectedItem=null;
                threadList.SelectedItem=target;
            }else{
                threadList.SelectedItem=target;
            }
        };
        threadList.SelectionChanged+=(s,e)=>{
            if(suppressThreadSelection || selectionMode)return;
            var item=threadList.SelectedItem as MessageThread;if(item==null||String.IsNullOrEmpty(item.Id))return;
            selectedPeer=item.Id=="__BROADCAST__"?null:item.Id;
            deleteChatMenu.IsEnabled=!String.IsNullOrWhiteSpace(selectedPeer);
            composer.Visibility=selectedPeer==null?Visibility.Collapsed:Visibility.Visible;
            newMessage.Visibility=Visibility.Visible;
            messagesPanel.Children.Clear();searchableMessages.Clear();chatSearch.Clear();chatIdentity.Children.Clear();
            string peerTitle=item.Id=="__BROADCAST__"?"Duyurular":MemberDisplayName(item.Sicil);
            ((TextBlock)chatAvatar.Child).Text=item.Id=="__BROADCAST__"?"📣":Initials(peerTitle);
            chatAvatar.Background=B(item.Id=="__BROADCAST__"?"#126A83":"#69458D");
            chatIdentity.Children.Add(Label(peerTitle,gold,15));
            chatIdentity.Children.Add(Label(item.Id=="__BROADCAST__"?"Yönetici tarafından gönderilen duyurular":"Sicil: "+item.Sicil+"  •  Özel sohbet",B("#A9C0D0"),11));
            if(item.Id=="__BROADCAST__")chatIdentity.Children.Add(Label("Bilgi: Duyurular yayın tarihinden itibaren 7 gün saklanır ve süresi dolunca otomatik silinir.",B("#D8B75A"),10));
            if(item.Id=="__BROADCAST__"){
                var rows=SetupDB.Q("SELECT MIN(id) AS id,sender_sicil,subject,body,created_at,COUNT(*) AS recipient_count FROM messages WHERE is_broadcast=1 AND (sender_sicil=? OR recipient_sicil=?) GROUP BY sender_sicil,subject,body,created_at ORDER BY MIN(id)",sessionName,sessionName);
                if(rows.Rows.Count==0)messagesPanel.Children.Add(Label("Henüz duyuru bulunmuyor.",B("#A9C0D0"),13));
                foreach(DataRow r in rows.Rows){
                    string broadcastSender=Convert.ToString(r["sender_sicil"]);
                    string broadcastSenderName=MemberDisplayName(broadcastSender);
                    bool broadcastMine=broadcastSender==sessionName;
                    var bubble=new Border{Background=B(broadcastMine?"#075E54":"#173B54"),BorderBrush=B("#294A62"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(12),Padding=new Thickness(12),Margin=new Thickness(7,7,7,7),HorizontalAlignment=broadcastMine?HorizontalAlignment.Right:HorizontalAlignment.Left,MaxWidth=520};
                    var st=new StackPanel();bubble.Child=st;st.Children.Add(Label(broadcastSenderName+" · "+broadcastSender,gold,11));st.Children.Add(Label(Convert.ToString(r["subject"]),white,15));
                    var bodyText=BuildChatBody(Convert.ToString(r["body"]),white,13);bodyText.Margin=new Thickness(0,6,0,6);st.Children.Add(bodyText);
                    st.Children.Add(Label(Convert.ToString(r["created_at"]),B("#B9D0DE"),10));
                    string broadcastSubject=Convert.ToString(r["subject"]);
                    string broadcastBody=Convert.ToString(r["body"]);
                    string broadcastCreated=Convert.ToString(r["created_at"]);
                    var deleteBroadcast=new MenuItem{Header="Duyuruyu Sil"};
                    deleteBroadcast.IsEnabled=broadcastMine||pro;
                    deleteBroadcast.Click+=(ss,ee)=>{
                        if(!broadcastMine&&!pro)return;
                        try{
                            SetupDB.Q("DELETE FROM messages WHERE sender_sicil=? AND is_broadcast=1 AND subject=? AND body=? AND created_at=?",
                                broadcastSender,broadcastSubject,broadcastBody,broadcastCreated);
                            var current=threadList.SelectedItem;threadList.SelectedItem=null;threadList.SelectedItem=current;UpdateBell();
                        }catch(Exception ex){ProDialog.Show(w,"Mesaj silinemedi: "+ex.Message);}
                    };
                    bubble.ContextMenu=BuildMessagingMenu(bubble,true,deleteBroadcast);
                    searchableMessages.Add(Tuple.Create(broadcastSenderName+" "+broadcastSender+" "+broadcastSubject+" "+broadcastBody,bubble));
                    messagesPanel.Children.Add(bubble);
                }
            }else{
                var rows=SetupDB.Q("SELECT id,sender_sicil,recipient_sicil,subject,body,created_at,read_at FROM messages WHERE is_broadcast=0 AND ((sender_sicil=? AND recipient_sicil=?) OR (sender_sicil=? AND recipient_sicil=?)) ORDER BY id",sessionName,item.Id,item.Id,sessionName);
                foreach(DataRow r in rows.Rows){
                    bool mine=Convert.ToString(r["sender_sicil"])==sessionName;
                    var bubble=new Border{Background=B(mine?"#075E54":"#1B4057"),BorderBrush=B(mine?"#087D70":"#294F66"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(11),Padding=new Thickness(12,9,12,8),Margin=new Thickness(mine?18:5,4,mine?5:18,4),HorizontalAlignment=mine?HorizontalAlignment.Right:HorizontalAlignment.Left,MinWidth=150,MaxWidth=420};
                    var st=new StackPanel();bubble.Child=st;
                    string senderSicil=Convert.ToString(r["sender_sicil"]);
                    string senderName=MemberDisplayName(senderSicil);
                    string sender=mine?"Siz":senderName;
                    var messageHead=new DockPanel{LastChildFill=true,Margin=new Thickness(0,0,0,3)};
                    messageHead.Children.Add(Label(sender,gold,11));st.Children.Add(messageHead);
                    if(!String.Equals(Convert.ToString(r["subject"]),"Mesaj",StringComparison.OrdinalIgnoreCase))
                        st.Children.Add(Label(Convert.ToString(r["subject"]),white,14));
                    st.Children.Add(BuildChatBody(Convert.ToString(r["body"]),white,13));
                    DateTime messageDate;string messageTime=DateTime.TryParse(Convert.ToString(r["created_at"]),out messageDate)?messageDate.ToString("HH:mm"):Convert.ToString(r["created_at"]);
                    st.Children.Add(Label(messageTime+(mine?"  •  "+(String.IsNullOrEmpty(Convert.ToString(r["read_at"]))?"✓":"✓✓ Okundu"):""),B("#C3D6E1"),10));
                    var copyMessage=new MenuItem{Header="Mesajı Kopyala"};
                    string copyBody=Convert.ToString(r["body"]);
                    copyMessage.Click+=(ss,ee)=>{try{Clipboard.SetText(copyBody);}catch(Exception ex){ProDialog.Show(w,"Mesaj kopyalanamadı: "+ex.Message);}};
                    // Mesaj balonuna sağ tıklandığında yalnızca kopyalama seçeneği açılır.
                    bubble.ContextMenu=BuildMessagingMenu(bubble,true,copyMessage);
                    bubble.ToolTip="Sağ tık: Mesajı Kopyala";
                    searchableMessages.Add(Tuple.Create(senderName+" "+senderSicil+" "+Convert.ToString(r["subject"])+" "+Convert.ToString(r["body"]),bubble));
                    messagesPanel.Children.Add(bubble);
                    if(!mine&&String.IsNullOrEmpty(Convert.ToString(r["read_at"])))SetupDB.Q("UPDATE messages SET read_at=? WHERE id=? AND recipient_sicil=? AND is_broadcast=0",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),Convert.ToString(r["id"]),sessionName);
                }
                UpdateBell();
            }
            // ScrollToEnd must run after measure/arrange; calling it immediately can leave the newest bubble under the composer.
            messagesScroll.Dispatcher.BeginInvoke(new Action(()=>{
                messagesScroll.UpdateLayout();
                messagesScroll.ScrollToEnd();
                messagesScroll.Dispatcher.BeginInvoke(new Action(()=>messagesScroll.ScrollToEnd()),System.Windows.Threading.DispatcherPriority.ContextIdle);
            }),System.Windows.Threading.DispatcherPriority.Loaded);
        };
        try{PurgeExpiredBroadcasts();updateBroadcastBadge();}catch(Exception ex){ProDialog.Show(w,"Duyuru süre kontrolü yapılamadı: "+ex.Message);}
        // Sohbet kartına sağ tık: seçim modu açık değilken yalnızca "Seç" seçeneği sunulur.
        // Normal sol tıklama her zaman sohbeti açar; sağ tık kendi kendine seçim yapmaz.
        Action deleteMarkedChats=()=>{
            var peers=markedPeers();
            if(peers.Count==0)return;
            try{
                foreach(string peer in peers)
                    SetupDB.Q("DELETE FROM messages WHERE is_broadcast=0 AND ((sender_sicil=? AND recipient_sicil=?) OR (sender_sicil=? AND recipient_sicil=?))",sessionName,peer,peer,sessionName);
                if(!String.IsNullOrWhiteSpace(selectedPeer)&&peers.Contains(selectedPeer)){
                    selectedPeer=null;messagesPanel.Children.Clear();searchableMessages.Clear();
                    chatIdentity.Children.Clear();chatIdentity.Children.Add(Label("Bir kişi veya duyuru seçin",gold,16));
                    chatIdentity.Children.Add(Label("Sohbet geçmişi silindi.",B("#A9C0D0"),11));
                    ((TextBlock)chatAvatar.Child).Text="?";
                    chatAvatar.Background=B("#24536C");
                    composer.Visibility=Visibility.Collapsed;
                }
                resetSelection();
                loadThreads();UpdateBell();refreshBulkDeleteButton();
            }catch(Exception ex){ProDialog.Show(w,"Seçilen sohbetler silinemedi: "+ex.Message);}
        };
        threadList.PreviewMouseRightButtonDown+=(s,e)=>{
            var dep=e.OriginalSource as DependencyObject;
            var row=ItemsControl.ContainerFromElement(threadList,dep) as ListBoxItem;
            if(row==null)return;
            var thread=row.DataContext as MessageThread;
            row.ContextMenu=null;
            e.Handled=true;
            if(showBroadcasts || searching() || !privateConversation(thread))return;

            var enterSelection=new MenuItem{Header="☑  Seç"};
            enterSelection.Click+=(ss,ee)=>{
                if(showBroadcasts || searching() || !privateConversation(thread))return;
                selectionMode=true;
                threadList.UnselectAll();
                threadList.SelectionMode=SelectionMode.Multiple;
                applyThreadFilter();
                threadList.SelectedItems.Add(thread);
                refreshBulkDeleteButton();
            };

            var exitSelection=new MenuItem{Header="Seçim Modunu Kapat"};
            exitSelection.Click+=(ss,ee)=>{
                resetSelection();
                applyThreadFilter();
                refreshBulkDeleteButton();
            };

            var deleteOne=new MenuItem{Header="Sohbeti Sil"};
            deleteOne.Click+=(ss,ee)=>{
                try{
                    string peer=thread.Id;
                    SetupDB.Q("DELETE FROM messages WHERE is_broadcast=0 AND ((sender_sicil=? AND recipient_sicil=?) OR (sender_sicil=? AND recipient_sicil=?))",sessionName,peer,peer,sessionName);
                    if(selectedPeer==peer){
                        selectedPeer=null;messagesPanel.Children.Clear();searchableMessages.Clear();chatIdentity.Children.Clear();
                        chatIdentity.Children.Add(Label("Bir kişi veya duyuru seçin",gold,16));
                        chatIdentity.Children.Add(Label("Sohbet geçmişi silindi.",B("#A9C0D0"),11));
                        ((TextBlock)chatAvatar.Child).Text="?";
                        chatAvatar.Background=B("#24536C");
                        composer.Visibility=Visibility.Collapsed;
                    }
                    loadThreads();UpdateBell();
                }catch(Exception ex){ProDialog.Show(w,"Sohbet geçmişi silinemedi: "+ex.Message);}
            };

            var menuItems=new List<MenuItem>();
            if(selectionMode){
                menuItems.Add(exitSelection);
                var selectedThreads=markedPeers();
                var deleteSelected=new MenuItem{Header="Seçilen "+selectedThreads.Count+" Sohbeti Sil",IsEnabled=selectedThreads.Count>0};
                deleteSelected.Click+=(ss,ee)=>deleteMarkedChats();
                menuItems.Add(deleteSelected);
            }else{
                menuItems.Add(enterSelection);
                menuItems.Add(deleteOne);
            }
            row.ContextMenu=BuildMessagingMenu(row,false,menuItems.ToArray());
        };
        deleteSelectedButton.Click+=(s,e)=>deleteMarkedChats();
        loadThreads();ProChrome.Show(d);
    }
    string Initials(string name){if(String.IsNullOrWhiteSpace(name))return "?";var parts=name.Trim().Split(new[]{' '},StringSplitOptions.RemoveEmptyEntries);return parts.Length>1?(parts[0].Substring(0,1)+parts[1].Substring(0,1)).ToUpperInvariant():parts[0].Substring(0,Math.Min(2,parts[0].Length)).ToUpperInvariant();}
    sealed class MessageRecipient { public string Sicil{get;set;} public string Display{get;set;} public override string ToString(){return Display??Sicil??String.Empty;} }
    sealed class MessageThread {
        public string Id{get;set;} public string Display{get;set;}
        public string Name{get;set;} public string Sicil{get;set;} public string Preview{get;set;}
        public string LastDate{get;set;} public string Avatar{get;set;} public int UnreadCount{get;set;}
        Visibility _selectionBoxVisibility=Visibility.Collapsed;
        public Visibility SelectionBoxVisibility{get{return _selectionBoxVisibility;}set{_selectionBoxVisibility=value;}}
    }
    sealed class IntToVisibilityConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value,Type targetType,object parameter,System.Globalization.CultureInfo culture)
        { int n=0;try{n=System.Convert.ToInt32(value);}catch{} return n>0?Visibility.Visible:Visibility.Collapsed; }
        public object ConvertBack(object value,Type targetType,object parameter,System.Globalization.CultureInfo culture)
        { return System.Windows.Data.Binding.DoNothing; }
    }
    sealed class MessageItem
    {
        public string Id {get;set;}
        public string Display {get;set;}
    }
    void MessagesSendWindow()
    {
        if(!authenticated)return;
        // Reuse the existing centered send form for non-Pro-Admin users.
        var d = new Window { Owner = w, Title = "BİLİRKİŞİ PRO — Mesaj Gönder", Width = 620, Height = 560,
            MinWidth = 520, MinHeight = 430, MaxWidth = SystemParameters.WorkArea.Width*.92, MaxHeight = SystemParameters.WorkArea.Height*.90, ResizeMode = ResizeMode.CanResize,
            WindowStartupLocation = WindowStartupLocation.CenterOwner, Background = B("#081C2D"), Foreground = white,
            ShowInTaskbar = false };
        d.Resources.MergedDictionaries.Add(w.Resources);
        var root = new Grid { Margin = new Thickness(24,20,24,20) };
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
        root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        d.Content = root;
        var title = Label("SİCİLE MESAJ GÖNDER", gold, 25); title.FontWeight = FontWeights.Bold; root.Children.Add(title);
        var recipientPanel = new StackPanel { Margin = new Thickness(0, 16, 0, 12) }; Grid.SetRow(recipientPanel, 1); root.Children.Add(recipientPanel);
        recipientPanel.Children.Add(Label("Gönderilecek sicil", white, 13));
        var recipients = new ComboBox { Height = 48, FontSize = 16, Margin = new Thickness(0, 7, 0, 0), IsEditable = false,
            Background = B("#102B40"), Foreground = white, BorderBrush = B("#41637A"), Padding = new Thickness(10,5,10,5),
            HorizontalContentAlignment = HorizontalAlignment.Left, VerticalContentAlignment = VerticalAlignment.Center,
            MaxDropDownHeight = 280, IsTextSearchEnabled = true };
        recipients.IsTextSearchEnabled=true;
        foreach (DataRow r in SetupDB.Q("SELECT name FROM users WHERE name<>? ORDER BY CAST(name AS INTEGER), name", sessionName).Rows){
            string sicil=Convert.ToString(r[0]);recipients.Items.Add(sicil+" — "+MemberDisplayName(sicil));
        }
        if (recipients.Items.Count > 0) recipients.SelectedIndex = 0;
        recipientPanel.Children.Add(recipients);
        var messagePanel = new DockPanel { Margin = new Thickness(0, 0, 0, 14), LastChildFill = true }; Grid.SetRow(messagePanel, 2); root.Children.Add(messagePanel);
        var messageLabel = Label("Mesajınız", white, 14); messageLabel.Margin = new Thickness(0,0,0,7); DockPanel.SetDock(messageLabel, Dock.Top); messagePanel.Children.Add(messageLabel);
        var message = new TextBox { AcceptsReturn = true, TextWrapping = TextWrapping.Wrap, FontSize = 14,
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            Padding = new Thickness(14), Margin = new Thickness(0), MinHeight = 180, Background = B("#102B40"),
            Foreground = white, BorderBrush = B("#41637A"), VerticalContentAlignment = VerticalAlignment.Top,
            HorizontalContentAlignment = HorizontalAlignment.Left, AcceptsTab = false };
        messagePanel.Children.Add(message);
        var footer = new DockPanel { LastChildFill = false }; Grid.SetRow(footer, 3); root.Children.Add(footer);
        var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right };
        DockPanel.SetDock(buttons, Dock.Bottom); footer.Children.Add(buttons);
        var cancel = Button("Vazgeç"); cancel.Height = 46; cancel.Width = 120; cancel.Margin = new Thickness(0, 0, 8, 0); cancel.Click += (s,e) => d.Close(); buttons.Children.Add(cancel);
        var send = Button("Gönder"); send.Height = 46; send.Width = 140; send.Background = B("#008C80"); buttons.Children.Add(send);
        send.Click += (s,e) => {
            try { string selectedRecipient=Convert.ToString(recipients.SelectedItem);string to=selectedRecipient.Split(new[]{" — "},StringSplitOptions.None)[0].Trim();string body=message.Text.Trim();
                if(String.IsNullOrWhiteSpace(selectedRecipient)||String.IsNullOrWhiteSpace(to)||body.Length==0)throw new Exception("Alıcı ve mesaj zorunludur.");
                SetupDB.Q("INSERT INTO messages(sender_sicil,recipient_sicil,subject,body,created_at,is_broadcast) VALUES(?,?,?,?,?,0)",sessionName,to,"Mesaj",body,DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                ProDialog.Show(d,"Mesaj "+to+" siciline gönderildi.");d.Close();
            } catch(Exception ex){ProDialog.Show(d,ex.Message);}
        };
        ProChrome.Show(d);
    }

    DataGrid MakeMessageGrid()
    {
        var grid = new DataGrid { AutoGenerateColumns = false, IsReadOnly = true, CanUserAddRows = false,
            SelectionMode = DataGridSelectionMode.Single, HeadersVisibility = DataGridHeadersVisibility.Column,
            Background = B("#0C2236"), Foreground = white, RowBackground = B("#102B40"),
            AlternatingRowBackground = B("#15364D"), GridLinesVisibility = DataGridGridLinesVisibility.Horizontal,
            Margin = new Thickness(10), MinHeight = 230 };
        foreach (string name in new[] { "Tarih", "Kimden", "Kime", "Konu", "Durum" })
            grid.Columns.Add(new DataGridTextColumn { Header = name, Binding = new System.Windows.Data.Binding("[" + name + "]"),
                Width = new DataGridLength(name == "Konu" ? 2 : 1, DataGridLengthUnitType.Star) });
        return grid;
    }

    UIElement BuildMessageList(DataGrid grid, bool received)
    {
        var panel = new DockPanel();
        var hint = Label(received ? "Size gönderilen özel mesajlar" : "Gönderdiğiniz özel mesajlar", B("#A9C0D0"), 12);
        DockPanel.SetDock(hint, Dock.Top); panel.Children.Add(hint); panel.Children.Add(grid); return panel;
    }

    void LoadMessageGrid(DataGrid grid, bool received)
    {
        string sql = received
            ? "SELECT id,created_at AS Tarih,sender_sicil AS Kimden,recipient_sicil AS Kime,subject AS Konu,CASE WHEN read_at IS NULL THEN 'Okunmadı' ELSE 'Okundu' END AS Durum FROM messages WHERE recipient_sicil=? ORDER BY id DESC"
            : "SELECT id,created_at AS Tarih,sender_sicil AS Kimden,recipient_sicil AS Kime,subject AS Konu,'Gönderildi' AS Durum FROM messages WHERE sender_sicil=? ORDER BY id DESC";
        grid.ItemsSource = SetupDB.Q(sql, sessionName).DefaultView;
    }

    void ShowMessageDetail(DataGrid grid, bool received, Window owner)
    {
        var row = grid.SelectedItem as DataRowView; if (row == null) return;
        string id = Convert.ToString(row["id"]);
        var msg = SetupDB.Q("SELECT sender_sicil,recipient_sicil,subject,body,created_at,read_at FROM messages WHERE id=? AND " +
            (received ? "recipient_sicil=?" : "sender_sicil=?"), id, sessionName);
        if (msg.Rows.Count != 1) return;
        DataRow r = msg.Rows[0];
        if (received && String.IsNullOrEmpty(Convert.ToString(r["read_at"])))
            SetupDB.Q("UPDATE messages SET read_at=? WHERE id=? AND recipient_sicil=?", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"), id, sessionName);
        var d = new Window { Owner = owner, Title = Convert.ToString(r["subject"]), Width = 580, Height = 440,
            Background = B("#081C2D"), Foreground = white, WindowStartupLocation = WindowStartupLocation.CenterOwner };
        var p = new StackPanel { Margin = new Thickness(20) }; d.Content = p;
        p.Children.Add(Label(Convert.ToString(r["subject"]), gold, 21));
        p.Children.Add(Label("Kimden: " + r["sender_sicil"] + "   •   Kime: " + r["recipient_sicil"], B("#A9C0D0"), 12));
        p.Children.Add(Label(Convert.ToString(r["created_at"]), B("#A9C0D0"), 11));
        var body = new TextBox { Text = Convert.ToString(r["body"]), IsReadOnly = true, AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Background = B("#102B40"), Foreground = white, BorderBrush = B("#294A62"), Padding = new Thickness(12),
            Margin = new Thickness(0,14,0,0) }; p.Children.Add(body);
        ProChrome.Show(d);
        if (received) LoadMessageGrid(grid, true);
    }

    void RenderBroadcast(Panel body)
    {
        if (!authenticated || !IsProAdmin()) return;
        body.Children.Add(InfoCard("GÜNCELLEME DUYURULARI VE TOPLU BİLDİRİM", "Buradan sürüm yeniliklerini ve önemli bilgilendirmeleri yayınlayabilirsiniz. Kullanıcılar başarılı girişten sonra yeni duyuruyu açılır pencerede görür."));
        var form = new Border { Background = B("#102B40"), BorderBrush = B("#294A62"), BorderThickness = new Thickness(1),
            CornerRadius = new CornerRadius(12), Padding = new Thickness(14,12,14,12), Margin = new Thickness(0,4,0,6) };
        var p = new StackPanel(); form.Child = p;
        p.Children.Add(Label("Duyuru başlığı", white, 13));
        var subject = new TextBox { Height = 38, FontSize = 14, Text = "Yapılan Güncellemeler", Padding = new Thickness(9,5,9,5), Margin = new Thickness(0,3,0,8) };
        p.Children.Add(subject);
        p.Children.Add(Label("Alıcı seçimi", white, 13));
        var recipient = new ComboBox { Height = 38, FontSize = 14, Margin = new Thickness(0,3,0,8) };
        recipient.Items.Add("Tüm üyelere toplu bildirim gönder");
        foreach (DataRow user in SetupDB.Q("SELECT name FROM users WHERE name<>? ORDER BY CAST(name AS INTEGER), name", sessionName).Rows)
            recipient.Items.Add(Convert.ToString(user[0]) + " siciline özel mesaj");
        recipient.SelectedIndex = 0; p.Children.Add(recipient);
        p.Children.Add(Label("Mesaj metni", white, 13));
        var message = new TextBox { Height = 145, MinHeight = 110, AcceptsReturn = true, TextWrapping = TextWrapping.Wrap,
            VerticalContentAlignment = VerticalAlignment.Top, VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            Padding = new Thickness(10), Margin = new Thickness(0,3,0,8), HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled }; p.Children.Add(message);
        var status = Label("Tüm üyeler seçilirse toplu duyuru, tek sicil seçilirse özel mesaj gönderilir.", B("#A9C0D0"), 12);
        status.TextWrapping = TextWrapping.Wrap; p.Children.Add(status);
        status.Margin = new Thickness(0,0,0,6); var send = Button("Gönder"); send.Height = 42; send.Background = B("#008C80"); p.Children.Add(send);
        send.Click += (s,e) => {
            try {
                if (!authenticated || !IsProAdmin()) throw new Exception("Bu işlem yalnızca Pro Yönetici tarafından yapılabilir.");
                string choice = Convert.ToString(recipient.SelectedItem), text = message.Text.Trim(), title = subject.Text.Trim();
                if (title.Length == 0) throw new Exception("Duyuru başlığı zorunludur.");
                if (title.Length > 160) throw new Exception("Başlık en fazla 160 karakter olabilir.");
                if (text.Length == 0) throw new Exception("Duyuru metni zorunludur.");
                if (text.Length > 10000) throw new Exception("Duyuru en fazla 10000 karakter olabilir.");
                string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
                if (recipient.SelectedIndex == 0) {
                    var users = SetupDB.Q("SELECT name FROM users WHERE name<>? ORDER BY CAST(name AS INTEGER), name", sessionName);
                    if (users.Rows.Count == 0) throw new Exception("Bildirim gönderilecek başka üye bulunamadı.");
                    foreach (DataRow user in users.Rows)
                        SetupDB.Q("INSERT INTO messages(sender_sicil,recipient_sicil,subject,body,created_at,is_broadcast) VALUES(?,?,?,?,?,1)",
                            sessionName, Convert.ToString(user[0]), title, text, now);
                    ProDialog.Show(w, "'" + title + "' başlıklı duyuru " + users.Rows.Count + " üyeye yayınlandı.");
                } else {
                    string to = choice.Split(' ')[0];
                    if (SetupDB.Q("SELECT name FROM users WHERE name=?", to).Rows.Count != 1) throw new Exception("Seçilen sicil bulunamadı.");
                    SetupDB.Q("INSERT INTO messages(sender_sicil,recipient_sicil,subject,body,created_at,is_broadcast) VALUES(?,?,?,?,?,0)",
                        sessionName, to, title, text, now);
                    ProDialog.Show(w, "'" + title + "' başlıklı mesaj " + to + " siciline gönderildi.");
                }
                message.Clear(); subject.Text = "Yapılan Güncellemeler"; recipient.SelectedIndex = 0;
            } catch (Exception ex) { ProDialog.Show(w, ex.Message); }
        };
        body.Children.Add(form);
    }
    // Girişten sonra okunmamış yönetici duyurusunu bir kez açar.
    void ShowPendingAdminAnnouncement()
    {
        if (!authenticated) return;
        try
        {
            PurgeExpiredBroadcasts();
            var rows = SetupDB.Q("SELECT id,subject,body,created_at FROM messages WHERE recipient_sicil=? AND is_broadcast=1 AND (read_at IS NULL OR read_at='') ORDER BY id DESC LIMIT 1", sessionName);
            if (rows.Rows.Count == 0) return;
            var row = rows.Rows[0];
            string id = Convert.ToString(row["id"]);
            var d = new Window { Owner=w, Title="Bilirkişi PRO • Duyuru", Width=610, Height=500, MinWidth=520, MinHeight=390,
                Background=B("#081C2D"), Foreground=white, WindowStartupLocation=WindowStartupLocation.CenterOwner,
                ResizeMode=ResizeMode.CanResize, ShowInTaskbar=false };
            d.Resources.MergedDictionaries.Add(w.Resources);
            var root = new DockPanel { Margin=new Thickness(20) }; d.Content=root;
            var footer = new StackPanel { Orientation=Orientation.Horizontal, HorizontalAlignment=HorizontalAlignment.Right, Margin=new Thickness(0,14,0,0) };
            DockPanel.SetDock(footer,Dock.Bottom); root.Children.Add(footer);
            var read = Button("Okudum, Kapat"); read.Width=150; read.Height=40; read.Background=B("#008C80");
            read.Click+=(a,b)=>{ SetupDB.Q("UPDATE messages SET read_at=? WHERE id=? AND recipient_sicil=?",DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff"),id,sessionName); UpdateBell(); d.DialogResult=true; };
            footer.Children.Add(read);
            var content = new StackPanel(); root.Children.Add(content);
            content.Children.Add(Label("BİLİRKİŞİ PRO  /  YÖNETİCİ DUYURUSU",gold,11));
            var title=Label(Convert.ToString(row["subject"]),white,25); title.FontWeight=FontWeights.Bold; title.Margin=new Thickness(0,8,0,4); content.Children.Add(title);
            content.Children.Add(Label(Convert.ToString(row["created_at"]),B("#A9C0D0"),11));
            content.Children.Add(new Border{Height=2,Background=B("#B58B36"),Margin=new Thickness(0,14,0,14)});
            var text=new TextBox{Text=Convert.ToString(row["body"]),IsReadOnly=true,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,
                VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Background=B("#102B40"),Foreground=white,BorderBrush=B("#294A62"),
                Padding=new Thickness(14),FontSize=14,MinHeight=220}; content.Children.Add(text);
            ProChrome.Show(d);
        }
        catch (Exception ex) { try { File.AppendAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"Bilirki PRO","Duyuru.log"),DateTime.Now+" | "+ex+Environment.NewLine); } catch {} }
    }

}
