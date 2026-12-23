using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Threading;
using System.Runtime.InteropServices;
class Island : Window {
 [DllImport("user32.dll")] static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
 static void Media(byte key){keybd_event(key,0,0,UIntPtr.Zero);keybd_event(key,0,2,UIntPtr.Zero);}
 static Brush Ink(string hex){return (Brush)new BrushConverter().ConvertFromString("#"+hex);}
 const string mint="83F6CB", muted="ADB1BE";
 TextBlock clock,status,time,start,date;
 StackPanel detail;
 bool open,running,done;
 int minutes=25;
 TimeSpan left=TimeSpan.FromMinutes(25);
 DateTime deadline;
 DispatcherTimer pulse=new DispatcherTimer();
 static StackPanel Row(Panel p){var r=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};p.Children.Add(r);return r;}
 static TextBlock Label(Panel p,string s,double size,string color,double width){
 var t=new TextBlock{Text=s,FontSize=size,Foreground=Ink(color),Width=width,TextAlignment=TextAlignment.Center,VerticalAlignment=VerticalAlignment.Center,FontWeight=FontWeights.SemiBold};p.Children.Add(t);return t;}
 static TextBlock ActionBox(Panel p,string s,int w,Action a,bool accent=false){
 var b=new Border{Background=Ink(accent?mint:"25262E"),CornerRadius=new CornerRadius(16),Height=34,Width=w,Margin=new Thickness(3),Cursor=Cursors.Hand};
 var q=new Grid();b.Child=q;p.Children.Add(b);
 var t=Label(q,s,13,accent?"10251F":"F6F7FA",w);
 b.MouseEnter+=delegate{b.Opacity=.75;};b.MouseLeave+=delegate{b.Opacity=1;};
 b.MouseLeftButtonUp+=delegate(object o,MouseButtonEventArgs e){e.Handled=true;a();};return t;}
 void Expand(bool value){
 open=value;detail.Visibility=open?Visibility.Visible:Visibility.Collapsed;
 double w=open?332:214;
 Top=Math.Max(SystemParameters.WorkArea.Top,Math.Min(Top,SystemParameters.WorkArea.Bottom-(open?214:44)));var d=new Duration(TimeSpan.FromMilliseconds(170));
 var ease=new QuadraticEase{EasingMode=EasingMode.EaseOut};
 double x=Math.Max(SystemParameters.WorkArea.Left,Math.Min(Left+Width/2-w/2,SystemParameters.WorkArea.Right-w));
 BeginAnimation(LeftProperty,new DoubleAnimation(x,d){EasingFunction=ease});
 BeginAnimation(WidthProperty,new DoubleAnimation(w,d){EasingFunction=ease});
 BeginAnimation(HeightProperty,new DoubleAnimation(open?214:44,d){EasingFunction=ease});
 }
 void Reset(int m){minutes=m;running=done=false;left=TimeSpan.FromMinutes(m);Update();}
 void Toggle(){Update();if(done)Reset(minutes);running=!running;if(running)deadline=DateTime.UtcNow+left;Update();}
 void Update(){
 clock.Text=DateTime.Now.ToString("HH:mm");date.Text=DateTime.Now.ToString("ddd, MMM d");
 if(running){left=deadline-DateTime.UtcNow;if(left.TotalSeconds<=0){left=TimeSpan.Zero;done=true;running=false;System.Media.SystemSounds.Asterisk.Play();Expand(true);}}
 int sec=(int)Math.Ceiling(left.TotalSeconds);
 time.Text=String.Format("{0:00}:{1:00}",sec/60,sec%60);
 status.Text=done?"Finished":running?time.Text:left.TotalMinutes<minutes?"Paused":"Island Desk";
 start.Text=running?"Pause":done?"Again":left.TotalMinutes<minutes?"Resume":"Start";
 }
 public Island(){
 Title="Island Desk";WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;Topmost=true;ShowInTaskbar=false;ResizeMode=ResizeMode.NoResize;
 Width=214;Height=44;Left=SystemParameters.WorkArea.Left+(SystemParameters.WorkArea.Width-Width)/2;Top=SystemParameters.WorkArea.Top+10;
 FontFamily=new FontFamily("Segoe UI");
 var root=new StackPanel();
 Content=new Border{Background=Ink("0D0E13"),BorderBrush=Ink("363842"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(22),Child=root,ClipToBounds=true};
 var head=Row(root);head.Height=42;head.Background=Brushes.Transparent;head.Cursor=Cursors.Hand;
 Label(head,"●",14,mint,26);status=Label(head,"",13,mint,91);clock=Label(head,"",14,"FFFFFF",64);
 Point anchor=new Point();bool held=false;
 head.MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e){anchor=e.GetPosition(this);held=true;head.CaptureMouse();};
 head.MouseMove+=delegate(object o,MouseEventArgs e){if(held&&e.LeftButton==MouseButtonState.Pressed&&(e.GetPosition(this)-anchor).Length>5){held=false;head.ReleaseMouseCapture();double old=Left;BeginAnimation(LeftProperty,null);Left=old;DragMove();}};
 head.MouseLeftButtonUp+=delegate{head.ReleaseMouseCapture();if(held)Expand(!open);held=false;};
 detail=new StackPanel{Visibility=Visibility.Collapsed};root.Children.Add(detail);
 var r=Row(detail);r.Height=42;time=Label(r,"",27,"FFFFFF",104);date=Label(r,"",13,muted,116);ActionBox(r,"×",36,Close);
 r=Row(detail);foreach(int n in new int[]{5,15,25,50}){int m=n;ActionBox(r,m+" min",65,delegate{Reset(m);});}
 r=Row(detail);start=ActionBox(r,"Start",172,Toggle,true);ActionBox(r,"Reset",106,delegate{Reset(minutes);});
 r=Row(detail);ActionBox(r,"Prev",65,delegate{Media(177);});ActionBox(r,"Play / Pause",136,delegate{Media(179);});ActionBox(r,"Next",65,delegate{Media(176);});
 MouseRightButtonUp+=delegate{Close();};KeyDown+=delegate(object o,KeyEventArgs e){if(e.Key==Key.Escape)Expand(false);};
 Update();pulse.Interval=TimeSpan.FromMilliseconds(250);pulse.Tick+=delegate{Update();};pulse.Start();
 }
 [STAThread] static int Main(string[] args){
 var app=new Application();var i=new Island();
 if(args.Length>0&&args[0]=="--test"){i.Show();i.Expand(true);i.Reset(5);i.Toggle();i.Toggle();if(i.running||i.time.Text!="05:00")return 1;i.Toggle();i.deadline=DateTime.UtcNow.AddSeconds(-1);i.Update();if(!i.done)return 2;i.Close();return 0;}
 return app.Run(i);}
}

