using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
partial class Bar {
 sealed class Guide:Form {
  protected override bool ShowWithoutActivation {get{return true;}}
  protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ExStyle|=0x08000080;return p;}}
  public Guide(){
   FormBorderStyle=FormBorderStyle.None;StartPosition=FormStartPosition.Manual;
   BackColor=Color.FromArgb(38,39,42);TopMost=true;ShowInTaskbar=false;
   Font=new Font("Segoe UI",9.5f);int u=Font.Height;
   ClientSize=new Size(17*u,15*u);
   string[] examples={"weather hyderabad","yt lofi music","ai explain gravity","reddit best games","25*48","1250 × 18%","100 USD to INR","ip"};
   string[] labels={"Google","YouTube","ChatGPT","Reddit","Calculator","Percentage","Daily rates","Public IP"};
   Add("Search shortcuts",u, u/2,15*u,Color.White,true);
   for(int i=0;i<examples.Length;i++){
    int top=2*u+i*3*u/2;
    Add(examples[i],u,top,9*u,Color.WhiteSmoke,false);
    Add(labels[i],10*u,top,7*u,Color.FromArgb(180,202,230),false);
   }
   Add("Enter to run   ·   Esc to dismiss",u,27*u/2,16*u,Color.Silver,false);
   using(var path=new System.Drawing.Drawing2D.GraphicsPath()){
    int d=u;path.AddArc(0,0,d,d,180,90);path.AddArc(Width-d,0,d,d,270,90);
    path.AddArc(Width-d,Height-d,d,d,0,90);path.AddArc(0,Height-d,d,d,90,90);
    path.CloseFigure();Region=new Region(path);}
  }
  void Add(string text,int x,int y,int width,Color color,bool bold){
   var l=new Label{Text=text,Left=x,Top=y,Width=width,Height=Font.Height+5,ForeColor=color};
   if(bold)l.Font=new Font(Font,FontStyle.Bold);
   Controls.Add(l);
  }
 }
 readonly Timer hover=new Timer{Interval=100};
 readonly Stopwatch elapsed=new Stopwatch();
 Guide guide;bool dismissed;
 void DismissGuide(){
  dismissed=true;elapsed.Reset();if(guide!=null&&guide.Visible)guide.Hide();
 }
 void HoverStep(bool inside,long ms){
  if(!inside){DismissGuide();dismissed=false;return;}
  if(dismissed)return;
  if(!elapsed.IsRunning)elapsed.Start();
  if(ms<5000)return;
  if(guide==null)guide=new Guide();
  if(!guide.Visible){
   guide.Location=new Point(Left+(Width-guide.Width)/2,Top-guide.Height-8);
   guide.Show(this);
  }
 }
 void SetupGuide(ContextMenuStrip menu){
  hover.Tick+=(s,e)=>HoverStep(Visible&&!menu.Visible&&input.TextLength==0&&list.Items.Count==0&&Bounds.Contains(Cursor.Position),elapsed.ElapsedMilliseconds);
  input.TextChanged+=(s,e)=>DismissGuide();
  input.KeyDown+=(s,e)=>DismissGuide();
  input.MouseDown+=(s,e)=>DismissGuide();
  MouseDown+=(s,e)=>DismissGuide();
  menu.Opening+=(s,e)=>DismissGuide();
  LocationChanged+=(s,e)=>DismissGuide();
  FormClosed+=(s,e)=>{hover.Dispose();if(guide!=null)guide.Dispose();};
  hover.Start();
 }
}
