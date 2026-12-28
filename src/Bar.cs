using System;
using System.Drawing;
using System.Windows.Forms;
using System.Net;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Threading.Tasks;
partial class Bar:Form {
 [DllImport("user32.dll")] static extern bool SetProcessDPIAware();
 [DllImport("user32.dll")] static extern IntPtr SendMessage(IntPtr h,int m,IntPtr w,string s);
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h,out RECT r);
 struct RECT {public int l,t,r,b;}
 [STAThread] static void Main(string[] args){
 ServicePointManager.SecurityProtocol=(SecurityProtocolType)3072;SetProcessDPIAware();Application.EnableVisualStyles();
 if(args.Length>0 && args[0]=="--guide"){
 using(var b=new Bar()){
 b.HoverStep(false,0);b.HoverStep(true,4999);Console.WriteLine(b.guide==null);
 b.HoverStep(true,5000);Console.WriteLine(b.guide.Visible);
 b.input.Text="x";Console.WriteLine(!b.guide.Visible);
 b.HoverStep(false,0);b.HoverStep(true,5000);b.HoverStep(false,5100);Console.WriteLine(!b.guide.Visible);
 }return;}
 if(args.Length>0 && args[0]=="--test"){Check();return;}
 bool owner;using(var m=new System.Threading.Mutex(true,"Local\\QuickGoogleBar_v1",out owner)){if(owner)Application.Run(new Bar());}
 }
 static async Task<string[]> Fetch(string s){
 using(var c=new WebClient()){
 c.Encoding=System.Text.Encoding.UTF8;
 var json=await c.DownloadStringTaskAsync("https://suggestqueries.google.com/complete/search?client=firefox&hl=en&q="+Uri.EscapeDataString(s));
 var data=new JavaScriptSerializer().Deserialize<object[]>(json);
 return Array.ConvertAll((object[])data[1],x=>x.ToString());
 }}
  class SearchField:TextBox {
 protected override void WndProc(ref Message m){
 base.WndProc(ref m);
 if(m.Msg==15 && TextLength==0 && !Focused)using(var g=CreateGraphics()){
 TextRenderer.DrawText(g,"Search Google",Font,ClientRectangle,Color.FromArgb(200,201,205),TextFormatFlags.Left|TextFormatFlags.NoPadding|TextFormatFlags.VerticalCenter|TextFormatFlags.SingleLine);}
 }
 protected override void OnGotFocus(EventArgs e){base.OnGotFocus(e);Invalidate();}
 protected override void OnLostFocus(EventArgs e){base.OnLostFocus(e);Invalidate();}
 }
 TextBox input=new SearchField();ListBox list=new ListBox();
 Timer delay=new Timer{Interval=260},watch=new Timer{Interval=800};
 int lastBottom,version,h,w,x,y; bool live=true;
 protected override bool ShowWithoutActivation{get{return true;}}
 protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=128;return p;}}
 [DllImport("user32.dll")] static extern IntPtr FindWindow(string c,string n);
