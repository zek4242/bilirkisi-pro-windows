using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shell;
using System.Windows.Markup;
using System.Windows.Interop;
using System.Runtime.InteropServices;
using System.Windows.Shapes;
using System.Windows.Automation;

static class ProChrome {
 [StructLayout(LayoutKind.Sequential)] struct POINT { public int X,Y; }
 [StructLayout(LayoutKind.Sequential)] struct RECT { public int Left,Top,Right,Bottom; }
 [StructLayout(LayoutKind.Sequential)] struct MINMAXINFO { public POINT Reserved,MaxSize,MaxPosition,MinTrackSize,MaxTrackSize; }
 [StructLayout(LayoutKind.Sequential)] struct MONITORINFO { public int Size; public RECT Monitor,Work; public uint Flags; }
 [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr hwnd,uint flags);
 [DllImport("user32.dll",CharSet=CharSet.Auto)] static extern bool GetMonitorInfo(IntPtr monitor,ref MONITORINFO info);
 [DllImport("user32.dll")] static extern bool GetClientRect(IntPtr hwnd,out RECT rect);
 public static Size ClientSize(Window window){
  var source=PresentationSource.FromVisual(window) as HwndSource; RECT rect;
  if(source!=null && source.CompositionTarget!=null && GetClientRect(source.Handle,out rect)){
   var size=source.CompositionTarget.TransformFromDevice.Transform(new Vector(rect.Right-rect.Left,rect.Bottom-rect.Top));
   if(size.X>0 && size.Y>0)return new Size(size.X,size.Y);
  }
  return new Size(Math.Max(1,window.ActualWidth),Math.Max(1,window.ActualHeight));
 }
 public static void RespectWorkArea(Window window){
  window.SourceInitialized+=(s,e)=>{var source=PresentationSource.FromVisual(window) as HwndSource;if(source!=null)source.AddHook(WorkAreaHook);};
 }
 static IntPtr WorkAreaHook(IntPtr hwnd,int msg,IntPtr wp,IntPtr lp,ref bool handled){
  if(msg==0x0024){
   var monitor=MonitorFromWindow(hwnd,2);var info=new MONITORINFO{Size=Marshal.SizeOf(typeof(MONITORINFO))};
   if(monitor!=IntPtr.Zero && GetMonitorInfo(monitor,ref info)){
    var m=(MINMAXINFO)Marshal.PtrToStructure(lp,typeof(MINMAXINFO));
    m.MaxPosition.X=info.Work.Left-info.Monitor.Left;m.MaxPosition.Y=info.Work.Top-info.Monitor.Top;
    m.MaxSize.X=info.Work.Right-info.Work.Left;m.MaxSize.Y=info.Work.Bottom-info.Work.Top;
    m.MaxTrackSize.X=m.MaxSize.X;m.MaxTrackSize.Y=m.MaxSize.Y;
    Marshal.StructureToPtr(m,lp,false);handled=true;
   }
  }
  return IntPtr.Zero;
 }
 static Brush B(string s){return (Brush)new BrushConverter().ConvertFromString(s);}
 static Style ButtonStyle(bool close){
  string hover=close?"#C83E4D":"#31546D";
  return (Style)XamlReader.Parse("<Style xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml' TargetType='Button'><Setter Property='Template'><Setter.Value><ControlTemplate TargetType='Button'><Border x:Name='surface' Background='{TemplateBinding Background}'><ContentPresenter HorizontalAlignment='Center' VerticalAlignment='Center'/></Border><ControlTemplate.Triggers><Trigger Property='IsMouseOver' Value='True'><Setter TargetName='surface' Property='Background' Value='"+hover+"'/></Trigger><Trigger Property='IsPressed' Value='True'><Setter TargetName='surface' Property='Background' Value='"+(close?"#A92D3B":"#24465E")+"'/></Trigger></ControlTemplate.Triggers></ControlTemplate></Setter.Value></Setter></Style>");
 }
 static Button WindowButton(string tip,Geometry geometry,Action click,bool close=false){
  var path=new Path{Data=geometry,Stroke=Brushes.White,StrokeThickness=1.7,StrokeStartLineCap=PenLineCap.Square,StrokeEndLineCap=PenLineCap.Square,Width=14,Height=14,Stretch=Stretch.Uniform};
  var button=new Button{Content=path,ToolTip=tip,Style=ButtonStyle(close),Width=42,Height=40,Margin=new Thickness(0),Padding=new Thickness(0),Background=Brushes.Transparent,BorderBrush=Brushes.Transparent,BorderThickness=new Thickness(0),Focusable=false};
  AutomationProperties.SetName(button,tip);button.Click+=(s,e)=>click();return button;
 }
 public static bool? Show(Window d,bool contentFrame=true){
  RespectWorkArea(d);
  var original=d.Content;
  bool resize=d.ResizeMode==ResizeMode.CanResize||d.ResizeMode==ResizeMode.CanResizeWithGrip;
  d.Content=null;
  d.AllowsTransparency=false;
  d.WindowStyle=WindowStyle.None;
  d.Background=B("#081C2D");
  d.MaxHeight=Math.Min(d.MaxHeight,SystemParameters.WorkArea.Height*.88);
  d.MaxWidth=Math.Min(d.MaxWidth,SystemParameters.WorkArea.Width*.92);
  if(d.SizeToContent!=SizeToContent.Height&&d.SizeToContent!=SizeToContent.WidthAndHeight&&!double.IsNaN(d.Height))d.Height=Math.Min(d.MaxHeight,d.Height+38);
  WindowChrome.SetWindowChrome(d,new WindowChrome{CaptionHeight=38,ResizeBorderThickness=new Thickness(resize?6:0),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(0),UseAeroCaptionButtons=false});
  var root=new DockPanel{LastChildFill=true};
  var bar=new Border{Height=38,Background=B("#06182C"),BorderBrush=B("#D9B54B"),BorderThickness=new Thickness(0,0,0,2)};
  DockPanel.SetDock(bar,Dock.Top);root.Children.Add(bar);
  var row=new DockPanel{LastChildFill=true};bar.Child=row;
  // Sekme pencerelerindeki başlık düğmeleri ana BİLİRKİŞİ PRO penceresiyle aynı ölçü, ikon ve etkileşimi kullanır.
  var close=WindowButton("Kapat",Geometry.Parse("M1,1 L13,13 M13,1 L1,13"),()=>d.Close(),true);
  DockPanel.SetDock(close,Dock.Right);WindowChrome.SetIsHitTestVisibleInChrome(close,true);row.Children.Add(close);
  if(resize){
   var maxPath=new Path{Data=Geometry.Parse(d.WindowState==WindowState.Maximized?"M4,1 H13 V10 H10 M1,4 H10 V13 H1 Z":"M1,1 H13 V13 H1 Z"),Stroke=Brushes.White,StrokeThickness=1.6,Width=14,Height=14,Stretch=Stretch.Uniform};
   var max=new Button{Content=maxPath,ToolTip="Büyüt / Geri yükle",Style=ButtonStyle(false),Width=42,Height=40,Padding=new Thickness(0),Margin=new Thickness(0),Background=Brushes.Transparent,BorderBrush=Brushes.Transparent,BorderThickness=new Thickness(0),Focusable=false};
   AutomationProperties.SetName(max,"Büyüt / geri yükle");max.Click+=(s,e)=>d.WindowState=d.WindowState==WindowState.Maximized?WindowState.Normal:WindowState.Maximized;
   d.StateChanged+=(s,e)=>maxPath.Data=Geometry.Parse(d.WindowState==WindowState.Maximized?"M4,1 H13 V10 H10 M1,4 H10 V13 H1 Z":"M1,1 H13 V13 H1 Z");
   DockPanel.SetDock(max,Dock.Right);WindowChrome.SetIsHitTestVisibleInChrome(max,true);row.Children.Add(max);
  }
  var min=WindowButton("Küçült",Geometry.Parse("M0,6 H14"),()=>d.WindowState=WindowState.Minimized);
  DockPanel.SetDock(min,Dock.Right);WindowChrome.SetIsHitTestVisibleInChrome(min,true);row.Children.Add(min);
  var title=new TextBlock{Text=d.Title,Foreground=B("#E5C66D"),FontSize=15,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(14,0,8,0),TextTrimming=TextTrimming.CharacterEllipsis};row.Children.Add(title);
  object framedContent=original;
  if(contentFrame){
   framedContent=new Border{Margin=new Thickness(9),Padding=new Thickness(10),Background=B("#081D30"),BorderBrush=B("#355A74"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(10),Child=new ContentPresenter{Content=original}};
  }
  root.Children.Add(new ContentPresenter{Content=framedContent});
  d.Content=new Border{Background=B("#081C2D"),BorderBrush=B("#D9B54B"),BorderThickness=new Thickness(1.25),Child=root};
  d.PreviewKeyDown+=(s,e)=>{if(e.Key==System.Windows.Input.Key.Escape){e.Handled=true;d.Close();}};
  return d.ShowDialog();
 }
}
