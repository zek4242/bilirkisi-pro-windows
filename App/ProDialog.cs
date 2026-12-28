using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Markup;

static class ProDialog {
 static Brush B(string s){return (Brush)new BrushConverter().ConvertFromString(s);}
 public static MessageBoxResult Show(string message,string title){return Show(null,message,title);}
 public static MessageBoxResult Show(Window owner,string message,string title="BİLİRKİŞİ PRO",MessageBoxButton buttons=MessageBoxButton.OK,MessageBoxImage image=MessageBoxImage.None){
  bool confirm=buttons==MessageBoxButton.YesNo;
  MessageBoxResult result=confirm?MessageBoxResult.No:MessageBoxResult.OK;
  var d=new Window{Title=title,Width=420,MaxHeight=SystemParameters.WorkArea.Height,SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.NoResize,WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.CenterScreen};
  if(owner!=null && owner.IsVisible){d.Owner=owner;d.WindowStartupLocation=WindowStartupLocation.CenterOwner;}
  var frame=new Border{Background=B("#081C2D"),BorderBrush=B("#D8B75A"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(12),Padding=new Thickness(22)};d.Content=frame;
  var p=new StackPanel();frame.Child=p;
  var heading=new TextBlock{Text=title,Foreground=B("#E5C66D"),FontSize=20,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap};p.Children.Add(heading);
  p.Children.Add(new Border{Height=1,Background=B("#345266"),Margin=new Thickness(0,12,0,14)});
  var body=new TextBlock{Text=message,Foreground=B("#F0F5FA"),FontSize=15,TextWrapping=TextWrapping.Wrap};p.Children.Add(new ScrollViewer{Content=body,MaxHeight=Math.Max(60,Math.Min(320,SystemParameters.WorkArea.Height-220)),VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
  var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,22,0,0)};p.Children.Add(row);
  Style style=(Style)XamlReader.Parse("<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' TargetType='Button'><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border Background='{TemplateBinding Background}' BorderBrush='{TemplateBinding BorderBrush}' BorderThickness='1' CornerRadius='7'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border></ControlTemplate></Setter.Value></Setter><Style.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter Property='Opacity' Value='0.85'/></Trigger><Trigger Property='IsKeyboardFocused' Value='True'><Setter Property='BorderBrush' Value='#E5C66D'/></Trigger></Style.Triggers></Style>");
  Action<string,MessageBoxResult,bool> add=(label,value,primary)=>{var b=new Button{Content=label,Style=style,Width=105,Height=38,Margin=new Thickness(8,0,0,0),Foreground=Brushes.White,Background=B(primary?"#007F85":"#123650"),BorderBrush=B("#41637A"),IsDefault=confirm?!primary:true,IsCancel=confirm?!primary:true};b.Click+=(s,e)=>{result=value;d.Close();};row.Children.Add(b);};
  if(confirm){add("Evet",MessageBoxResult.Yes,true);add("Hayır",MessageBoxResult.No,false);}else add("Tamam",MessageBoxResult.OK,true);
  ProChrome.Show(d,false);return result;
 }
}
