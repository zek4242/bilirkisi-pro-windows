from pathlib import Path
p=Path('/mnt/data/bpro_work/App/Messaging.cs')
s=p.read_text(encoding='utf-8-sig')
# Header grid and functional search box
old='''        var chatHeader=new Grid{Margin=new Thickness(5,1,5,9),MinHeight=54};
        chatHeader.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        chatHeader.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        var chatIdentity=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        chatIdentity.Children.Add(Label("Bir kişi veya toplu bildirim seçin",gold,16));
        chatIdentity.Children.Add(Label("Mesajlarınız uçtan uca düzenli bir geçmişte görüntülenir",B("#A9C0D0"),11));
        chatHeader.Children.Add(chatIdentity);
        var chatActions=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
        foreach(string actionLabel in new[]{"⌕","⋮"}){var actionButton=Button(actionLabel);actionButton.Width=34;actionButton.Height=34;actionButton.Margin=new Thickness(3,0,3,0);actionButton.Background=B("#173B54");actionButton.ToolTip=actionLabel=="⌕"?"Sohbet araçları":"Diğer işlemler";chatActions.Children.Add(actionButton);}
        Grid.SetColumn(chatActions,1);chatHeader.Children.Add(chatActions);
'''
new='''        var chatHeader=new Grid{Margin=new Thickness(5,1,5,9),MinHeight=54};
        chatHeader.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        chatHeader.RowDefinitions.Add(new RowDefinition{Height=GridLength.Auto});
        chatHeader.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
        chatHeader.ColumnDefinitions.Add(new ColumnDefinition{Width=GridLength.Auto});
        var chatIdentity=new StackPanel{VerticalAlignment=VerticalAlignment.Center};
        chatIdentity.Children.Add(Label("Bir kişi veya duyuru seçin",gold,16));
        chatIdentity.Children.Add(Label("Mesajlarınız gönderen bilgileriyle görüntülenir",B("#A9C0D0"),11));
        chatHeader.Children.Add(chatIdentity);
        var chatActions=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};
        var searchActionButton=Button("⌕");searchActionButton.Width=36;searchActionButton.Height=36;searchActionButton.Margin=new Thickness(3,0,3,0);searchActionButton.Background=B("#173B54");searchActionButton.ToolTip="Bu sohbette mesaj ara";chatActions.Children.Add(searchActionButton);
        var optionsActionButton=Button("⋮");optionsActionButton.Width=36;optionsActionButton.Height=36;optionsActionButton.Margin=new Thickness(3,0,3,0);optionsActionButton.Background=B("#173B54");optionsActionButton.ToolTip="Diğer işlemler";chatActions.Children.Add(optionsActionButton);
        Grid.SetColumn(chatActions,1);chatHeader.Children.Add(chatActions);
        var chatSearch=new TextBox{Height=32,FontSize=12,Padding=new Thickness(9,4,9,4),Margin=new Thickness(0,7,0,0),Visibility=Visibility.Collapsed,
            Background=B("#07192C"),Foreground=white,BorderBrush=B("#41637A"),VerticalContentAlignment=VerticalAlignment.Center,ToolTip="Bu konuşmadaki mesajlarda ara"};
        Grid.SetRow(chatSearch,1);Grid.SetColumnSpan(chatSearch,2);chatHeader.Children.Add(chatSearch);
        searchActionButton.Click+=(s,e)=>{chatSearch.Visibility=chatSearch.Visibility==Visibility.Visible?Visibility.Collapsed:Visibility.Visible;if(chatSearch.Visibility==Visibility.Visible){chatSearch.Focus();chatSearch.SelectAll();}else chatSearch.Clear();};
'''
assert old in s
s=s.replace(old,new)
# Searchable messages collection near selectedPeer
s=s.replace('''        string selectedPeer=null;
        var bottom=new StackPanel''','''        string selectedPeer=null;
        var searchableMessages=new List<Tuple<string,Border>>();
        chatSearch.TextChanged+=(s,e)=>{
            string term=(chatSearch.Text??"").Trim();
            foreach(var match in searchableMessages){match.Item2.BorderBrush=B("#294A62");match.Item2.BorderThickness=new Thickness(1);}
            if(term.Length==0)return;
            var found=searchableMessages.FirstOrDefault(x=>x.Item1.IndexOf(term,StringComparison.CurrentCultureIgnoreCase)>=0);
            if(found!=null){found.Item2.BorderBrush=gold;found.Item2.BorderThickness=new Thickness(2);found.Item2.BringIntoView();}
        };
        var bottom=new StackPanel''')
