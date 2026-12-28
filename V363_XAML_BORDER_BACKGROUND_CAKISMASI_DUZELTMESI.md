# Bilirkişi Pro v363 — Açılış XAML hatası düzeltmesi

## Kök neden
`App/Main.xaml` içindeki `MessagesUnreadBadge` Border öğesinde `Background="#D9233F"` niteliği ile ayrıca `<Border.Background>` gradient property elementi birlikte tanımlanmıştı. WPF aynı Background özelliğinin iki kez atanmasını reddettiği için uygulama `XamlParseException` ile açılmıyordu.

## Düzeltme
- Çakışan düz `Background` niteliği kaldırıldı.
- Kırmızı gradient arka plan ve gölge efekti korundu.
- Mesaj sayacı, görünürlük ve mesaj okuma davranışları değiştirilmedi.

## Kontroller
- Tüm App XAML dosyaları XML olarak parse edildi.
- XAML ağacında attribute + property-element aynı özellik çakışması tarandı; sonuç temiz.
- Windows WPF gerçek derlemesi bu ortamda çalıştırılamadı; kullanıcı bilgisayarında DERLE.bat ile doğrulanmalı.
