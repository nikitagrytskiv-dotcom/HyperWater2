using System;
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text;
using System.IO;
using System.Diagnostics;
class Water:Form{
[DllImport("user32.dll")] static extern IntPtr GetDC(IntPtr a0);
[DllImport("user32.dll")] static extern bool SetProcessDPIAware();
[DllImport("gdi32.dll")] static extern int ChoosePixelFormat(IntPtr a0,byte[] a1);
[DllImport("gdi32.dll")] static extern bool SetPixelFormat(IntPtr a0,int a1,byte[] a2);
[DllImport("gdi32.dll")] static extern bool SwapBuffers(IntPtr a0);
[DllImport("opengl32.dll")] static extern IntPtr wglCreateContext(IntPtr a0);
[DllImport("opengl32.dll")] static extern bool wglMakeCurrent(IntPtr a0,IntPtr a1);
[DllImport("opengl32.dll")] static extern IntPtr wglGetProcAddress(string a0);
[DllImport("opengl32.dll")] static extern IntPtr glGetString(int a0);
[DllImport("opengl32.dll")] static extern void glViewport(int a0,int a1,int a2,int a3);
[DllImport("opengl32.dll")] static extern void glRectf(float a0,float a1,float a2,float a3);
[DllImport("opengl32.dll")] static extern void glTexParameteri(int a0,int a1,int a2);
[DllImport("opengl32.dll")] static extern void glTexImage2D(int a0,int a1,int a2,int a3,int a4,int a5,int a6,int a7,float[] a8);
[DllImport("opengl32.dll")] static extern void glReadPixels(int a0,int a1,int a2,int a3,int a4,int a5,IntPtr a6);
delegate int DglCreateShader(int a0); DglCreateShader glCreateShader;
delegate void DglShaderSource(int a0,int a1,string[] a2,IntPtr a3); DglShaderSource glShaderSource;
delegate void DglCompileShader(int a0); DglCompileShader glCompileShader;
delegate void DglGetShaderInfoLog(int a0,int a1,IntPtr a2,StringBuilder a3); DglGetShaderInfoLog glGetShaderInfoLog;
delegate int DglCreateProgram(); DglCreateProgram glCreateProgram;
delegate void DglAttachShader(int a0,int a1); DglAttachShader glAttachShader;
delegate void DglLinkProgram(int a0); DglLinkProgram glLinkProgram;
delegate void DglUseProgram(int a0); DglUseProgram glUseProgram;
delegate int DglGetUniformLocation(int a0,string a1); DglGetUniformLocation glGetUniformLocation;
delegate void DglUniform4f(int a0,float a1,float a2,float a3,float a4); DglUniform4f glUniform4f;
IntPtr dc;
int u,v,mode=0;
float time,tilt=.22f,wind=.65f,eye=2.7f;
bool pause,rain,drag;
Point mouse;
Random rand=new Random();
const int N=384;
float[] h=new float[N*N],old=new float[N*N];
protected override CreateParams CreateParams{get{var p=base.CreateParams;p.ClassStyle|=32;return p;}}
protected override void OnPaintBackground(PaintEventArgs e){}
int extra,place;
float surge=-100;
bool vortex,slow,wake;
string[] places={"Sunset Sound","Coral Lagoon","Neon Harbor","Aurora Lake","Red Canyon","Storm Sea"};
ContextMenuStrip panel=new ContextMenuStrip();
void Caption(){
Text="HYPER WATER  2    /    "+places[place]+"    |    Right-click for controls    |    F1 - F6   locations    |    Drag to splash    |    Wheel to zoom"+(pause?"    PAUSED":"")+(slow?"    0.25x":"");}
void ResetSea(int id){
place=id;mode=new[]{0,1,2,2,0,1}[id];wind=new[]{.65f,.28f,.34f,.18f,.39f,1.5f}[id];
rain=id==5;vortex=wake=slow=pause=drag=false;
eye=2.7f;tilt=.22f;time=0;surge=-100;Array.Clear(h,0,h.Length);Array.Clear(old,0,old.Length);Caption();}
void Option(string label,string hint,Action action,bool check=false){
var item=new ToolStripMenuItem(label);item.ShortcutKeyDisplayString=hint;item.Checked=check;
item.Click+=(a,b)=>{action();Caption();};panel.Items.Add(item);}
void MenuAt(Point pt){
drag=false;
while(panel.Items.Count>0){var first=panel.Items[0];panel.Items.RemoveAt(0);first.Dispose();}
panel.Font=SystemFonts.MenuFont;
for(int i=0;i<6;i++){int j=i;Option(places[j],"F"+(j+1),()=>ResetSea(j),place==i);}
panel.Items.Add(new ToolStripSeparator());
Option("Launch a giant wave","G",()=>{surge=time;pause=false;});
Option("Whirlpool","V",()=>vortex=!vortex,vortex);
Option("Moving wake","B",()=>wake=!wake,wake);
Option("Rain","R",()=>rain=!rain,rain);
Option("Wave size  /  "+(wind<.4?"Calm":wind<1?"Normal":"High"),"W",Waves);
Option("Light  /  "+new[]{"Sunset","Day","Moonlight"}[mode],"1 / 2 / 3",()=>mode=(mode+1)%3);
panel.Items.Add(new ToolStripSeparator());
Option("Slow motion","S",()=>slow=!slow,slow);
Option("Pause","Space",()=>pause=!pause,pause);
Option("Reset location","C",()=>ResetSea(place));
Option("Full screen","F11",Full);
panel.Show(this,pt);}
void Full(){bool full=FormBorderStyle!=FormBorderStyle.None;WindowState=FormWindowState.Normal;FormBorderStyle=full?FormBorderStyle.None:FormBorderStyle.Sizable;if(full)WindowState=FormWindowState.Maximized;}
void Waves(){wind=wind<.4f?.65f:wind<1?1.45f:.22f;}
void Init(){
dc=GetDC(Handle);
byte[] desc=new byte[40];desc[0]=40;desc[2]=1;desc[4]=37;desc[9]=32;
if(!SetPixelFormat(dc,ChoosePixelFormat(dc,desc),desc)||!wglMakeCurrent(dc,wglCreateContext(dc)))throw new Exception("OpenGL");
ResetSea(2);
foreach(var f in GetType().GetFields(System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic)){
if(f.Name.StartsWith("gl"))f.SetValue(this,Marshal.GetDelegateForFunctionPointer(wglGetProcAddress(f.Name),f.FieldType));}
int s=glCreateShader(35632);glShaderSource(s,1,new[]{shader},IntPtr.Zero);glCompileShader(s);
StringBuilder log=new StringBuilder(4096);glGetShaderInfoLog(s,4096,IntPtr.Zero,log);
if(log.ToString().Contains("error"))throw new Exception(log.ToString());
int p=glCreateProgram();glAttachShader(p,s);glLinkProgram(p);glUseProgram(p);
extra=glGetUniformLocation(p,"C");u=glGetUniformLocation(p,"A");v=glGetUniformLocation(p,"B");
glTexParameteri(3553,10241,9729);glTexParameteri(3553,10240,9729);
glTexParameteri(3553,10242,33071);glTexParameteri(3553,10243,33071);
MouseDown+=(o,e)=>{if(e.Button==MouseButtons.Right){MenuAt(e.Location);return;}drag=true;mouse=e.Location;Hit(1);};
MouseMove+=(o,e)=>{mouse=e.Location;};
MouseCaptureChanged+=(o,e)=>{if(!Capture)drag=false;};
MouseUp+=(o,e)=>drag=false;
MouseWheel+=(o,e)=>{eye=Math.Max(1.3f,Math.Min(10,eye-e.Delta*.0025f));tilt=.22f+(eye-2.7f)*.058f;};
KeyDown+=(o,e)=>{
if(e.KeyCode==Keys.Escape){Close();return;}
if(e.KeyCode==Keys.M)MenuAt(new Point(15,15));
if(e.KeyCode>=Keys.F1&&e.KeyCode<=Keys.F6)ResetSea(e.KeyCode-Keys.F1);
if(e.KeyCode==Keys.G){surge=time;pause=false;}
if(e.KeyCode==Keys.B)wake=!wake;
if(e.KeyCode==Keys.V)vortex=!vortex;
if(e.KeyCode==Keys.C)ResetSea(place);
if(e.KeyCode==Keys.S)slow=!slow;
if(e.KeyCode==Keys.Space)pause=!pause;
if(e.KeyCode==Keys.R)rain=!rain;
if(e.KeyCode==Keys.W)wind=wind<.4f?.65f:wind<1?1.45f:.22f;
if(e.KeyCode>=Keys.D1&&e.KeyCode<=Keys.D3)mode=e.KeyCode-Keys.D1;
if(e.KeyCode==Keys.F11)Full();Caption();
};
}
void Hit(float power){
float y=(.5f-mouse.Y/(float)ClientSize.Height)*1.12f;
if(y>=tilt)return;
float d=eye/(tilt-y);
Drop((int)(192+8*d*1.12f*(mouse.X-ClientSize.Width*.5f)/ClientSize.Height),(int)(16+8*d*(1+tilt*y)),power,7);
}
void Drop(int x,int y,float power,int r){
if(x<r||x>=N-r||y<r||y>=N-r)return;
for(int j=-r;j<=r;j++)for(int i=-r;i<=r;i++){
float a=(i*i+j*j)*5f/(r*r);int k=(y+j)*N+x+i;
float b=power*(1-a)*(float)Math.Exp(-a);
h[k]+=b;old[k]+=b;}
}
void Step(){
if(wake)Drop(192+(int)(82*Math.Sin(time*.6)),95+(int)(38*Math.Cos(time*.6)),.065f,5);
if(drag)Hit(.055f);
if(rain)for(int j=0;j<6;j++)Drop(rand.Next(N),rand.Next(N),.075f,3);
for(int y=1;y<N-1;y++)for(int k=y*N+1;k<(y+1)*N-1;k++){
float a=h[k];old[k]=a+.993f*(a-old[k])+.26f*(h[k-1]+h[k+1]+h[k-N]+h[k+N]-4*a);}
var tmp=h;h=old;old=tmp;time+=1f/100;
}
void Draw(){
int w=ClientSize.Width,l=ClientSize.Height;
glViewport(0,0,w,l);
glTexImage2D(3553,0,33326,N,N,0,6403,5126,h);
glUniform4f(u,w,l,time,tilt);glUniform4f(v,eye,wind,mode,rain?1:0);
glUniform4f(extra,place,time-surge,vortex?1:0,wake?1:0);
glRectf(-1,-1,1,1);
}
static void Main(string[] args){
SetProcessDPIAware();
try{new Water().Run(args.Length>0);}catch(Exception e){File.WriteAllText("water-error.txt",e.ToString());}
}
void Run(bool test){
ClientSize=new Size(test?880:Math.Min(1440,Screen.PrimaryScreen.WorkingArea.Width-60),test?495:Math.Min(810,Screen.PrimaryScreen.WorkingArea.Height-100));StartPosition=FormStartPosition.CenterScreen;
Init();if(!test)Show();
var sw=Stopwatch.StartNew();double last=0,acc=0;
int index=0;while(test||Created){
Application.DoEvents();if(!test&&!Created)break;
double now=sw.Elapsed.TotalSeconds;acc+=(slow?.25:1)*Math.Min(.07,now-last);last=now;
while(acc>=.01){if(!pause)Step();acc-=.01;}
if(WindowState==FormWindowState.Minimized){System.Threading.Thread.Sleep(80);continue;}
if(test){ResetSea(index%6);if(index==6)vortex=true;if(index==7)surge=-3.15f;time+=2;if(index==0)Drop(183,70,1,7);if(index==5)wake=true;for(int j=0;j<28;j++)Step();}
Draw();
if(test){
var b=new Bitmap(880,495,System.Drawing.Imaging.PixelFormat.Format24bppRgb);
var bits=b.LockBits(new Rectangle(0,0,880,495),System.Drawing.Imaging.ImageLockMode.WriteOnly,b.PixelFormat);
glReadPixels(0,0,880,495,32992,5121,bits.Scan0);b.UnlockBits(bits);b.RotateFlip(RotateFlipType.RotateNoneFlipY);b.Save("scene"+index+".png");b.Dispose();if(++index==8)return;continue;}
SwapBuffers(dc);
int delay=(int)(15-(sw.Elapsed.TotalSeconds-now)*1000);if(delay>0)System.Threading.Thread.Sleep(delay);
}
}
const string shader=@"#version 330 compatibility
uniform vec4 A,B,C;
uniform sampler2D field;
#define T A.z
float hash(vec2 p){
vec3 a=fract(p.xyx*vec3(.1031,.103,.0973));
a+=dot(a,a.yzx+33.33);return fract((a.x+a.y)*a.z);}
float noise(vec2 p){
vec2 i=floor(p),f=fract(p);f=f*f*(3.-2.*f);
return mix(mix(hash(i),hash(i+vec2(1,0)),f.x),mix(hash(i+vec2(0,1)),hash(i+1.),f.x),f.y);}
mat2 rot=mat2(.8,-.6,.6,.8);
float fb(vec2 p){
float a=0.,s=.5;for(int i=0;i<6;i++){a+=s*noise(p);p=rot*p*2.08;s*=.53;}return a;}
float sea(vec2 p,int count){
vec2 uv=p/48.+vec2(.5,.041667);float a=0.,amp=.19,k=.74;
vec2 dir=vec2(.48,.877);
for(int i=0;i<count;i++){
float phase=dot(p,dir)*k+T*sqrt(9.81*k)*(i%3==1?-.9:1.);
float w=exp(sin(phase)-1.);
a+=amp*(w-.465);
p-=dir*amp*w*cos(phase)*.83;
dir=mat2(-.7374,.67546,-.67546,-.7374)*dir;
amp*=i<8?.717:.606;k*=1.435;}
if(C.y<8.){
float front=p.y-(38.-5.6*C.y)+.44*sin(p.x*1.3);
a+=1.14*exp(-front*front*.49)*(1.-smoothstep(5.7,7.,C.y))/B.y;}
if(C.z>.5){
vec2 d=p-vec2(0.,8.);float r=length(d);
a+=(-1.15*exp(-1.4*r*r)+.105*sin(4.*atan(d.x,d.y)+r*5.-T*6.)*smoothstep(0.,.64,r)*exp(-.39*r))/B.y;}
return a*B.y+textureLod(field,uv,0.).r;}
vec3 sun,light,horizon,zen;
vec3 sky(vec3 d,bool land){
float y=max(.001,d.y);
float c=max(0.,dot(sun,d));
vec3 col=mix(horizon,zen,1.-exp(-y*3.8))+light*(.35*pow(c,8.)+.53*pow(c,80.)+12.*pow(c,8500.));
vec2 q=d.xz/(y+.028)*vec2(1.5,3.8)+vec2(.024*T,5.);
float clouds=smoothstep(.44,.78,fb(q))*smoothstep(.008,.16,y);
col=mix(col,horizon*.64+light*(.14+.9*pow(c,10.)),clouds*.83);
float x=atan(d.x,d.z);
if(B.z==2.){
vec2 st=vec2(x,y)*440.;
col+=vec3(.8,.9,1.)*smoothstep(.993,1.,hash(floor(st)))*(1.-smoothstep(.06,.48,length(fract(st)-.5)))*smoothstep(.04,.2,y);
}
if(C.x==3.){
float a=x*4.+T*.14;
float arc=.23+.062*sin(a)+.028*sin(2.6*a)+.045*noise(vec2(a*4.,T*.14));
float ribbon=exp(-abs(y-arc)*(y>arc?11.:75.))*(.35+.65*noise(vec2(x*140.+T,3.)));
col+=mix(vec3(.012,.65,.38),vec3(.32,.07,.54),smoothstep(arc,arc+.13,y))*ribbon;}
if(C.x==2.){
for(int i=0;i<3;i++){
float z=float(i);
float u=x*(36.-z*9.)+z*41.;
float seed=hash(vec2(floor(u),z));
float height=.022+(.21-.045*z)*pow(seed,2.)+.072*exp(-12.*abs(x+.35));
float edge=abs(fract(u)-.5);
float roof=height-.009*step(.27,edge);
if(y<roof&&edge<.47){
vec3 neon=mix(vec3(.01,.52,1.),vec3(1.,.035,.27),step(.5,hash(vec2(seed,33.))));
col=vec3(.014,.026,.062)*(.9-z*.32)+neon*.025;
vec2 windows=vec2(u*6.,y*183.);
float lit=step(.57,hash(floor(windows)+z))*step(.32,fract(windows.x))*step(.37,fract(windows.y));
col+=lit*mix(neon,vec3(1.,.58,.2),step(.76,hash(vec2(seed,9.))))*.94;
if(seed>.53&&(edge>.425||roof-y<.002))col+=neon*1.7;}
}
col+=vec3(.13,.04,.16)*exp(-y*18.);
}
else if(C.x!=5.){
for(int i=0;i<3;i++){
float k=float(i);
float rough=fb(vec2(x*5.+k*13.,k*7.));
float m=(.028+abs(x-.34)*.19)*rough-.012*k;
vec3 rock=mix(zen*.34,horizon,.58-.19*k)+light*.14*pow(c,14.);
if(C.x==1.){
m=(.028+.261*exp(-22.*pow(abs(x+.46),2.))+.12*exp(-31.*pow(abs(x-.57),2.)))*rough-.017*k;
rock=mix(vec3(.012,.105,.058),vec3(.18,.43,.28),fb(vec2(x*126.,y*72.))*.86+.11*noise(vec2(x*707.,y*711.)))+horizon*(.24-.1*k);
if(i==2){m=.009+noise(vec2(x*181.,3.))*.008;rock=vec3(.84,.69,.43);}}
if(C.x==3.){
m=(.17+.21*abs(x-.15))*rough-.049*k;
rock=mix(vec3(.006,.017,.041),vec3(.24,.37,.49),smoothstep(.092,.12,y+.052*noise(vec2(65.*x,25.*y))+.044*k)*(.28+.72*fb(vec2(44.*x+y*20.,13.*y))))*(1.-.35*k);}
if(C.x==4.){
float block=noise(vec2(x*8.+k*21.,k*32.));
m=(.134+.204*smoothstep(.06,.48,abs(x-.23)))*(.33+.57*smoothstep(.35,.46,block)+rough*.22)-.06*k;
rock=vec3(.58,.15,.055)*(.52+.44*fb(vec2(82.*x,y*14.))+.13*sin(y*295.+6.*rough)+.15*noise(vec2(x*540.,y*380.)))*(1.-.28*k)+horizon*(.28-.13*k);}
col=mix(col,rock,smoothstep(-.001,.001,m-y));}}
return col;}
void main(){
vec2 uv=(gl_FragCoord.xy-.5*A.xy)/A.y*1.12;
vec3 rd=normalize(vec3(uv.x,uv.y-A.w,1.+uv.y*A.w));
bool day=B.z==1.,night=B.z==2.;
sun=normalize(vec3(.33,day?.42:.112,1.));
light=day?vec3(1.,.99,.93):night?vec3(.24,.39,.62):vec3(1.,.54,.21);
horizon=day?vec3(.72,.89,1.):night?vec3(.068,.14,.27):vec3(1.,.57,.34);
zen=day?vec3(.046,.29,.67):night?vec3(.003,.009,.045):vec3(.055,.155,.36);
if(C.x==5.){zen*=.32;horizon*=.54;light*=.16;if(B.w>.5)horizon+=vec3(.72,.8,1.)*pow(max(0.,cos(T*1.13)),170.);}
vec3 col;
if(rd.y>=-.001)col=sky(rd,true);
else{
float t=(B.x-1.1)/(-rd.y);
for(int i=0;i<12;i++){
float gap=B.x+rd.y*t-sea(rd.xz*t,7);
t+=gap/(-rd.y+.18*B.y+.014);}
vec2 p=rd.xz*t;
float e=.004+t*.0007;
vec2 dx=vec2(e,0);
float h=sea(p,16);
vec2 slope=vec2(sea(p+dx,16)-sea(p-dx,16),sea(p+dx.yx,16)-sea(p-dx.yx,16))/(2.*e);
vec3 n=normalize(vec3(-slope.x,1.,-slope.y));
vec3 r=reflect(rd,n);r.y=abs(r.y);
float fres=.025+.975*pow(1.-clamp(dot(n,-rd),0.,1.),5.);
vec3 water=mix(vec3(.002,.036,.065),vec3(.012,.34,.32),smoothstep(-.18,.51,h+.17*dot(n,sun)))*(night?.21:day?1.:.67);
if(C.x==1.){
vec2 bed=p+slope*.85;
float caustic=pow(1.-abs(2.*noise(bed*3.+T*.29)-1.),9.);
water+=vec3(.048,.47,.38)*(.73+.47*fb(bed*2.)+.28*caustic)*exp(-t*.039)*(night?.12:1.);}
if(C.x==4.)water*=vec3(1.8,.67,.44);
if(C.x==2.)water+=vec3(.014,.01,.043);
float glint=max(0.,dot(r,sun));
col=mix(water,sky(r,false),C.x==2.?max(.26,fres):fres)+light*(5.*pow(glint,1400.)+.22*pow(glint,80.));
float foam=smoothstep(.28,.59,h+.1*length(slope)+.43*(fb(p*6.)-.55));
if(C.z>.5)foam+=.62*(1.-smoothstep(.1,1.8,length(p-vec2(0.,8.))))*fb(p*11.);
foam=clamp(foam,0.,1.)*smoothstep(.24,.71,fb(p*9.+T*.18)+.13*noise(p*41.));
col=mix(col,horizon*.78+light*.28,foam);
col=mix(col,horizon,1.-exp(-t*.0024));}
if(B.w>0.){
vec2 streak=(gl_FragCoord.xy+vec2(.21,1.)*T*825.)/vec2(3.,54.);
streak.x-=streak.y*3.78;
float drop=hash(floor(streak));
col=mix(col,horizon,.31*step(.958,drop)*pow(1.-abs(fract(streak.x)*2.-1.),3.)*sin(fract(streak.y)*3.14159));}
col=1.-exp(-col*1.44);
col=pow(col,vec3(.49))*(1.-.16*dot(uv,uv));
gl_FragColor=vec4(col,1.);}
";}