# Tabs filtering state and apply filter
old='''        var threadCache=new List<MessageThread>();
        Action applyThreadFilter=()=>{
            threadList.Items.Clear();
            string filter=(searchBox.Text??"").Trim();
            if(filter==searchHint)filter="";
            foreach(var t in threadCache){
                string hay=(t.Name+" "+t.Sicil+" "+t.Preview).ToLowerInvariant();
                if(filter.Length==0||hay.Contains(filter.ToLowerInvariant()))threadList.Items.Add(t);
            }
        };
'''
new='''        var threadCache=new List<MessageThread>();
        bool showBroadcasts=false;
        Action applyThreadFilter=()=>{
            threadList.Items.Clear();
            string filter=(searchBox.Text??"").Trim();
            if(filter==searchHint)filter="";
            foreach(var t in threadCache){
                if((t.Id=="__BROADCAST__")!=showBroadcasts)continue;
                string hay=(t.Name+" "+t.Sicil+" "+t.Preview).ToLowerInvariant();
                if(filter.Length==0||hay.Contains(filter.ToLowerInvariant()))threadList.Items.Add(t);
            }
        };
        chatsTab.Click+=(s,e)=>{showBroadcasts=false;chatsTab.Background=B("#008C80");broadcastTab.Background=B("#173B54");applyThreadFilter();if(threadList.Items.Count>0)threadList.SelectedIndex=0;};
        broadcastTab.Click+=(s,e)=>{showBroadcasts=true;broadcastTab.Background=B("#008C80");chatsTab.Background=B("#173B54");applyThreadFilter();if(threadList.Items.Count>0)threadList.SelectedIndex=0;};
'''
assert old in s
s=s.replace(old,new)
# SQL query for thread grouping, classify all broadcasts into broadcast thread for all users
old='''            string sql=@"SELECT thread_key,MAX(peer_label) AS peer_label,MAX(created_at) AS last_date
                FROM (
                  SELECT CASE WHEN ?='1' AND sender_sicil=? AND is_broadcast=1 THEN '__BROADCAST__'
                              WHEN sender_sicil=? THEN recipient_sicil ELSE sender_sicil END AS thread_key,
                         CASE WHEN ?='1' AND sender_sicil=? AND is_broadcast=1 THEN 'TOPLU BİLDİRİMLER'
                              WHEN sender_sicil=? THEN recipient_sicil ELSE sender_sicil END AS peer_label,
                         created_at
                  FROM messages WHERE sender_sicil=? OR recipient_sicil=?
                ) GROUP BY thread_key ORDER BY last_date DESC";
            var rows=SetupDB.Q(sql,pro?"1":"0",sessionName,sessionName,pro?"1":"0",sessionName,sessionName,sessionName,sessionName);
'''
new='''            string sql=@"SELECT thread_key,MAX(peer_label) AS peer_label,MAX(created_at) AS last_date
                FROM (
                  SELECT CASE WHEN is_broadcast=1 THEN '__BROADCAST__'
                              WHEN sender_sicil=? THEN recipient_sicil ELSE sender_sicil END AS thread_key,
                         CASE WHEN is_broadcast=1 THEN 'DUYURULAR'
                              WHEN sender_sicil=? THEN recipient_sicil ELSE sender_sicil END AS peer_label,
                         created_at
                  FROM messages WHERE sender_sicil=? OR recipient_sicil=?
                ) GROUP BY thread_key ORDER BY last_date DESC";
            var rows=SetupDB.Q(sql,sessionName,sessionName,sessionName,sessionName);
'''
assert old in s
s=s.replace(old,new)
# last message query branch for broadcast
old='''                var last=SetupDB.Q(key=="__BROADCAST__"
                    ?"SELECT subject,body,created_at FROM messages WHERE sender_sicil=? AND is_broadcast=1 ORDER BY id DESC LIMIT 1"
                    :"SELECT subject,body,created_at FROM messages WHERE ((sender_sicil=? AND recipient_sicil=?) OR (sender_sicil=? AND recipient_sicil=?)) ORDER BY id DESC LIMIT 1",
                    key=="__BROADCAST__"?new[]{sessionName}:new[]{sessionName,key,key,sessionName});
'''
new='''                var last=SetupDB.Q(key=="__BROADCAST__"
                    ?"SELECT subject,body,created_at FROM messages WHERE is_broadcast=1 AND (sender_sicil=? OR recipient_sicil=?) ORDER BY id DESC LIMIT 1"
                    :"SELECT subject,body,created_at FROM messages WHERE is_broadcast=0 AND ((sender_sicil=? AND recipient_sicil=?) OR (sender_sicil=? AND recipient_sicil=?)) ORDER BY id DESC LIMIT 1",
                    key=="__BROADCAST__"?new[]{sessionName,sessionName}:new[]{sessionName,key,key,sessionName});
'''
assert old in s
s=s.replace(old,new)
# Always create Duyurular thread, separate tab; no duplicate card because filter excludes it on chats tab
old='''            if(pro && !threadCache.Any(x=>x.Id=="__BROADCAST__"))
                threadCache.Add(new MessageThread{Id="__BROADCAST__",Name="Toplu Bildirimler",Sicil="Tüm üyelere",Preview="Gönderdiğiniz toplu duyurular",Avatar="📣"});
'''
new='''            if(!threadCache.Any(x=>x.Id=="__BROADCAST__"))
                threadCache.Add(new MessageThread{Id="__BROADCAST__",Name="Duyurular",Sicil="Toplu bildirimler",Preview="Henüz duyuru bulunmuyor",Avatar="📣"});
'''
assert old in s
s=s.replace(old,new)
# Selection: clear search state and broadcast query/render
s=s.replace('''            messagesPanel.Children.Clear();chatIdentity.Children.Clear();
            string peerTitle=item.Id=="__BROADCAST__"?"Toplu Bildirimler":MemberDisplayName(item.Sicil);
            chatIdentity.Children.Add(Label(peerTitle,gold,17));
            chatIdentity.Children.Add(Label(item.Id=="__BROADCAST__"?"Yönetici duyuruları ve toplu mesaj geçmişi":"Sicil: "+item.Sicil+"  •  Çevrimiçi durum bilgisi",B("#A9C0D0"),11));
            if(item.Id=="__BROADCAST__"){
                var rows=SetupDB.Q("SELECT MIN(id) AS id,subject,body,created_at,COUNT(*) AS recipient_count FROM messages WHERE sender_sicil=? AND is_broadcast=1 GROUP BY subject,body,created_at ORDER BY MIN(id)",sessionName);
                foreach(DataRow r in rows.Rows){
                    var recipients=SetupDB.Q("SELECT recipient_sicil FROM messages WHERE sender_sicil=? AND is_broadcast=1 AND subject=? AND body=? AND created_at=? ORDER BY CAST(recipient_sicil AS INTEGER)",sessionName,Convert.ToString(r["subject"]),Convert.ToString(r["body"]),Convert.ToString(r["created_at"]));
                    var names=new List<string>();foreach(DataRow rr in recipients.Rows){string sic=Convert.ToString(rr[0]);names.Add(MemberDisplayName(sic)+" ("+sic+")");}
                    var bubble=new Border{Background=B("#173B54"),CornerRadius=new CornerRadius(10),Padding=new Thickness(12),Margin=new Thickness(7,7,40,7),HorizontalAlignment=HorizontalAlignment.Left,MaxWidth=480};
                    var st=new StackPanel();bubble.Child=st;st.Children.Add(Label("SİZ  •  TOPLU BİLDİRİM",gold,11));st.Children.Add(Label(Convert.ToString(r["subject"]),white,15));
                    var bodyText=BuildChatBody(Convert.ToString(r["body"]),white,13);bodyText.Margin=new Thickness(0,6,0,6);st.Children.Add(bodyText);
                    st.Children.Add(Label("Alıcılar ("+r["recipient_count"]+"): "+String.Join(", ",names),B("#B9D0DE"),11));
                    st.Children.Add(Label(Convert.ToString(r["created_at"]),B("#A9C0D0"),10));
''','''            messagesPanel.Children.Clear();searchableMessages.Clear();chatSearch.Clear();chatIdentity.Children.Clear();
            string peerTitle=item.Id=="__BROADCAST__"?"Duyurular":MemberDisplayName(item.Sicil);
            chatIdentity.Children.Add(Label(peerTitle,gold,17));
            chatIdentity.Children.Add(Label(item.Id=="__BROADCAST__"?"Yönetici tarafından gönderilen duyurular":"Sicil: "+item.Sicil+"  •  Sohbet geçmişi",B("#A9C0D0"),11));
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
                    searchableMessages.Add(Tuple.Create(broadcastSenderName+" "+broadcastSender+" "+Convert.ToString(r["subject"])+" "+Convert.ToString(r["body"]),bubble));
''')
# Broadcast delete query currently sender session only; use group sender key and allow owner/pro admin
s=s.replace('''                    deleteBroadcast.Click+=(ss,ee)=>{
                        if(MessageBox.Show("Bu toplu bildirimin tüm alıcı kayıtları silinsin mi?","Mesajı Sil",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;
                        try{
                            SetupDB.Q("DELETE FROM messages WHERE sender_sicil=? AND is_broadcast=1 AND subject=? AND body=? AND created_at=?",
                                sessionName,broadcastSubject,broadcastBody,broadcastCreated);
''','''                    deleteBroadcast.IsEnabled=broadcastMine||pro;
                    deleteBroadcast.Click+=(ss,ee)=>{
                        if(!broadcastMine&&!pro)return;
                        if(MessageBox.Show("Bu duyurunun ilgili kayıtları silinsin mi?","Mesajı Sil",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;
                        try{
                            SetupDB.Q("DELETE FROM messages WHERE sender_sicil=? AND is_broadcast=1 AND subject=? AND body=? AND created_at=?",
                                broadcastSender,broadcastSubject,broadcastBody,broadcastCreated);
''')
# add searchable message for broadcast before adding panel
s=s.replace('''                    broadcastMenu.Items.Add(deleteBroadcast);bubble.ContextMenu=broadcastMenu;
                    messagesPanel.Children.Add(bubble);
''','''                    broadcastMenu.Items.Add(deleteBroadcast);bubble.ContextMenu=broadcastMenu;
                    searchableMessages.Add(Tuple.Create(broadcastSenderName+" "+broadcastSender+" "+broadcastSubject+" "+broadcastBody,bubble));
                    messagesPanel.Children.Add(bubble);
''')
# Normal message sender identity only, no receiver duplication
old='''                    string senderSicil=Convert.ToString(r["sender_sicil"]),recipientSicil=Convert.ToString(r["recipient_sicil"]);
                    string senderName=MemberDisplayName(senderSicil);
                    string recipientName=MemberDisplayName(recipientSicil);
                    string sender=(mine?"SİZ • ":"")+senderName+" ("+senderSicil+")";
                    string receiver=recipientName+" ("+recipientSicil+")";
'''
new='''                    string senderSicil=Convert.ToString(r["sender_sicil"]);
                    string senderName=MemberDisplayName(senderSicil);
                    string sender=senderName+" · "+senderSicil;
'''
assert old in s
s=s.replace(old,new)
s=s.replace('''                    messageHead.Children.Add(Label(sender+"  →  "+receiver,gold,11));st.Children.Add(messageHead);
''','''                    messageHead.Children.Add(Label(sender,gold,11));st.Children.Add(messageHead);
''')
# add searchable message before messagesPanel.Children.Add for regular bubble (only first exact occurrence after context menu)
s=s.replace('''                    bubble.ToolTip="İşlemler için sağ tıklayın";
                    messagesPanel.Children.Add(bubble);
''','''                    bubble.ToolTip="İşlemler için sağ tıklayın";
                    searchableMessages.Add(Tuple.Create(senderName+" "+senderSicil+" "+Convert.ToString(r["subject"])+" "+Convert.ToString(r["body"]),bubble));
                    messagesPanel.Children.Add(bubble);
''')
# Fix search list tabs for non-pro; don't hide Duyurular
s=s.replace('''        if(!pro){broadcastTab.Visibility=Visibility.Collapsed;Grid.SetColumnSpan(chatsTab,2);}
''','')
# Ensure broadcast query includes messages with sender+recipient as expected and no separate duplicate card.
p.write_text(s,encoding='utf-8-sig')