[DllImport("user32.dll")] static extern IntPtr FindWindowEx(IntPtr p,IntPtr a,string c,string n);
int StartPositionX(){
 var b=Screen.PrimaryScreen.Bounds;
 var tray=FindWindow("Shell_TrayWnd",null);RECT r;
 if(tray!=IntPtr.Zero && GetWindowRect(FindWindowEx(tray,IntPtr.Zero,"ReBarWindow32",null),out r) && r.l>b.Left+w+150 && r.l<b.Left+b.Width*0.65 && r.b==b.Bottom)
 return r.l-(r.b-r.t)-w-6;
 return b.Left+(int)(b.Width*0.411)-w;
}
void LayoutBar(){
 var screen=Screen.PrimaryScreen;var a=screen.WorkingArea;
 h=input.Font.Height+20;w=h*7;x=StartPositionX();
 lastBottom=a.Bottom;int gap=screen.Bounds.Bottom-a.Bottom;
 y=gap>=h?a.Bottom+(gap-h)/2:a.Bottom-h-6;
 int extra=list.Items.Count*list.ItemHeight;
 SetBounds(x,y-extra,w,h+extra);
 list.SetBounds(0,0,w,extra);list.Visible=extra>0;
 input.SetBounds(h,extra+10,w-h-18,input.Font.Height);
 using(var path=Round(w,h+extra))Region=new Region(path);Invalidate();
 }
 System.Drawing.Drawing2D.GraphicsPath Round(int width,int height){
 var p=new System.Drawing.Drawing2D.GraphicsPath();int d=height==h?h:20;
 p.AddArc(0,0,d,d,180,90);p.AddArc(width-d,0,d,d,270,90);
 p.AddArc(width-d,height-d,d,d,0,90);p.AddArc(0,height-d,d,d,90,90);p.CloseFigure();return p;
 }
 protected override void OnPaint(PaintEventArgs e){
 int top=Height-h;
 
 e.Graphics.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
 using(var pen=new Pen(Color.FromArgb(204,206,210),2.3f)){
 int a=15,b=top+(h-22)/2,d=16;
 e.Graphics.DrawEllipse(pen,a,b,d,d);e.Graphics.DrawLine(pen,a+d-2,b+d-2,a+d+6,b+d+6);}
 }
 void ClearList(){special=false;version++;delay.Stop();if(list.Items.Count>0){list.Items.Clear();LayoutBar();}}
 Bar(){
 Text="Quick Google";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
 ShowInTaskbar=false;TopMost=true;FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
 BackColor=input.BackColor=list.BackColor=Color.FromArgb(46,47,50);input.ForeColor=list.ForeColor=Color.WhiteSmoke;DoubleBuffered=true;AutoScaleMode=AutoScaleMode.None;
 input.Font=list.Font=new Font("Segoe UI",10);input.BorderStyle=list.BorderStyle=BorderStyle.None;input.MaxLength=2048;
 list.IntegralHeight=false;list.DrawMode=DrawMode.OwnerDrawFixed;list.ItemHeight=input.Font.Height+16;list.TabStop=false;
 list.DrawItem+=(s,e)=>{if(e.Index<0||e.Index>=list.Items.Count)return;
 using(var brush=new SolidBrush(e.Index==list.SelectedIndex?Color.FromArgb(68,70,75):BackColor))e.Graphics.FillRectangle(brush,e.Bounds);
 var r=e.Bounds;r.X+=18;r.Width-=36;TextRenderer.DrawText(e.Graphics,list.Items[e.Index].ToString(),input.Font,r,Color.WhiteSmoke,TextFormatFlags.VerticalCenter|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPrefix|TextFormatFlags.SingleLine);};
 Controls.Add(input);Controls.Add(list);LayoutBar();
 input.AccessibleName="Search Google";
 input.TextChanged+=(s,e)=>{ClearList();if(input.Text.Trim().Length>0)delay.Start();};
 delay.Tick+=(s,e)=>RunQuery(input.Text,false); Deactivate+=(s,e)=>ClearList();
 input.KeyDown+=(s,e)=>{
 int n=list.Items.Count;
 if(e.KeyCode==Keys.Enter)Choose(list.SelectedIndex);
 else if(e.KeyCode==Keys.Escape){if(n>0)ClearList();else input.Clear();}
 else if(e.KeyCode==Keys.Down&&n>0)list.SelectedIndex=(list.SelectedIndex+1)%n;
 else if(e.KeyCode==Keys.Up&&n>0)list.SelectedIndex=list.SelectedIndex<=0?n-1:list.SelectedIndex-1;
 else return;e.SuppressKeyPress=true;};
 list.MouseClick+=(s,e)=>{int i=list.IndexFromPoint(e.Location);if(i>=0&&e.Button==MouseButtons.Left){input.Focus();Choose(i);}};
 MouseClick+=(s,e)=>{if(e.Button==MouseButtons.Left){input.Focus();if(e.X<h)Choose(-1);}};
 var menu=new ContextMenuStrip();var toggle=new ToolStripMenuItem("Google suggestions"){Checked=true,CheckOnClick=true};
 toggle.Click+=(s,e)=>{live=toggle.Checked;ClearList();};menu.Items.Add(toggle);
 menu.Items.Add("Search shortcuts",null,(s,e)=>MessageBox.Show(this,"yt music    •    YouTube\nreddit games    •    Reddit\nai question    •    ChatGPT\ng ai news    •    Google\n25*48    •    Calculator\n100 USD to INR    •    Daily rates\nip    •    Public IP via ipify\n\nPress Enter to open a search. Esc clears results.","Quick Google"));
 menu.Items.Add("Rates by ExchangeRate-API",null,(s,e)=>Process.Start("https://www.exchangerate-api.com/"));
 menu.Items.Add("Exit Quick Google",null,(s,e)=>Close());ContextMenuStrip=menu;
 watch.Tick+=(s,e)=>{RECT r;var b=Screen.PrimaryScreen.Bounds;var f=GetForegroundWindow();
 var cls=new System.Text.StringBuilder(128);GetClassName(f,cls,128);bool full=cls.ToString()!="Progman"&&cls.ToString()!="WorkerW"&&f!=Handle&&GetWindowRect(f,out r)&&r.l<=b.Left&&r.t<=b.Top&&r.r>=b.Right&&r.b>=b.Bottom;
 if(Visible==full)Visible=!full;
 if(Visible&&!ContainsFocus&&!menu.Visible){if(Left!=StartPositionX()||Top!=y||Screen.PrimaryScreen.WorkingArea.Bottom!=lastBottom)LayoutBar();SetWindowPos(Handle,(IntPtr)(-1),0,0,0,0,19);}
 };watch.Start();SetupGuide(menu);
 }
 [DllImport("user32.dll")]static extern int GetClassName(IntPtr h,System.Text.StringBuilder name,int size);[DllImport("user32.dll")]static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int w,int height,int flags);
}





