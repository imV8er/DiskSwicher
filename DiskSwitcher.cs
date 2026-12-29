using System;
using System.IO;

using System.Collections.Generic;

using System.Diagnostics;

using System.Drawing;

using System.Drawing.Drawing2D;

using System.Text;

using System.Threading.Tasks;

using System.Windows.Forms;

using System.Web.Script.Serialization;

using Microsoft.Win32;

using System.Runtime.InteropServices;

using System.Reflection;


[assembly: AssemblyVersion(AppVersion.AssemblyVersion)]

[assembly: AssemblyFileVersion(AppVersion.AssemblyVersion)]

[assembly: AssemblyInformationalVersion(AppVersion.Current)]


internal sealed class DiskInfo { public int Number; public string Name,Brand,Bus,UniqueId,UserLabel,PnpId,ParentId; public long Size; public long FreeSpace; public double ReadSpeed; public double WriteSpeed; public bool Offline,Protected,IsWindows,Removable,Ejected; public string[] Letters; public string LetterText { get { return Letters==null?"":String.Join(", ",Letters); } } public double UsedPercent { get { return Size>0?Math.Round(100.0*(Size-FreeSpace)/Size,1):0; } } public string UsedText { get { return Size>0?String.Format("{0:0.#} GB / {1:0.#} GB ({2}%)",(Size-FreeSpace)/1000000000.0,Size/1000000000.0,UsedPercent):"N/A"; } } public string SpeedText { get { return String.Format("R:{0} W:{1}",FormatSpeed(ReadSpeed),FormatSpeed(WriteSpeed)); } } static string FormatSpeed(double bps){if(bps<1024)return bps.ToString("0")+" B/s";if(bps<1024*1024)return (bps/1024).ToString("0.#")+" KB/s";if(bps<1024*1024*1024)return (bps/1024/1024).ToString("0.#")+" MB/s";return (bps/1024/1024/1024).ToString("0.#")+" GB/s";} }

internal sealed class LoadingBar:Control{Palette p;readonly Timer timer;double progress;const int DURATION=3000;public LoadingBar(){p=Palette.Make(false);Height=8;DoubleBuffered=true;Visible=false;timer=new Timer();timer.Interval=50;timer.Tick+=delegate{progress+=timer.Interval/(double)DURATION;if(progress>=1)progress=1;Invalidate();};}public void SetPalette(Palette palette){p=palette;Invalidate();}public void Start(){progress=0;Visible=true;timer.Start();}public void Stop(){timer.Stop();Visible=false;progress=0;Invalidate();}public void Finish(){timer.Stop();progress=1;Invalidate();System.Threading.Tasks.Task.Delay(350).ContinueWith(t=>{try{BeginInvoke((MethodInvoker)delegate{Visible=false;progress=0;Invalidate();});}catch{}});}static Color Mix(Color a,Color b,int t){return Color.FromArgb((a.R*t+b.R*(255-t))/255,(a.G*t+b.G*(255-t))/255,(a.B*t+b.B*(255-t))/255);}protected override void OnPaint(PaintEventArgs e){Graphics g=e.Graphics;int h=Height;int trackH=h-4;int y=(h-trackH)/2;using(var bg=new SolidBrush(Mix(p.Surface,p.Border,120)))g.FillRectangle(bg,0,y,Width,trackH);int w=(int)(Width*progress);if(w>0){using(var brush=new SolidBrush(p.Accent))g.FillRectangle(brush,0,y,Math.Min(w,Width),trackH);}}}

internal sealed class Palette {

 public Color Background,BgTop,BgBottom,Glow,Surface,GlassTop,GlassBottom,Specular,Hover,Text,Secondary,Border,Accent,AccentText,Success,Danger,Button,ButtonText,MenuHover,Separator,Glow2;
 public int CardRadius=14,PickerRadius=10,SmallRadius=7,PillRadius=0;public bool CardShadow=false;public bool Liquid=false;

 public static Palette Make(bool light){return light?new Palette{

  Background=Color.FromArgb(236,243,251),BgTop=Color.FromArgb(232,240,250),BgBottom=Color.FromArgb(245,248,253),Glow=Color.FromArgb(46,72,145,255),

  Surface=Color.FromArgb(250,252,255),GlassTop=Color.FromArgb(235,255,255,255),GlassBottom=Color.FromArgb(205,238,246,255),Specular=Color.FromArgb(215,255,255,255),

  Hover=Color.FromArgb(228,239,252),Text=Color.FromArgb(20,32,48),Secondary=Color.FromArgb(88,105,126),Border=Color.FromArgb(203,216,232),

  Accent=Color.FromArgb(37,99,235),AccentText=Color.White,Success=Color.FromArgb(20,138,98),Danger=Color.FromArgb(186,62,62),

  Button=Color.FromArgb(238,244,252),ButtonText=Color.FromArgb(28,46,68),MenuHover=Color.FromArgb(224,236,250),Separator=Color.FromArgb(212,223,236),Glow2=Color.FromArgb(23,20,138,98)

 }:new Palette{

  Background=Color.FromArgb(13,18,27),BgTop=Color.FromArgb(11,16,25),BgBottom=Color.FromArgb(19,27,40),Glow=Color.FromArgb(52,64,155,255),

  Surface=Color.FromArgb(24,33,46),GlassTop=Color.FromArgb(170,36,48,66),GlassBottom=Color.FromArgb(145,20,28,40),Specular=Color.FromArgb(46,255,255,255),

  Hover=Color.FromArgb(34,46,64),Text=Color.FromArgb(236,242,250),Secondary=Color.FromArgb(152,168,188),Border=Color.FromArgb(56,72,94),

  Accent=Color.FromArgb(92,164,255),AccentText=Color.FromArgb(11,22,40),Success=Color.FromArgb(88,218,168),Danger=Color.FromArgb(255,132,132),

  Button=Color.FromArgb(36,48,65),ButtonText=Color.FromArgb(228,238,250),MenuHover=Color.FromArgb(44,59,80),Separator=Color.FromArgb(49,62,80),Glow2=Color.FromArgb(26,88,218,168)

 };}

 public static Palette MakeApple(bool light){Palette p=light?new Palette{

  Background=Color.FromArgb(226,236,250),BgTop=Color.FromArgb(230,239,252),BgBottom=Color.FromArgb(201,216,238),Glow=Color.FromArgb(140,0,122,255),

  Surface=Color.FromArgb(251,252,254),GlassTop=Color.FromArgb(84,255,255,255),GlassBottom=Color.FromArgb(58,238,243,251),Specular=Color.FromArgb(235,255,255,255),

  Hover=Color.FromArgb(140,255,255,255),Text=Color.FromArgb(28,28,30),Secondary=Color.FromArgb(96,96,103),Border=Color.FromArgb(160,255,255,255),

  Accent=Color.FromArgb(0,122,255),AccentText=Color.White,Success=Color.FromArgb(36,138,61),Danger=Color.FromArgb(255,59,48),

  Button=Color.FromArgb(224,231,240),ButtonText=Color.FromArgb(28,28,30),MenuHover=Color.FromArgb(232,232,237),Separator=Color.FromArgb(208,208,214),Glow2=Color.FromArgb(75,0,122,255)

 }:new Palette{

  Background=Color.FromArgb(5,7,12),BgTop=Color.FromArgb(8,10,16),BgBottom=Color.FromArgb(12,16,26),Glow=Color.FromArgb(125,10,132,255),

  Surface=Color.FromArgb(28,28,30),GlassTop=Color.FromArgb(30,90,94,104),GlassBottom=Color.FromArgb(20,60,64,72),Specular=Color.FromArgb(95,255,255,255),

  Hover=Color.FromArgb(80,120,120,130),Text=Color.FromArgb(242,242,247),Secondary=Color.FromArgb(152,152,157),Border=Color.FromArgb(100,255,255,255),

  Accent=Color.FromArgb(10,132,255),AccentText=Color.White,Success=Color.FromArgb(48,209,88),Danger=Color.FromArgb(255,69,58),

  Button=Color.FromArgb(44,44,46),ButtonText=Color.FromArgb(242,242,247),MenuHover=Color.FromArgb(44,44,46),Separator=Color.FromArgb(56,56,58),Glow2=Color.FromArgb(66,96,64,224)

 };p.CardRadius=24;p.PickerRadius=999;p.SmallRadius=999;p.PillRadius=999;p.CardShadow=true;p.Liquid=true;return p;}

}

internal static class Backdrop {
 static Bitmap sharp;static Size size=Size.Empty;static Color lastTop,lastBottom,lastGlow,lastGlow2;
 internal static void Update(Palette p,Rectangle r){
  int w=Math.Max(2,r.Width),h=Math.Max(2,r.Height);
  if(sharp!=null&&size.Width==w&&size.Height==h&&lastTop==p.BgTop&&lastBottom==p.BgBottom&&lastGlow==p.Glow&&lastGlow2==p.Glow2)return;
  if(sharp==null||sharp.Width!=w||sharp.Height!=h){if(sharp!=null)sharp.Dispose();sharp=new Bitmap(w,h,System.Drawing.Imaging.PixelFormat.Format32bppArgb);}
  using(var g=Graphics.FromImage(sharp)){
   g.SmoothingMode=SmoothingMode.AntiAlias;
   Rectangle rr=new Rectangle(0,0,w,h);
   using(var bg=new LinearGradientBrush(rr,p.BgTop,p.BgBottom,115f))g.FillRectangle(bg,rr);
   using(var gp=new GraphicsPath()){gp.AddEllipse(-w/5,-h/4,w*3/4,h*3/4);using(var pb=new PathGradientBrush(gp)){pb.CenterColor=p.Glow;pb.SurroundColors=new Color[]{Color.Transparent};g.FillPath(pb,gp);}}
   using(var gp2=new GraphicsPath()){gp2.AddEllipse(w/2,h/3,w*3/4,h*3/4);using(var pb2=new PathGradientBrush(gp2)){pb2.CenterColor=p.Glow2;pb2.SurroundColors=new Color[]{Color.Transparent};g.FillPath(pb2,gp2);}}
   
   
  }
  size=new Size(w,h);lastTop=p.BgTop;lastBottom=p.BgBottom;lastGlow=p.Glow;lastGlow2=p.Glow2;
 }
 internal static Bitmap Sharp{get{return sharp;}}
}
internal static class AppLog {

 static readonly object sync=new object();static readonly JavaScriptSerializer serializer=new JavaScriptSerializer{MaxJsonLength=4*1024*1024};internal static JavaScriptSerializer Json{get{return serializer;}}static int cachedPid;static bool dirReady=false;internal static int Pid{get{int v=cachedPid;if(v==0){using(Process pr=Process.GetCurrentProcess())v=pr.Id;cachedPid=v;}return v;}}internal static string Cap(string value,int max){if(value==null)return null;if(value.Length<=max)return value;return value.Substring(0,max)+" [+"+(value.Length-max)+" chars omitted]";}

 internal static string FolderPath{get{return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DiskSwitcher","Logs");}}

 internal static Dictionary<string,object> Data(params object[] values){var d=new Dictionary<string,object>();for(int i=0;i+1<values.Length;i+=2)d[Convert.ToString(values[i])]=values[i+1];return d;}

 internal static Dictionary<string,object> ExceptionInfo(Exception ex){if(ex==null)return null;return Data("Type",ex.GetType().FullName,"Message",ex.Message,"HResult",String.Format("0x{0:X8}",ex.HResult),"StackTrace",ex.StackTrace,"Inner",ex.InnerException==null?null:ExceptionInfo(ex.InnerException));}

 internal static void Record(string name,Dictionary<string,object> details=null){try{int pid=Pid;var entry=Data("TimestampUtc",DateTime.UtcNow.ToString("o",System.Globalization.CultureInfo.InvariantCulture),"LocalTime",DateTime.Now.ToString("o",System.Globalization.CultureInfo.InvariantCulture),"ProcessId",pid,"ThreadId",System.Threading.Thread.CurrentThread.ManagedThreadId,"Event",name,"Details",details??new Dictionary<string,object>());string line=serializer.Serialize(entry);lock(sync){if(!dirReady){System.IO.Directory.CreateDirectory(FolderPath);dirReady=true;try{foreach(string oldLog in System.IO.Directory.GetFiles(FolderPath,"*.log")){if(System.IO.File.GetLastWriteTimeUtc(oldLog)<DateTime.UtcNow.AddDays(-30))System.IO.File.Delete(oldLog);}}catch{}}string path=System.IO.Path.Combine(FolderPath,"DiskSwitcher-"+AppVersion.Display+"-"+DateTime.Now.ToString("yyyyMMdd",System.Globalization.CultureInfo.InvariantCulture)+".log");using(var stream=new System.IO.FileStream(path,System.IO.FileMode.Append,System.IO.FileAccess.Write,System.IO.FileShare.ReadWrite))using(var writer=new System.IO.StreamWriter(stream,new UTF8Encoding(false))){writer.WriteLine(line);writer.Flush();stream.Flush();}}}catch(Exception logError){System.Diagnostics.Debug.WriteLine("Disk Switcher logging failed: "+logError);}}

}

internal static class AppVersion {

    #if DSBUILD

    internal const string Build=DiskSwitcher.BuildConstants.Number;

    #else

    internal const string Build="build";

    #endif

    internal const string Base="2.0";internal const string Current=Base+"."+Build;internal const string Display="v"+Current;

    #if DSBUILD

    internal const string AssemblyVersion=Base+"."+Build+".0";

    #else

    internal const string AssemblyVersion=Base+".0.0";

    #endif

 }

internal sealed class UpdateVerificationException:Exception{internal UpdateVerificationException(string message):base(message){}}

internal static class UpdateChecker {

 // The repository may be renamed: ask for the new name first, then the old one.
 static readonly string[] RepoNames={"DiskSwitcher","DiskSwicher"};

 internal static string ActiveRepo="DiskSwicher";

 static readonly System.Text.RegularExpressions.Regex VersionRegex=new System.Text.RegularExpressions.Regex(@"(\d+(?:\.\d+)+)");

 internal static string FetchLatestVersion(){

   return FetchLatestReleaseInfo();

  }

 static bool IsFlag(Dictionary<string,object> d,string key){object v;return d!=null&&d.TryGetValue(key,out v)&&v is bool&&(bool)v;}

 static IEnumerable<object> Enumerate(object value){var e=value as System.Collections.IEnumerable;if(e==null)yield break;foreach(object item in e)yield return item;}

 internal static string ExtractVersion(string text){System.Text.RegularExpressions.Match m=VersionRegex.Match(text??"");return m.Success?m.Groups[1].Value:null;}

 internal static bool IsNewer(string remote,string local){int[] a=Parse(remote),b=Parse(local);int max=Math.Max(a.Length,b.Length);for(int i=0;i<max;i++){int x=i<a.Length?a[i]:0,y=i<b.Length?b[i]:0;if(x!=y)return x>y;}return false;}

 static int[] Parse(string version){var parts=(version??"").Split('.');var values=new List<int>();foreach(string part in parts){int n;values.Add(int.TryParse(part,out n)?n:0);}return values.ToArray();}

 internal static string LatestAssetUrl=null,LatestAssetName=null,LatestAssetDigest=null;internal static long LatestAssetSize=-1;internal static string LatestAssetVersion=null; internal static string PendingStagingPath=null,PendingTargetPath=null,PendingPlainExePath=null;

 internal static string FetchLatestReleaseInfo(){foreach(string repo in RepoNames){string version=FetchFromRepo(repo);if(version!=null){ActiveRepo=repo;return version;}}return null;}

 static string FetchFromRepo(string repo){
   try{
    System.Net.ServicePointManager.SecurityProtocol|=System.Net.SecurityProtocolType.Tls12;
    var request=(System.Net.HttpWebRequest)System.Net.WebRequest.Create("https://api.github.com/repos/imV8er/"+repo+"/releases?per_page=15");
    request.UserAgent="DiskSwitcher";request.Accept="application/vnd.github+json";request.Timeout=15000;request.ReadWriteTimeout=30000;
    string json;using(var response=(System.Net.HttpWebResponse)request.GetResponse())using(var reader=new System.IO.StreamReader(response.GetResponseStream(),Encoding.UTF8)){if(response.ResponseUri.Scheme!=Uri.UriSchemeHttps||response.ResponseUri.Host!="api.github.com")throw new Exception("Unexpected release API address.");json=reader.ReadToEnd();}
    var releases=AppLog.Json.Deserialize<List<Dictionary<string,object>>>(json);
    string bestExe=null,bestAny=null,assetUrl=null,assetName=null,assetDigest=null;long assetSize=-1;bool assetIsSetup=false;
    if(releases!=null)foreach(Dictionary<string,object> rel in releases){
     if(rel==null||IsFlag(rel,"draft")||IsFlag(rel,"prerelease"))continue;
     string anyVer=ExtractVersion(rel.ContainsKey("name")?Convert.ToString(rel["name"]):null)??ExtractVersion(rel.ContainsKey("tag_name")?Convert.ToString(rel["tag_name"]):null);
     if(anyVer!=null&&(bestAny==null||IsNewer(anyVer,bestAny)))bestAny=anyVer;
     object assets;
     if(rel.TryGetValue("assets",out assets))foreach(object item in Enumerate(assets)){
      var asset=item as Dictionary<string,object>;if(asset==null)continue;
      string name=asset.ContainsKey("name")?Convert.ToString(asset["name"]):null;
      if(name==null||!name.EndsWith(".exe",StringComparison.OrdinalIgnoreCase))continue;
      if(!asset.ContainsKey("browser_download_url")||!IsTrustedAssetUrl(Convert.ToString(asset["browser_download_url"])))continue;
      string candidate=ExtractVersion(name);if(candidate==null)continue;
      bool isSetup=name.IndexOf("setup",StringComparison.OrdinalIgnoreCase)>=0;
      bool take=bestExe==null||IsNewer(candidate,bestExe)||(!IsNewer(bestExe,candidate)&&!IsNewer(candidate,bestExe)&&isSetup&&!assetIsSetup);
      if(anyVer!=null&&(bestAny==null||IsNewer(anyVer,bestAny)))bestAny=anyVer;
      if(take){bestExe=candidate;assetIsSetup=isSetup;assetName=name;assetUrl=Convert.ToString(asset["browser_download_url"]);object sz;assetSize=asset.TryGetValue("size",out sz)&&sz!=null?Convert.ToInt64(sz):-1;object dg;assetDigest=asset.TryGetValue("digest",out dg)&&dg!=null?Convert.ToString(dg):null;}
     }}
    if(bestExe!=null){LatestAssetUrl=assetUrl;LatestAssetName=assetName;LatestAssetSize=assetSize;LatestAssetDigest=assetDigest;LatestAssetVersion=bestExe;}
    else{LatestAssetUrl=null;LatestAssetName=null;LatestAssetSize=-1;LatestAssetDigest=null;LatestAssetVersion=null;}
    string best=bestExe??bestAny;
    AppLog.Record("update.release_info_parsed",AppLog.Data("BestVersion",best,"Asset",LatestAssetName,"AssetUrl",LatestAssetUrl==null?null:LatestAssetUrl.Substring(0,Math.Min(80,LatestAssetUrl.Length)),"AssetSize",LatestAssetSize,"AssetDigest",LatestAssetDigest));
    return best;
   }catch(Exception ex){AppLog.Record("update.release_info_failed",AppLog.Data("Repo",repo,"Exception",AppLog.ExceptionInfo(ex)));return null;}
  }

 // Only HTTPS release files of this repository may be downloaded.
 internal static bool IsTrustedAssetUrl(string url){Uri u;if(!Uri.TryCreate(url,UriKind.Absolute,out u)||u.Scheme!=Uri.UriSchemeHttps||!u.IsDefaultPort||u.UserInfo.Length>0||u.Host!="github.com")return false;foreach(string repo in RepoNames)if(u.AbsolutePath.StartsWith("/imV8er/"+repo+"/releases/download/",StringComparison.OrdinalIgnoreCase))return true;return false;}

 // GitHub serves release files by redirecting to its own storage hosts.
 static bool IsTrustedRedirect(Uri u){if(u.Scheme!=Uri.UriSchemeHttps||!u.IsDefaultPort||u.UserInfo.Length>0)return false;return u.Host=="release-assets.githubusercontent.com"||u.Host=="objects.githubusercontent.com"||IsTrustedAssetUrl(u.AbsoluteUri);}

 internal static string RequireDigest(string digest){System.Text.RegularExpressions.Match m=System.Text.RegularExpressions.Regex.Match((digest??"").Trim(),@"^sha256:([0-9a-fA-F]{64})$");if(!m.Success)throw new UpdateVerificationException("The release has no usable SHA-256 digest.");return m.Groups[1].Value.ToLowerInvariant();}

 static System.Net.HttpWebResponse OpenDownload(string url){
   if(!IsTrustedAssetUrl(url))throw new UpdateVerificationException("Untrusted download address.");
   System.Net.ServicePointManager.SecurityProtocol|=System.Net.SecurityProtocolType.Tls12;
   Uri u=new Uri(url);
   for(int hop=0;hop<6;hop++){
    var request=(System.Net.HttpWebRequest)System.Net.WebRequest.Create(u);request.UserAgent="DiskSwitcher";request.Timeout=30000;request.ReadWriteTimeout=300000;request.AllowAutoRedirect=false;
    var response=(System.Net.HttpWebResponse)request.GetResponse();int code=(int)response.StatusCode;
    if(code==200)return response;
    string location=response.Headers["Location"];response.Close();
    if(code<300||code>399||String.IsNullOrEmpty(location))throw new Exception("Download failed (HTTP "+code+").");
    u=new Uri(u,location);
    if(!IsTrustedRedirect(u))throw new UpdateVerificationException("Download was redirected to an untrusted address: "+u.Host);
   }
   throw new Exception("Too many redirects.");
  }

 internal static long DownloadToFile(string url,string dest,Action<long,long> progress,long expectedSize,string expectedDigest){
   RequireDigest(expectedDigest);
   using(var response=OpenDownload(url))using(var input=response.GetResponseStream())return SaveVerified(input,response.ContentLength,dest,progress,expectedSize,expectedDigest);
  }

 static long SaveVerified(System.IO.Stream input,long contentLength,string dest,Action<long,long> progress,long expectedSize,string expectedDigest){
   string tmp=dest+".partial";
   try{
    string want=RequireDigest(expectedDigest);
    if(System.IO.File.Exists(tmp))System.IO.File.Delete(tmp);
    long total=0;
    using(var output=System.IO.File.Create(tmp)){
     byte[] buffer=new byte[81920];int read;if(progress!=null)progress(0,contentLength);
     while((read=input.Read(buffer,0,buffer.Length))>0){output.Write(buffer,0,read);total+=read;if(progress!=null)progress(total,contentLength);}
     output.Flush();}
    if(total<=0)throw new UpdateVerificationException("Downloaded file is empty.");
    if(expectedSize>0&&total!=expectedSize)throw new UpdateVerificationException("Downloaded size mismatch: got "+total+", expected "+expectedSize+".");
    string actual;using(var sha=System.Security.Cryptography.SHA256.Create())using(var fs=new System.IO.FileStream(tmp,System.IO.FileMode.Open,System.IO.FileAccess.Read))actual=BitConverter.ToString(sha.ComputeHash(fs)).Replace("-","").ToLowerInvariant();
    if(actual!=want)throw new UpdateVerificationException("Downloaded file hash mismatch.");
    if(System.IO.File.Exists(dest))System.IO.File.Delete(dest);
    System.IO.File.Move(tmp,dest);
    return total;
   }catch{try{if(System.IO.File.Exists(tmp))System.IO.File.Delete(tmp);}catch{}throw;}
  }

}

internal sealed class MenuColors:ProfessionalColorTable {

 readonly Palette p; internal MenuColors(Palette x){p=x;}

 public override Color ToolStripDropDownBackground{get{return p.Surface;}} public override Color MenuStripGradientBegin{get{return p.Surface;}} public override Color MenuStripGradientEnd{get{return p.Surface;}}

 public override Color MenuItemSelected{get{return p.MenuHover;}} public override Color MenuItemSelectedGradientBegin{get{return p.MenuHover;}} public override Color MenuItemSelectedGradientEnd{get{return p.MenuHover;}} public override Color MenuBorder{get{return p.Border;}}

 public override Color ImageMarginGradientBegin{get{return p.Surface;}} public override Color ImageMarginGradientMiddle{get{return p.Surface;}} public override Color ImageMarginGradientEnd{get{return p.Surface;}}

 public override Color CheckBackground{get{return p.MenuHover;}} public override Color CheckSelectedBackground{get{return p.MenuHover;}} public override Color CheckPressedBackground{get{return p.MenuHover;}}

 public override Color SeparatorDark{get{return p.Separator;}} public override Color SeparatorLight{get{return p.Surface;}} public override Color ToolStripGradientBegin{get{return p.Surface;}} public override Color ToolStripGradientMiddle{get{return p.Surface;}} public override Color ToolStripGradientEnd{get{return p.Surface;}}

}

internal sealed class MenuRenderer:ToolStripProfessionalRenderer {

 readonly Palette p; internal MenuRenderer(Palette x):base(new MenuColors(x)){p=x;RoundedEdges=false;}

 protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){using(var b=new SolidBrush(p.Surface))e.Graphics.FillRectangle(b,e.AffectedBounds);}

 protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){Rectangle r=e.AffectedBounds;if(r.Width>1&&r.Height>1)using(var b=new Pen(p.Border))e.Graphics.DrawRectangle(b,r.X,r.Y,r.Width-1,r.Height-1);}

 protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e){using(var b=new SolidBrush(e.Item.Selected?p.MenuHover:p.Surface))e.Graphics.FillRectangle(b,new Rectangle(Point.Empty,e.Item.Size));}

 protected override void OnRenderImageMargin(ToolStripRenderEventArgs e){using(var b=new SolidBrush(p.Surface))e.Graphics.FillRectangle(b,e.AffectedBounds);}

 protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e){e.TextColor=e.Item.Enabled?p.Text:p.Secondary;base.OnRenderItemText(e);}

 protected override void OnRenderArrow(ToolStripArrowRenderEventArgs e){e.ArrowColor=p.Secondary;base.OnRenderArrow(e);}

 protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e){Rectangle r=e.Item.ContentRectangle;int y=r.Top+r.Height/2;using(var b=new Pen(p.Separator))e.Graphics.DrawLine(b,r.Left+8,y,r.Right-8,y);}

}

internal static class Program {

 [DllImport("dwmapi.dll")]static extern int DwmSetWindowAttribute(IntPtr h,int a,ref int v,int s);

 [DllImport("uxtheme.dll",CharSet=CharSet.Unicode)]static extern int SetWindowTheme(IntPtr h,string app,string idList);

 static System.Threading.Mutex singleInstanceMutex;

 [STAThread]static void Main(string[] args){if(args!=null&&args.Length==2&&args[0]==UsbEject.Argument){Environment.Exit(UsbEject.Run(args[1]));return;}bool startMinimized=false;if(args!=null)foreach(string a in args)if(String.Equals(a,"--startup",StringComparison.OrdinalIgnoreCase)||String.Equals(a,"/startup",StringComparison.OrdinalIgnoreCase)||String.Equals(a,"--minimized",StringComparison.OrdinalIgnoreCase))startMinimized=true;try{Application.EnableVisualStyles();Application.SetCompatibleTextRenderingDefault(false);bool createdInstance;singleInstanceMutex=new System.Threading.Mutex(true,"Local\\DiskSwitcher.SingleInstance",out createdInstance);if(!createdInstance){try{singleInstanceMutex.Dispose();}catch(Exception){}try{AppLog.Record("app.second_instance_blocked");}catch{}MessageBox.Show("Disk Switcher zaten çalışıyor. Sistem tepsisini kontrol edin.\n\nDisk Switcher is already running. Check the system tray.","Disk Switcher",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}AppLog.Record("app.entry_point_started",AppLog.Data("Executable",Application.ExecutablePath,"CommandLine",Environment.CommandLine,"StartMinimized",startMinimized,"OS",Environment.OSVersion.ToString(),"Is64BitProcess",Environment.Is64BitProcess,"CurrentCulture",System.Globalization.CultureInfo.CurrentCulture.Name));Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);Application.ThreadException+=delegate(object s,System.Threading.ThreadExceptionEventArgs e){AppLog.Record("ui.thread_exception",AppLog.ExceptionInfo(e.Exception));};AppDomain.CurrentDomain.UnhandledException+=delegate(object s,UnhandledExceptionEventArgs e){var ex=e.ExceptionObject as Exception;AppLog.Record(ex==null?"app.unhandled_domain_exception":"app.domain_exception",AppLog.Data("IsTerminating",e.IsTerminating,"Exception",AppLog.ExceptionInfo(ex??new Exception("IsTerminating="+e.IsTerminating+" "+e.ExceptionObject))));};Application.Run(new MainForm(startMinimized));}catch(Exception ex){AppLog.Record("app.unhandled_exception",AppLog.ExceptionInfo(ex));try{System.IO.File.WriteAllText(System.IO.Path.Combine(System.IO.Path.GetTempPath(),"DiskSwitcher-startup-error.txt"),ex.ToString(),Encoding.UTF8);}catch{}MessageBox.Show("Disk Switcher başlatılamadı. Ayrıntılar günlük dosyasına yazıldı.","Disk Switcher",MessageBoxButtons.OK,MessageBoxIcon.Error);}}

 [DllImport("user32.dll")]static extern bool ReleaseCapture();
 [DllImport("user32.dll")]static extern IntPtr SendMessage(IntPtr hWnd,int msg,IntPtr w,IntPtr l);
 internal static void DragForm(Form f){try{if(f==null||!f.IsHandleCreated)return;ReleaseCapture();SendMessage(f.Handle,0xA1,new IntPtr(0x2),IntPtr.Zero);}catch{}}
 internal static void DarkTitle(Form f,bool dark){if(f==null||!f.IsHandleCreated)return;int v=dark?1:0;try{if(DwmSetWindowAttribute(f.Handle,20,ref v,sizeof(int))!=0)DwmSetWindowAttribute(f.Handle,19,ref v,sizeof(int));int corner=2;DwmSetWindowAttribute(f.Handle,33,ref corner,sizeof(int));}catch{}}

 internal static void ThemeScrollbars(Control c,bool dark){if(c==null||!c.IsHandleCreated)return;try{SetWindowTheme(c.Handle,dark?"DarkMode_Explorer":null,null);}catch{}}

 internal static bool LightTheme(){try{using(RegistryKey k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize")){object v=k==null?null:k.GetValue("AppsUseLightTheme");return v==null||Convert.ToInt32(v)!=0;}}catch{return true;}}

 internal static string RunPS(string script,bool log=true,int timeoutMs=30000){if(script==null)throw new ArgumentNullException("script");string enc=Convert.ToBase64String(Encoding.Unicode.GetBytes(script));string exe=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell\v1.0\powershell.exe");var si=new ProcessStartInfo{FileName=exe,Arguments="-NoLogo -NoProfile -NonInteractive -EncodedCommand "+enc,UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden,RedirectStandardOutput=true,RedirectStandardError=true,StandardOutputEncoding=Encoding.UTF8,StandardErrorEncoding=Encoding.UTF8};DateTime started=DateTime.UtcNow;if(log)AppLog.Record("powershell.query_start",AppLog.Data("Executable",exe,"Script",script,"ScriptCharacters",script.Length,"TimeoutMs",timeoutMs));try{using(Process p=Process.Start(si)){Task<string> o=p.StandardOutput.ReadToEndAsync(),e=p.StandardError.ReadToEndAsync();if(!p.WaitForExit(timeoutMs)){try{Process.Start(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.SystemDirectory,"taskkill.exe"),Arguments="/PID "+p.Id+" /T /F",UseShellExecute=false,CreateNoWindow=true});}catch{try{p.Kill();}catch{}}throw new Exception("Disk query timed out after "+(timeoutMs/1000)+" seconds.");}string output=o.Result,error=e.Result;if(log)AppLog.Record("powershell.query_exit",AppLog.Data("ProcessId",p.Id,"ExitCode",p.ExitCode,"ElapsedMs",(long)(DateTime.UtcNow-started).TotalMilliseconds,"StdoutChars",output.Length,"StderrChars",error.Length,"Stdout",AppLog.Cap(output,800),"Stderr",AppLog.Cap(error,400)));if(p.ExitCode!=0)throw new Exception(String.IsNullOrWhiteSpace(error)?output.Trim():error.Trim());return output.Trim();}}catch(Exception ex){if(log)AppLog.Record("powershell.query_failed",AppLog.Data("ElapsedMs",(long)(DateTime.UtcNow-started).TotalMilliseconds,"Exception",AppLog.ExceptionInfo(ex)));throw;}}

 internal static List<DiskInfo> ReadDisks(){bool ejectedPresent;return ReadDisks(out ejectedPresent);}

 internal static List<DiskInfo> ReadDisks(out bool ejectedPresent){ejectedPresent=false;string raw=RunPS(DiskScripts.List);string[] lines=raw.Split(new char[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);var result=new List<DiskInfo>();if(lines.Length==0)throw new Exception("Disk inventory response was empty.");string json=Encoding.UTF8.GetString(Convert.FromBase64String(lines[lines.Length-1].Trim()));var root=AppLog.Json.DeserializeObject(json) as Dictionary<string,object>;if(root==null)throw new Exception("Disk inventory response was invalid.");if(root.ContainsKey("EjectedPresent"))ejectedPresent=Convert.ToBoolean(root["EjectedPresent"]);object[] rows=root["Disks"] as object[];if(rows==null)throw new Exception("Disk inventory response was invalid.");foreach(object row in rows){try{var d=row as Dictionary<string,object>;if(d==null)continue;var letters=new List<string>();object[] ls=d["Letters"] as object[];if(ls!=null)foreach(object x in ls)if(x!=null)letters.Add(Convert.ToString(x));string bus=Convert.ToString(d["Bus"]);long size=Convert.ToInt64(d["Size"]);long freeSpace=d.ContainsKey("FreeSpace")?Convert.ToInt64(d["FreeSpace"]):0;double readSpeed=d.ContainsKey("ReadSpeed")?Convert.ToDouble(d["ReadSpeed"]):0;double writeSpeed=d.ContainsKey("WriteSpeed")?Convert.ToDouble(d["WriteSpeed"]):0;bool offline=Convert.ToBoolean(d["Offline"]);bool usb=String.Equals(bus,"USB",StringComparison.OrdinalIgnoreCase);bool removable=(d.ContainsKey("Removable")&&Convert.ToBoolean(d["Removable"]))||usb;string uid=Convert.ToString(d["UniqueId"]);if(uid.EndsWith(":MSI",StringComparison.OrdinalIgnoreCase))uid=uid.Substring(0,uid.Length-4);bool dup=false;foreach(DiskInfo x in result)if(x.Number==Convert.ToInt32(d["Number"])){dup=true;break;}if(!dup)result.Add(new DiskInfo{Number=Convert.ToInt32(d["Number"]),Name=Convert.ToString(d["Name"]),Brand=d.ContainsKey("Brand")?Convert.ToString(d["Brand"]):"",UserLabel=d.ContainsKey("UserLabel")?Convert.ToString(d["UserLabel"]):"",PnpId=d.ContainsKey("PnpId")?Convert.ToString(d["PnpId"]):"",Bus=bus,UniqueId=uid,Size=size,FreeSpace=freeSpace,ReadSpeed=readSpeed,WriteSpeed=writeSpeed,Offline=offline,Protected=d.ContainsKey("Protected")&&Convert.ToBoolean(d["Protected"]),IsWindows=d.ContainsKey("IsWindows")&&Convert.ToBoolean(d["IsWindows"]),Removable=removable,Ejected=usb&&(size<=0&&offline||d.ContainsKey("Ejected")&&Convert.ToBoolean(d["Ejected"])),Letters=letters.ToArray()});}catch(Exception rowEx){AppLog.Record("disk.row_parse_failed",AppLog.ExceptionInfo(rowEx));}}result.Sort(delegate(DiskInfo a,DiskInfo b){if(a.IsWindows!=b.IsWindows)return a.IsWindows?-1:1;if(a.Protected!=b.Protected)return a.Protected?-1:1;return a.Number.CompareTo(b.Number);});return result;}

 internal static Process StartElevatedProcess(ProcessStartInfo psi){try{return Process.Start(psi);}catch(System.ComponentModel.Win32Exception we){if(we.NativeErrorCode==1223)throw new Exception("Administrator approval was cancelled.");throw;}} internal static void BringOnline(DiskInfo d){string uid=Convert.ToBase64String(Encoding.UTF8.GetBytes(d.UniqueId??""));string script="$ErrorActionPreference='Stop';$uid=[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('"+uid+"'));if([string]::IsNullOrWhiteSpace($uid)){throw 'Disk identity is unavailable.'};$d=@(Get-Disk -ErrorAction Stop|Where-Object{[string]$_.UniqueId -eq $uid -or [string]$_.UniqueId -eq ($uid+':MSI') -or (([string]$_.UniqueId).Replace(':MSI','') -eq $uid)});if($d.Count -ne 1 -or [long]$d[0].Size -le 0){throw 'Disk identity or capacity is not ready.'};$d=$d[0];if($d.IsBoot -or $d.IsSystem){throw 'System disk is protected.'};if($d.IsOffline){Set-Disk -Number $d.Number -IsOffline $false -ErrorAction Stop|Out-Null}";string exe=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell\v1.0\powershell.exe");string args="-NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(Encoding.Unicode.GetBytes(script));AppLog.Record("removable.set_disk_online_start",AppLog.Data("UniqueId",d.UniqueId,"Command","Get-Disk by unique ID; Set-Disk -IsOffline $false"));using(Process proc=StartElevatedProcess(new ProcessStartInfo{FileName=exe,Arguments=args,UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden})){if(!proc.WaitForExit(120000)){try{proc.Kill();}catch{}throw new Exception("Disk online operation timed out. The elevated operation may still complete; disk state is uncertain.");}AppLog.Record("removable.set_disk_online_exit",AppLog.Data("UniqueId",d.UniqueId,"ExitCode",proc.ExitCode));if(proc.ExitCode!=0)throw new Exception("Windows could not bring the USB disk online (exit code "+proc.ExitCode+").");}}

 internal static void EnableAndRescan(string instanceId){if(String.IsNullOrWhiteSpace(instanceId))throw new Exception("Windows device instance ID is unavailable; reconnect the device and refresh the list.");string encoded=Convert.ToBase64String(Encoding.UTF8.GetBytes(instanceId));string script="$ErrorActionPreference='Stop';$id=[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('"+encoded+"'));$pn=Join-Path $env:windir 'System32\\pnputil.exe';$out=& $pn /restart-device $id 2>&1;$rc=$LASTEXITCODE;Write-Output ($out|Out-String);if($rc -ne 0){throw 'pnputil restart-device failed with exit code '+$rc};$dev=Get-PnpDevice -InstanceId $id -ErrorAction SilentlyContinue;if($dev -and $dev.Status -ne 'OK'){Enable-PnpDevice -InstanceId $id -Confirm:$False -ErrorAction Stop|Out-Null;Start-Sleep -Milliseconds 800;$dev=Get-PnpDevice -InstanceId $id -ErrorAction SilentlyContinue;if(-not $dev -or $dev.Status -ne 'OK'){throw 'Device did not reach OK status after enable.'}};$out2=& $pn /scan-devices 2>&1;$rc2=$LASTEXITCODE;Write-Output ($out2|Out-String);if($rc2 -ne 0){throw 'pnputil scan-devices failed with exit code '+$rc2}";string exe=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell\v1.0\powershell.exe");string args="-NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(Encoding.Unicode.GetBytes(script));AppLog.Record("removable.parent_restart_start",AppLog.Data("InstanceId",instanceId,"Command","pnputil /restart-device <device-instance-id>"));using(Process proc=StartElevatedProcess(new ProcessStartInfo{FileName=exe,Arguments=args,UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden})){if(!proc.WaitForExit(120000)){try{proc.Kill();}catch{}throw new Exception("USB device restart and scan timed out. The elevated operation may still complete; device state is uncertain.");}AppLog.Record("removable.parent_restart_exit",AppLog.Data("InstanceId",instanceId,"ExitCode",proc.ExitCode));if(proc.ExitCode!=0)throw new Exception("Windows could not restart and rescan the USB device (exit code "+proc.ExitCode+").");}}

 internal static void ScanDevices(){using(Process proc=StartElevatedProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.SystemDirectory,"pnputil.exe"),Arguments="/scan-devices",UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden})){if(!proc.WaitForExit(120000)){try{proc.Kill();}catch{}throw new Exception("Device rescan timed out. The elevated operation may still complete.");}AppLog.Record("removable.scan_devices_exit",AppLog.Data("ExitCode",proc.ExitCode));if(proc.ExitCode!=0)throw new Exception("pnputil scan-devices failed with exit code "+proc.ExitCode+".");}}
 internal static void RestartUsbParent(string instanceId){if(String.IsNullOrWhiteSpace(instanceId))throw new Exception("USB device instance ID is unavailable.");string encoded=Convert.ToBase64String(Encoding.UTF8.GetBytes(instanceId));string script="$ErrorActionPreference='Stop';$id=[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('"+encoded+"'));$par=(Get-PnpDeviceProperty -InstanceId $id -KeyName 'DEVPKEY_Device_Parent' -ErrorAction SilentlyContinue).Data;if([string]::IsNullOrWhiteSpace($par)){throw 'USB parent device could not be identified.'};$pdev=Get-PnpDevice -InstanceId $par -ErrorAction SilentlyContinue;if(-not $pdev -or ([string]$pdev.Class -ne 'USB')){throw 'USB parent device is not a USB device.'};$pn=Join-Path $env:windir 'System32\\pnputil.exe';& $pn /restart-device $par;$rc=$LASTEXITCODE;if($rc -ne 0){& $pn /scan-devices|Out-Null;throw 'pnputil restart-device failed with exit code '+$rc}";string exe=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell\v1.0\powershell.exe");string args="-NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(Encoding.Unicode.GetBytes(script));AppLog.Record("removable.parent_fallback_start",AppLog.Data("InstanceId",instanceId,"Command","pnputil /restart-device <usb-parent>"));using(Process proc=StartElevatedProcess(new ProcessStartInfo{FileName=exe,Arguments=args,UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden})){if(!proc.WaitForExit(120000)){try{proc.Kill();}catch{}throw new Exception("USB parent restart timed out. The elevated operation may still complete; device state is uncertain.");}AppLog.Record("removable.parent_fallback_exit",AppLog.Data("ExitCode",proc.ExitCode));if(proc.ExitCode!=0)throw new Exception("USB parent restart failed with exit code "+proc.ExitCode+".");}}

 static Dictionary<string,object> DiskLogData(DiskInfo d){return AppLog.Data("Number",d.Number,"Name",d.Name,"Brand",d.Brand,"Bus",d.Bus,"SizeBytes",d.Size,"UniqueId",d.UniqueId,"Offline",d.Offline,"Removable",d.Removable,"Protected",d.Protected,"DriveLetters",d.Letters);}

 internal static string BuildToggleScript(string data,string fp){

  var ps=new StringBuilder();

  ps.AppendLine("$ErrorActionPreference='Stop'");

  ps.AppendLine("$f=[Text.Encoding]::Unicode.GetString([Convert]::FromBase64String('"+fp+"'))");

  ps.AppendLine("$items=[Text.Encoding]::UTF8.GetString([Convert]::FromBase64String('"+data+"'))|ConvertFrom-Json");

  ps.AppendLine("[IO.File]::WriteAllText($f,'',[Text.Encoding]::UTF8);$blocked=@()");

  ps.AppendLine("try{$root=$env:SystemDrive.TrimEnd(':');$blocked+=@(Get-Partition -DriveLetter $root -ErrorAction Stop|%{[int]$_.DiskNumber})}catch{}");

  ps.AppendLine("try{$files=(Get-ItemProperty 'HKLM:\\SYSTEM\\CurrentControlSet\\Control\\Session Manager\\Memory Management' -ErrorAction Stop).PagingFiles;foreach($x in $files){if(([string]$x)-match '([A-Za-z]):\\\\'){try{$blocked+=@(Get-Partition -DriveLetter $Matches[1] -ErrorAction Stop|%{[int]$_.DiskNumber})}catch{}}}}catch{}");

  ps.AppendLine("foreach($x in $items){$started=[DateTime]::UtcNow;$desired=-not [bool]$x.Offline;$record=[ordered]@{OperationId=[string]$x.OperationId;DiskNumber=[int]$x.Number;Name=[string]$x.Name;UniqueId=[string]$x.UniqueId;SerialNumber='';DevicePath='';DeviceLocation='';SizeBytes=[long]$x.Size;BusType='';PartitionStyle='';IsBoot=$false;IsSystem=$false;IsReadOnly=$false;IsOfflineBefore=[bool]$x.Offline;IsOfflineDesired=$desired;IsOfflineAfter=$null;HealthStatus='';OperationalStatus=@();Outcome='Error';ErrorMessage='';ErrorType='';ErrorId='';ErrorCategory='';ErrorHResult='';ErrorStackTrace='';FinalReadError='';ElapsedMs=0;Attempts=@()}");

  ps.AppendLine("try{$d=Get-Disk -Number ([int]$x.Number) -ErrorAction Stop;$record.BusType=[string]$d.BusType;$record.SerialNumber=[string]$d.SerialNumber;$record.DevicePath=[string]$d.Path;$record.DeviceLocation=[string]$d.Location;$record.PartitionStyle=[string]$d.PartitionStyle;$record.IsBoot=[bool]$d.IsBoot;$record.IsSystem=[bool]$d.IsSystem;$record.IsReadOnly=[bool]$d.IsReadOnly;$record.HealthStatus=[string]$d.HealthStatus;$record.OperationalStatus=@($d.OperationalStatus|%{[string]$_});");

  ps.AppendLine("if(-not ([string]$x.UniqueId)){throw 'Disk identity is unavailable.'};if($d.FriendlyName -ne [string]$x.Name -or [long]$d.Size -ne [long]$x.Size -or ([string]$x.UniqueId -and (([string]$d.UniqueId) -replace ':MSI$','') -ne (([string]$x.UniqueId) -replace ':MSI$',''))){throw 'Disk identity does not match the refreshed inventory.'};if($d.IsBoot -or $d.IsSystem -or ($blocked -contains [int]$d.Number)){throw 'System or paging disk is protected.'};if([bool]$d.IsOffline -ne [bool]$x.Offline){throw 'Disk state changed since the inventory refresh.'};");

  ps.AppendLine("$done=$false;$last=$null;for($attempt=1;$attempt -le 3 -and -not $done;$attempt++){$attemptStarted=[DateTime]::UtcNow;$command='Get-Disk -Number '+[int]$x.Number+'; Set-Disk -Number '+[int]$x.Number+' -IsOffline '+[bool]$desired;$a=[ordered]@{Attempt=$attempt;Command=$command;StartedUtc=$attemptStarted.ToString('o');Result='Error';ExceptionMessage='';ExceptionType='';FullyQualifiedErrorId='';CategoryInfo='';ErrorDetails='';ErrorPosition='';TargetObject='';HResult='';ScriptStackTrace='';ObservedOffline=$null;ElapsedMs=0};try{$current=Get-Disk -Number ([int]$x.Number) -ErrorAction Stop;if($current.FriendlyName -ne [string]$x.Name -or [long]$current.Size -ne [long]$x.Size -or ([string]$x.UniqueId -and (([string]$current.UniqueId) -replace ':MSI$','') -ne (([string]$x.UniqueId) -replace ':MSI$',''))){throw 'Disk identity changed during operation.'};if([bool]$current.IsOffline -eq $desired){$done=$true;$a.Result='AlreadyInDesiredState';$a.ObservedOffline=[bool]$current.IsOffline}else{if($desired){$parts=@(Get-Partition -DiskNumber $current.Number -ErrorAction Stop);if(@($parts|?{$_.IsBoot -or $_.IsSystem}).Count){throw 'System disk is protected.'};$null=Set-Disk -Number $current.Number -IsOffline $true -ErrorAction Stop}else{$null=Set-Disk -Number $current.Number -IsOffline $false -ErrorAction Stop};for($wait=0;$wait -lt 20;$wait++){Start-Sleep -Milliseconds 250;$current=Get-Disk -Number ([int]$x.Number) -ErrorAction Stop;$a.ObservedOffline=[bool]$current.IsOffline;if($current.FriendlyName -ne [string]$x.Name -or [long]$current.Size -ne [long]$x.Size -or ([string]$x.UniqueId -and (([string]$current.UniqueId) -replace ':MSI$','') -ne (([string]$x.UniqueId) -replace ':MSI$',''))){throw 'Disk identity changed during operation.'};if([bool]$current.IsOffline -eq $desired){$done=$true;$a.Result='Success';break}};if(-not $done){throw 'Disk status did not reach the requested state within 5 seconds.'}}}catch{$err=$_;$a.ExceptionMessage=[string]$err.Exception.Message;$a.ExceptionType=[string]$err.Exception.GetType().FullName;$a.FullyQualifiedErrorId=[string]$err.FullyQualifiedErrorId;$a.CategoryInfo=[string]$err.CategoryInfo;$a.ErrorDetails=[string]$err.ErrorDetails.Message;$a.ErrorPosition=[string]$err.InvocationInfo.PositionMessage;$a.TargetObject=[string]$err.TargetObject;$a.HResult=('{0:X8}' -f $err.Exception.HResult);$a.ScriptStackTrace=[string]$err.ScriptStackTrace;$last=$err};$a.ElapsedMs=[long]([DateTime]::UtcNow-$attemptStarted).TotalMilliseconds;$record.Attempts+=@($a);if(-not $done -and $attempt -lt 3 -and ($last -eq $null -or $last.Exception.Message -notmatch '(?i)Not Supported|protected|identity|state changed|desteklenmiyor|korunuyor|kimlik|durumu de')){Start-Sleep -Milliseconds 500}elseif(-not $done -and $last -ne $null -and $last.Exception.Message -match '(?i)Not Supported|protected|identity|state changed|desteklenmiyor|korunuyor|kimlik|durumu de'){break}};");

  ps.AppendLine("if(-not $done){if($last){$record.ErrorMessage=[string]$last.Exception.Message;$record.ErrorType=[string]$last.Exception.GetType().FullName;$record.ErrorId=[string]$last.FullyQualifiedErrorId;$record.ErrorCategory=[string]$last.CategoryInfo;$record.ErrorHResult=('{0:X8}' -f $last.Exception.HResult);$record.ErrorStackTrace=[string]$last.ScriptStackTrace}else{$record.ErrorMessage='Disk did not reach the requested state.'};throw [Exception]::new($record.ErrorMessage)};$record.Outcome='Success'}catch{$err=$_;if(-not $record.ErrorMessage){$record.ErrorMessage=[string]$err.Exception.Message;$record.ErrorType=[string]$err.Exception.GetType().FullName;$record.ErrorId=[string]$err.FullyQualifiedErrorId;$record.ErrorCategory=[string]$err.CategoryInfo;$record.ErrorHResult=('{0:X8}' -f $err.Exception.HResult);$record.ErrorStackTrace=[string]$err.ScriptStackTrace}};");

  ps.AppendLine("try{$final=Get-Disk -Number ([int]$x.Number) -ErrorAction Stop;$record.IsOfflineAfter=[bool]$final.IsOffline;$record.HealthStatus=[string]$final.HealthStatus;$record.OperationalStatus=@($final.OperationalStatus|%{[string]$_});if($record.Outcome -eq 'Success' -and [bool]$final.IsOffline -ne $desired){$record.Outcome='Error';$record.ErrorMessage='Final state verification did not match the requested state.'}}catch{$record.Outcome='Error';$record.FinalReadError=$_.Exception.Message};$record.ElapsedMs=[long]([DateTime]::UtcNow-$started).TotalMilliseconds;try{[IO.File]::AppendAllText($f,(($record|ConvertTo-Json -Compress -Depth 8)+[Environment]::NewLine),[Text.Encoding]::UTF8)}catch{}}");

  return ps.ToString();

 }

 internal static List<string> ToggleMany(List<DiskInfo> targets,string operationId){

   var payload=new List<Dictionary<string,object>>();foreach(var d in targets)payload.Add(new Dictionary<string,object>{{"OperationId",operationId},{"Number",d.Number},{"Name",d.Name??""},{"UniqueId",d.UniqueId??""},{"Size",d.Size},{"Offline",d.Offline}});

   string json=AppLog.Json.Serialize(payload),data=Convert.ToBase64String(Encoding.UTF8.GetBytes(json)),file=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DiskSwitcher","DiskSwitcher-batch-"+Guid.NewGuid().ToString("N")+".jsonl"),fp=Convert.ToBase64String(Encoding.Unicode.GetBytes(System.IO.Path.GetFullPath(file))),script=BuildToggleScript(data,fp),enc=Convert.ToBase64String(Encoding.Unicode.GetBytes(script));

   string exe=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell\v1.0\powershell.exe");AppLog.Record("disk.elevated_process_starting",AppLog.Data("OperationId",operationId,"Executable",exe,"Elevated",true,"TargetCount",targets.Count,"Targets",targets.ConvertAll(delegate(DiskInfo d){return DiskLogData(d);}),"ResultFile",file,"ScriptCharacters",script.Length));DateTime started=DateTime.UtcNow;

   var si=new ProcessStartInfo{FileName=exe,Arguments="-NoLogo -NoProfile -NonInteractive -EncodedCommand "+enc,UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden};
   int timeoutMs=60000+targets.Count*30000;string processError=null;

   try{using(Process proc=Process.Start(si)){AppLog.Record("disk.elevated_process_started",AppLog.Data("OperationId",operationId,"ProcessId",proc.Id));if(!proc.WaitForExit(timeoutMs)){processError="Elevated disk operation timed out after "+(timeoutMs/1000)+" seconds; disks processed so far may already have changed state.";try{proc.Kill();}catch{}}else{AppLog.Record("disk.elevated_process_exited",AppLog.Data("OperationId",operationId,"ExitCode",proc.ExitCode,"ElapsedMs",(long)(DateTime.UtcNow-started).TotalMilliseconds));if(proc.ExitCode!=0)processError="Elevated PowerShell exited with code "+proc.ExitCode+".";}}}

   catch(Exception ex){AppLog.Record("disk.elevated_process_failed",AppLog.Data("OperationId",operationId,"ElapsedMs",(long)(DateTime.UtcNow-started).TotalMilliseconds,"NativeErrorCode",(ex as System.ComponentModel.Win32Exception)==null?0:((System.ComponentModel.Win32Exception)ex).NativeErrorCode,"Exception",AppLog.ExceptionInfo(ex)));if(ex is System.ComponentModel.Win32Exception&&((System.ComponentModel.Win32Exception)ex).NativeErrorCode==1223)throw new Exception("Administrator approval was cancelled.");throw;}

   List<string> lines=null;
   try{if(System.IO.File.Exists(file))lines=new List<string>(System.IO.File.ReadAllLines(file,Encoding.UTF8));}
   catch(Exception ex){AppLog.Record("disk.elevated_result_read_failed",AppLog.Data("OperationId",operationId,"Exception",AppLog.ExceptionInfo(ex)));throw;}
   finally{try{System.IO.File.Delete(file);}catch(Exception ex){AppLog.Record("disk.temporary_result_cleanup_failed",AppLog.Data("OperationId",operationId,"Path",file,"Exception",AppLog.ExceptionInfo(ex)));}}

   if(lines==null||lines.Count==0){if(processError!=null)throw new Exception(processError);throw new Exception("Elevated operation produced no result file.");}
   if(processError!=null)AppLog.Record("disk.elevated_process_partial",AppLog.Data("OperationId",operationId,"Error",processError,"LineCount",lines.Count));
   AppLog.Record("disk.elevated_result_file_read",AppLog.Data("OperationId",operationId,"LineCount",lines.Count));return lines;

  }

 internal static DiskBatchResult ExecuteBatch(List<DiskInfo> targets){var result=new DiskBatchResult();string operationId=Guid.NewGuid().ToString("N");if(targets==null)targets=new List<DiskInfo>();AppLog.Record("disk.batch_started",AppLog.Data("OperationId",operationId,"TargetCount",targets.Count,"Targets",targets.ConvertAll(delegate(DiskInfo d){return DiskLogData(d);})));var outcomes=new Dictionary<int,Dictionary<string,object>>();try{if(targets.Count>0)foreach(string line in ToggleMany(targets,operationId)){try{var record=AppLog.Json.DeserializeObject(line) as Dictionary<string,object>;if(record!=null){int number=Convert.ToInt32(record["DiskNumber"]);outcomes[number]=record;AppLog.Record("disk.powershell_device_result",AppLog.Data("OperationId",operationId,"DiskNumber",number,"Record",record));}else AppLog.Record("disk.powershell_result_unparsed",AppLog.Data("OperationId",operationId,"RawLine",line));}catch(Exception ex){AppLog.Record("disk.powershell_result_parse_failed",AppLog.Data("OperationId",operationId,"RawLine",line,"Exception",AppLog.ExceptionInfo(ex)));}}}catch(Exception ex){result.Error=ex.Message;result.Failed=targets.Count;AppLog.Record("disk.batch_process_failed",AppLog.Data("OperationId",operationId,"Exception",AppLog.ExceptionInfo(ex)));}

  try{result.Disks=ReadDisks();}catch(Exception ex){if(String.IsNullOrEmpty(result.Error))result.Error=ex.Message;foreach(DiskInfo target0 in targets){Dictionary<string,object> rec0;bool ok0=outcomes.TryGetValue(target0.Number,out rec0)&&rec0!=null&&rec0.ContainsKey("Outcome")&&Convert.ToString(rec0["Outcome"])=="Success"&&rec0.ContainsKey("IsOfflineAfter")&&rec0["IsOfflineAfter"]!=null&&Convert.ToBoolean(rec0["IsOfflineAfter"])!=target0.Offline;if(ok0)result.Changed++;else result.Failed++;}AppLog.Record("disk.batch_refresh_failed",AppLog.Data("OperationId",operationId,"Exception",AppLog.ExceptionInfo(ex)));AppLog.Record("disk.batch_completed",AppLog.Data("OperationId",operationId,"Changed",result.Changed,"Failed",result.Failed,"Error",result.Error));return result;}

  foreach(DiskInfo target in targets){Dictionary<string,object> record;outcomes.TryGetValue(target.Number,out record);DiskInfo current=result.Disks.Find(delegate(DiskInfo d){string du=d.UniqueId??"";if(du.EndsWith(":MSI",StringComparison.OrdinalIgnoreCase))du=du.Substring(0,du.Length-4);string tu=target.UniqueId??"";if(tu.EndsWith(":MSI",StringComparison.OrdinalIgnoreCase))tu=tu.Substring(0,tu.Length-4);return d.Number==target.Number&&(tu.Length==0||String.Equals(du,tu,StringComparison.OrdinalIgnoreCase));});string error="";bool verified=record!=null&&record.ContainsKey("Outcome")&&Convert.ToString(record["Outcome"])=="Success"&&current!=null&&current.Offline!=target.Offline;if(record==null)error="No diagnostic result was returned for this disk.";else if(record.ContainsKey("ErrorMessage"))error=Convert.ToString(record["ErrorMessage"]);if(!verified){if(result.Failed<targets.Count)result.Failed++;if(String.IsNullOrEmpty(result.Error)){if(String.IsNullOrEmpty(error))error="Final disk state did not verify.";if(target.Bus=="USB"&&error.IndexOf("Not Supported",StringComparison.OrdinalIgnoreCase)>=0)result.Error="Windows reported Not Supported for this USB device. See the detailed log.";else result.Error=error;}AppLog.Record("disk.toggle_failed",AppLog.Data("OperationId",operationId,"RequestedDisk",DiskLogData(target),"ObservedDisk",current==null?null:DiskLogData(current),"Error",error,"PowerShellRecord",record));}else{result.Changed++;AppLog.Record("disk.toggle_verified",AppLog.Data("OperationId",operationId,"Before",DiskLogData(target),"After",DiskLogData(current),"PowerShellRecord",record));}}

  AppLog.Record("disk.batch_completed",AppLog.Data("OperationId",operationId,"Changed",result.Changed,"Failed",result.Failed,"Error",result.Error));return result;

 }

}

// Removes a USB disk so that Windows can bring it back with a device scan. Runs elevated, in a second copy of this program.
internal static class UsbEject {
 internal const string Argument="--eject-device";
 internal const int Done=0,InUse=10,NotFound=11,Failed=12;
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Locate_DevNodeW(out uint node,string id,uint flags);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Query_And_Remove_SubTreeW(uint node,out int vetoType,StringBuilder vetoName,int length,uint flags);
 [DllImport("cfgmgr32.dll")]static extern int CM_Setup_DevNode(uint node,uint flags);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Get_Parent(out uint parent,uint node,uint flags);
 [DllImport("cfgmgr32.dll",CharSet=CharSet.Unicode)]static extern int CM_Get_Device_IDW(uint node,StringBuilder id,int length,uint flags);

 // pnputil must not be run while something still uses the drive: Windows then refuses the removal but marks the disk as
 // "restart required", and the disk can be neither used nor brought back until it is unplugged. The query below has no such effect.
 internal static int Run(string instanceId){try{
  uint node;if(CM_Locate_DevNodeW(out node,instanceId,0)!=0)return NotFound;
  var clock=Stopwatch.StartNew();
  while(true){
   int vetoType;var vetoName=new StringBuilder(512);
   int result=CM_Query_And_Remove_SubTreeW(node,out vetoType,vetoName,vetoName.Capacity,1);
   if(result==0)break;
   AppLog.Record("removable.eject_query_refused",AppLog.Data("PnpId",instanceId,"Result",result,"VetoType",vetoType,"VetoName",vetoName.ToString(),"ElapsedMs",clock.ElapsedMilliseconds));
   if(result!=23)return Failed;
   if(clock.ElapsedMilliseconds>=20000)return InUse;
   System.Threading.Thread.Sleep(1000);
  }
  using(Process p=Process.Start(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.SystemDirectory,"pnputil.exe"),Arguments="/remove-device \""+instanceId+"\"",UseShellExecute=false,CreateNoWindow=true})){
   bool exited=p.WaitForExit(15000);AppLog.Record("removable.eject_pnputil_exit",AppLog.Data("PnpId",instanceId,"ExitCode",exited?p.ExitCode:-1));
   if(exited&&p.ExitCode==0)return Done;
  }
  CM_Setup_DevNode(node,0);return Failed;
 }catch(Exception ex){AppLog.Record("removable.eject_helper_failed",AppLog.ExceptionInfo(ex));return Failed;}}

 internal static int RunElevated(string instanceId){
  using(Process p=Program.StartElevatedProcess(new ProcessStartInfo{FileName=Application.ExecutablePath,Arguments=Argument+" \""+instanceId+"\"",UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden})){
   if(!p.WaitForExit(60000))throw new Exception("Device removal timed out. The elevated operation may still complete.");
   return p.ExitCode;
  }
 }

 // The disk's parent node is the USB device itself; remembering it lets us tell whether the stick was physically unplugged after the eject.
 internal static string ParentId(string instanceId){try{
  uint node;if(CM_Locate_DevNodeW(out node,instanceId,0)!=0)return "";
  uint parent;if(CM_Get_Parent(out parent,node,0)!=0)return "";
  var id=new StringBuilder(512);
  if(CM_Get_Device_IDW(parent,id,id.Capacity,0)!=0)return "";
  return id.ToString();
 }catch(Exception ex){AppLog.Record("removable.parent_id_failed",AppLog.ExceptionInfo(ex));return "";}}

 internal static bool IsPluggedIn(string instanceId){if(String.IsNullOrEmpty(instanceId))return false;uint node;return CM_Locate_DevNodeW(out node,instanceId,0)==0;}
}

internal static class DiskScripts {

 const string Block=@"

function BlockedDisks {

 $b=@();try{$root=$env:SystemDrive.TrimEnd(':');if($root){$b+=@(Get-Partition -DriveLetter $root -ErrorAction Stop|%{[int]$_.DiskNumber})}}catch{}

 try{$files=(Get-ItemProperty 'HKLM:\SYSTEM\CurrentControlSet\Control\Session Manager\Memory Management' -ErrorAction Stop).PagingFiles;foreach($f in $files){if(([string]$f)-match '([A-Za-z]):\\'){try{$b+=@(Get-Partition -DriveLetter $Matches[1] -ErrorAction Stop|%{[int]$_.DiskNumber})}catch{}}}}catch{}

 return @($b|Sort-Object -Unique)

}

";

 internal const string List=@"

$ErrorActionPreference='Stop';$ProgressPreference='SilentlyContinue';try{

"+Block+@"

 function BrandFromModel([string]$model){

  if($model -match '^(?i)(WDC|Western Digital|WD[0-9])'){return 'Western Digital'}

  elseif($model -match '^(?i)Samsung'){return 'Samsung'}

  elseif($model -match '^(?i)(Seagate|ST[0-9])'){return 'Seagate'}

  elseif($model -match '^(?i)(Toshiba|KIOXIA)'){return 'Toshiba'}

  elseif($model -match '^(?i)(Crucial|Micron)'){return 'Crucial'}

  elseif($model -match '^(?i)Kingston'){return 'Kingston'}

  elseif($model -match '^(?i)Intel'){return 'Intel'}

  elseif($model -match '^(?i)SanDisk'){return 'SanDisk'}

  elseif($model -match '^(?i)(SK hynix|Hynix)'){return 'SK hynix'}

  elseif($model -match '^(?i)(ADATA|XPG)'){return 'ADATA'}

  elseif($model -match '^(?i)Corsair'){return 'Corsair'}

  elseif($model -match '^(?i)(TEAMGROUP|T-FORCE)'){return 'TEAMGROUP'}

  elseif($model -match '^(?i)Lexar'){return 'Lexar'}

  elseif($model -match '^(?i)PNY'){return 'PNY'}

  elseif($model -match '^(?i)Transcend'){return 'Transcend'}

  elseif($model -match '^(?i)Silicon Power'){return 'Silicon Power'}

  elseif($model -match '^(?i)(HGST|Hitachi)'){return 'Hitachi'}

  elseif($model -match '^([A-Za-z][A-Za-z0-9-]+)\s'){return $Matches[1]}

  return ''

 }

 $removable=@{};$pnp=@{};try{foreach($w in @(Get-CimInstance Win32_DiskDrive -ErrorAction Stop)){$removable[[int]$w.Index]=(([string]$w.MediaType -match '(?i)removable') -or (@($w.Capabilities) -contains 7));$pnp[[int]$w.Index]=[string]$w.PNPDeviceID}}catch{}

 $blocked=@(BlockedDisks);$windowsDiskNumber=$null;try{$windowsLetter=$env:SystemDrive.TrimEnd(':');$windowsDiskNumber=Get-Partition -DriveLetter $windowsLetter -ErrorAction Stop|Select-Object -First 1 -ExpandProperty DiskNumber}catch{};

 $readCounters=@{};$writeCounters=@{};function AddCounters($cs){foreach($s in $cs){if($s.InstanceName -match '^(\d+)'){$n=$Matches[1];if(-not $readCounters.ContainsKey($n)){$readCounters[$n]=0.0;$writeCounters[$n]=0.0};if($s.Counter -match 'Yazma|Write'){$writeCounters[$n]+=[double]$s.CookedValue}else{$readCounters[$n]+=[double]$s.CookedValue}}}};try{AddCounters (Get-Counter '\FizikselDisk(*)\Disk Okuma Bayt/sn','\FizikselDisk(*)\Disk Yazma Bayt/sn' -MaxSamples 1 -ErrorAction Stop).CounterSamples}catch{try{AddCounters (Get-Counter '\PhysicalDisk(*)\Disk Read Bytes/sec','\PhysicalDisk(*)\Disk Write Bytes/sec' -MaxSamples 1 -ErrorAction Stop).CounterSamples}catch{}}

 $rows=@();foreach($d in @(Get-Disk|Sort-Object Number)){$parts=@();try{$parts=@(Get-Partition -DiskNumber $d.Number -ErrorAction Stop)}catch{};$partsSystem=@($parts|?{$_.IsBoot -or $_.IsSystem}).Count -gt 0;$isWindows=($null -ne $windowsDiskNumber -and [int]$d.Number -eq [int]$windowsDiskNumber);$protected=($d.IsBoot -or $d.IsSystem -or ($blocked -contains [int]$d.Number) -or $partsSystem);$isRemovable=$false;if($removable.ContainsKey([int]$d.Number)){$isRemovable=[bool]$removable[[int]$d.Number]};$letters=@($parts|?{$_.DriveLetter}|%{([string]$_.DriveLetter).ToUpper()+':'}|Sort-Object -Unique);$labels=@();$freeSpace=0L;foreach($part in $parts){if($part.DriveLetter){try{$vol=Get-Volume -DriveLetter $part.DriveLetter -ErrorAction Stop;if(-not [string]::IsNullOrWhiteSpace([string]$vol.FileSystemLabel)){$labels+=([string]$vol.FileSystemLabel)};$freeSpace+=[long]$vol.SizeRemaining}catch{}}};$labels=@($labels|Select-Object -Unique);$name=[string]$d.FriendlyName;if([string]::IsNullOrWhiteSpace($name)){$name='Disk '+$d.Number};

  $readSpeed=0.0;$writeSpeed=0.0;if($readCounters.ContainsKey($d.Number.ToString())){$readSpeed=$readCounters[$d.Number.ToString()];$writeSpeed=$writeCounters[$d.Number.ToString()];} 

 $rows += [pscustomobject]@{Number=[int]$d.Number;Name=$name;UserLabel=[string]($labels -join ', ');Brand=[string](BrandFromModel $name);UniqueId=[string]$d.UniqueId;PnpId=[string]$pnp[[int]$d.Number];Bus=[string]$d.BusType;Size=[long]$d.Size;FreeSpace=[long]$freeSpace;ReadSpeed=$readSpeed;WriteSpeed=$writeSpeed;Offline=[bool]$d.IsOffline;Protected=[bool]$protected;IsWindows=[bool]$isWindows;Removable=[bool]$isRemovable;Letters=@($letters)}};$ghosts=@();try{$gbase='HKCU:\Software\DiskSwitcher';$grk=Get-Item $gbase -ErrorAction SilentlyContinue;$grecs=@();if($null -ne $grk){foreach($gsk in $grk.GetSubKeyNames()){if($gsk -like 'ShutdownState_*'){$grecs+=Get-ItemProperty ($gbase+'\'+$gsk) -ErrorAction SilentlyContinue}}};if($null -ne $grk -and -not [string]::IsNullOrWhiteSpace([string]$grk.GetValue('EjectedDiskPnpId'))){$grecs+=Get-ItemProperty $gbase};$seen=@($rows|?{$_.Removable}|%{([string]$_.UniqueId -replace ':MSI$','')});$seenNum=@($rows|?{$_.Removable}|%{[int]$_.Number});$seenGh=@();foreach($g in @($grecs|?{[string]::IsNullOrWhiteSpace([string]$_.EjectedDiskId) -eq $false})){[string]$gid=([string]$g.EjectedDiskId -replace ':MSI$','');if($seen -contains $gid){continue};if($seenGh -contains $gid){continue};$seenGh+=@($gid);if($seenNum -contains [int]$g.EjectedDiskNumber){continue};$gletters=@();if(-not [string]::IsNullOrWhiteSpace([string]$g.EjectedDiskLetters)){$gletters=@([string]$g.EjectedDiskLetters -split '[,;]'|%{$_.Trim()}|?{$_})};$ghosts+=[pscustomobject]@{Number=[int]$g.EjectedDiskNumber;Name=[string]$g.EjectedDiskName;UserLabel=[string]$g.EjectedDiskUserLabel;Brand=[string]$g.EjectedDiskBrand;UniqueId=$gid;PnpId=[string]$g.EjectedDiskPnpId;Bus='USB';Size=[long]$g.EjectedDiskSize;FreeSpace=0L;ReadSpeed=0.0;WriteSpeed=0.0;Offline=$true;Protected=$false;IsWindows=$false;Removable=$true;Letters=@();Ejected=$true;Ghost=$true}}}catch{};$rows=@($rows)+@($ghosts);$ejectedPresent=$false;$scan=$false;try{$recs=@();$base='HKCU:\Software\DiskSwitcher';$rk=Get-Item $base -ErrorAction SilentlyContinue;if($null -ne $rk){foreach($sk in $rk.GetSubKeyNames()){if($sk -like 'ShutdownState_*'){$recs+=Get-ItemProperty ($base+'\'+$sk) -ErrorAction SilentlyContinue}}};if($null -ne $rk){if([string]::IsNullOrWhiteSpace([string]$rk.GetValue('EjectedDiskPnpId'))){}else{$recs+=Get-ItemProperty $base}};$recs=@($recs|?{[string]::IsNullOrWhiteSpace([string]$_.EjectedDiskId) -eq $false}|Sort-Object {[string]$_.EjectedDiskId} -Unique);foreach($r in $recs){$ep=[string]$r.EjectedDiskPnpId;if([string]::IsNullOrWhiteSpace($ep)){continue};$pdev=Get-PnpDevice -InstanceId $ep -ErrorAction SilentlyContinue;$present=$false;if($null -ne $pdev -and [bool]$pdev.Present){$present=$true}else{try{$parentId=[string](Get-PnpDeviceProperty -InstanceId $ep -KeyName DEVPKEY_Device_Parent -ErrorAction SilentlyContinue).Data;if(-not [string]::IsNullOrWhiteSpace($parentId)){$pp=Get-PnpDevice -InstanceId $parentId -ErrorAction SilentlyContinue;if($null -ne $pp -and [bool]$pp.Present -and [int]$pp.ConfigManagerErrorCode -eq 47){$present=$true}}}catch{}};if($present){$ejectedPresent=$true;$scan=$true}};}catch{};$json=ConvertTo-Json -InputObject ([pscustomobject]@{Disks=@($rows);EjectedPresent=[bool]$ejectedPresent}) -Compress -Depth 4;[Console]::Out.WriteLine([Convert]::ToBase64String([Text.Encoding]::UTF8.GetBytes($json)))}catch{[Console]::Error.WriteLine($_.Exception.Message);exit 1}

";

}

// Finds the largest files on a disk and shows them in an Explorer search window.
internal sealed class LargestFiles {
 const int Limit=10,Workers=4;
 const uint Hidden=0x2,SystemFile=0x4,Folder=0x10,Reparse=0x400,Offline=0x1000,RecallOnOpen=0x40000,RecallOnData=0x400000,NameSurrogate=0x20000000;
 [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]struct FindData{public uint Attributes;public System.Runtime.InteropServices.ComTypes.FILETIME Created,Accessed,Written;public uint SizeHigh,SizeLow,Tag,Reserved;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=260)]public string Name;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=14)]public string ShortName;}
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern IntPtr FindFirstFileEx(string path,int level,out FindData data,int op,IntPtr filter,int flags);
 [DllImport("kernel32.dll",CharSet=CharSet.Unicode,SetLastError=true)]static extern bool FindNextFile(IntPtr handle,out FindData data);
 [DllImport("kernel32.dll")]static extern bool FindClose(IntPtr handle);

 struct Entry{public long Size;public string Folder;}
 readonly List<string> letters;readonly Stack<string> pending=new Stack<string>();readonly List<Entry> top=new List<Entry>();
 int active;long files;int skipped;long smallest;volatile bool cancelled;bool showHidden,showSystem;
 internal readonly string DiskId;
 internal LargestFiles(List<string> driveLetters,string diskId){letters=driveLetters;DiskId=diskId;}
 internal long FileCount{get{return System.Threading.Interlocked.Read(ref files);}}
 internal int SkippedFolders{get{return skipped;}}
 internal bool Cancelled{get{return cancelled;}}
 internal void Cancel(){cancelled=true;lock(pending)System.Threading.Monitor.PulseAll(pending);}

 internal int Run(string dataFolder,string windowName){
  // Explorer leaves hidden files out of its results unless the user shows them, so they must not take up places in the list.
  try{using(RegistryKey k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Explorer\Advanced"))if(k!=null){showHidden=Convert.ToInt32(k.GetValue("Hidden",2))==1;showSystem=showHidden&&Convert.ToInt32(k.GetValue("ShowSuperHidden",0))==1;}}catch{}
  foreach(string l in letters)pending.Push(l+":\\");
  var tasks=new Task[Workers];for(int i=0;i<Workers;i++)tasks[i]=Task.Factory.StartNew(Work,TaskCreationOptions.LongRunning);
  Task.WaitAll(tasks);
  if(cancelled||top.Count==0)return 0;
  Show(dataFolder,windowName);
  return top.Count;
 }

 void Work(){
  while(true){
   string folder;
   lock(pending){
    while(pending.Count==0&&active>0&&!cancelled)System.Threading.Monitor.Wait(pending);
    if(cancelled||pending.Count==0)return;
    folder=pending.Pop();active++;
   }
   var children=new List<string>();
   try{Scan(folder,children);}
   finally{lock(pending){foreach(string c in children)pending.Push(c);active--;System.Threading.Monitor.PulseAll(pending);}}
  }
 }

 void Scan(string folder,List<string> children){
  FindData d;IntPtr h=FindFirstFileEx(@"\\?\"+folder+"*",1,out d,0,IntPtr.Zero,2);
  if(h==new IntPtr(-1)){if(Marshal.GetLastWin32Error()!=2)System.Threading.Interlocked.Increment(ref skipped);return;}
  long count=0;
  try{do{
   bool hiddenItem=(d.Attributes&Hidden)!=0,systemItem=hiddenItem&&(d.Attributes&SystemFile)!=0;
   if((d.Attributes&Folder)!=0){
    // Junctions and symbolic links would count the same files twice or leave the disk.
    if(d.Name=="."||d.Name==".."||((d.Attributes&Reparse)!=0&&(d.Tag&NameSurrogate)!=0))continue;
    children.Add(folder+d.Name+"\\");continue;
   }
   count++;
   if((d.Attributes&(Offline|RecallOnOpen|RecallOnData))!=0||(hiddenItem&&!showHidden)||(systemItem&&!showSystem))continue;
   long size=((long)d.SizeHigh<<32)|d.SizeLow;
   if(size>System.Threading.Interlocked.Read(ref smallest))Add(size,folder);
  }while(!cancelled&&FindNextFile(h,out d));}finally{FindClose(h);}
  System.Threading.Interlocked.Add(ref files,count);
 }

 void Add(long size,string folder){lock(top){
  int i=top.FindIndex(delegate(Entry e){return e.Size<size;});if(i<0)i=top.Count;
  top.Insert(i,new Entry{Size=size,Folder=folder});
  if(top.Count>Limit)top.RemoveAt(Limit);
  if(top.Count==Limit)System.Threading.Interlocked.Exchange(ref smallest,top[Limit-1].Size);
 }}

 // The search covers only the folders holding the ten files, without subfolders, so Explorer answers at once.
 void Show(string dataFolder,string windowName){
  var folders=new HashSet<string>(StringComparer.OrdinalIgnoreCase);var scope=new StringBuilder();
  foreach(Entry e in top)if(folders.Add(e.Folder))scope.Append("<include path=\"").Append(System.Security.SecurityElement.Escape(e.Folder)).Append("\" nonRecursive=\"true\"/>");
  string xml="<?xml version=\"1.0\"?>\r\n<persistedQuery version=\"1.0\"><query><conditions><condition type=\"leafCondition\" property=\"System.Size\" operator=\"gte\" value=\""+top[top.Count-1].Size+"\"/></conditions><kindList><kind name=\"item\"/></kindList><scope>"+scope+"</scope></query></persistedQuery>";
  Directory.CreateDirectory(dataFolder);string file=System.IO.Path.Combine(dataFolder,windowName+".search-ms");
  File.WriteAllText(file,xml,new UTF8Encoding(false));
  using(Process.Start(new ProcessStartInfo(file){UseShellExecute=true})){}
  var sorter=new System.Threading.Thread(delegate(){try{SortBySize(windowName);}catch(Exception ex){AppLog.Record("disk.largest_files_sort_failed",AppLog.Data("Exception",AppLog.ExceptionInfo(ex)));}});
  sorter.SetApartmentState(System.Threading.ApartmentState.STA);sorter.IsBackground=true;sorter.Start();
 }

 static object Get(object o,string name,params object[] args){return o.GetType().InvokeMember(name,BindingFlags.GetProperty|BindingFlags.InvokeMethod,null,o,args);}
 static void Set(object o,string name,object value){o.GetType().InvokeMember(name,BindingFlags.SetProperty,null,o,new object[]{value});}

 // Explorer ignores a sort order stored in the search file, so it is set on the open window.
 static void SortBySize(string windowName){
  object shell=Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
  for(int attempt=0;attempt<40;attempt++){
   System.Threading.Thread.Sleep(250);bool found=false;object windows=Get(shell,"Windows");int n=Convert.ToInt32(Get(windows,"Count"));
   for(int i=0;i<n;i++){
    try{object w=Get(windows,"Item",i);if(w==null||!String.Equals(Get(w,"LocationName") as string,windowName,StringComparison.Ordinal))continue;
     object view=Get(w,"Document");Set(view,"CurrentViewMode",4);Set(view,"SortColumns","prop:-System.Size;");found=true;
    }catch(Exception){}
   }
   if(found)return;
  }
  AppLog.Record("disk.largest_files_window_not_found");
 }
}

internal sealed class DiskBatchResult { public List<DiskInfo> Disks; public int Changed,Failed; public string Error; }

// One entry per tool. The button row and the Tools menu are both built from this list.
internal sealed class ToolAction {
 internal readonly GlassButton Button=new GlassButton();internal int Width;internal string ButtonTr,ButtonEn,MenuTr,MenuEn,TipTr,TipEn;internal bool StartsGroup,NeedsWindow;internal Action Run;
 internal string ButtonText(string lang){return lang=="en"?ButtonEn:ButtonTr;}
 internal string MenuText(string lang){return lang=="en"?MenuEn:MenuTr;}
 internal string Tip(string lang){return lang=="en"?TipEn:TipTr;}
}

internal sealed class MainForm:Form {

 readonly List<ToolAction> toolActions=new List<ToolAction>();

 // Add new tools here; they appear as a button and in the menu.
 void DefineTools(){
  toolActions.Add(new ToolAction{Width=60,ButtonTr="Ağ",ButtonEn="Network",MenuTr="Ağı sıfırla",MenuEn="Reset network",TipTr="DNS önbelleğini temizler, IP adresini yeniler, Winsock/TCP-IP sıfırlar ve hız testi başlatır.",TipEn="Flushes DNS cache, renews IP, resets Winsock/TCP-IP, and starts a speed test.",Run=RunNetwork});
  toolActions.Add(new ToolAction{Width=64,ButtonTr="Onar",ButtonEn="Repair",MenuTr="Windows'u onar (SFC, DISM)",MenuEn="Repair Windows (SFC, DISM)",TipTr="SFC ve DISM komutlarıyla Windows sistem dosyalarını onarır.",TipEn="Repairs Windows system files using SFC and DISM.",Run=RunRepair});
  toolActions.Add(new ToolAction{Width=78,ButtonTr="DiskMgmt",ButtonEn="DiskMgmt",MenuTr="Disk Yönetimi",MenuEn="Disk Management",TipTr="Windows Disk Yönetimi aracını açar.",TipEn="Opens Windows Disk Management.",Run=RunDiskManagement});
  toolActions.Add(new ToolAction{StartsGroup=true,Width=70,ButtonTr="WinGet",ButtonEn="WinGet",MenuTr="Uygulamaları güncelle (WinGet)",MenuEn="Update apps (WinGet)",TipTr="Bilgisayarınızdaki tüm uygulamaları günceller.",TipEn="Updates all applications on your computer.",Run=RunWinget});
  toolActions.Add(new ToolAction{Width=68,ButtonTr="Chrome",ButtonEn="Chrome",MenuTr="Chrome'u güncelle",MenuEn="Update Chrome",TipTr="Google Chrome güncelleme sayfasını tarayıcıda açar.",TipEn="Opens the Google Chrome update page in your browser.",Run=RunChrome});
  toolActions.Add(new ToolAction{Width=74,ButtonTr="Activate",ButtonEn="Activate",MenuTr="Windows'u etkinleştir (Activate)",MenuEn="Activate Windows",TipTr="Microsoft Activation Scripts (MAS) ile Windows'u kalıcı olarak aktive eder.",TipEn="Activates Windows permanently using Microsoft Activation Scripts (MAS).",Run=RunActivate});
  toolActions.Add(new ToolAction{Width=64,ButtonTr="Driver",ButtonEn="Driver",MenuTr="Sürücüleri güncelle",MenuEn="Update drivers",TipTr="Güncel olmayan aygıt sürücülerini tarar ve günceller.",TipEn="Scans and updates outdated device drivers.",Run=RunDrivers});
  toolActions.Add(new ToolAction{StartsGroup=true,NeedsWindow=true,Width=96,ButtonTr="Güvenli Mod",ButtonEn="Safe Mode",MenuTr="Güvenli Mod'da yeniden başlat",MenuEn="Restart in Safe Mode",TipTr="Bilgisayarı Güvenli Mod ile yeniden başlatır. Normale dönmek için bilgisayarı bir kez daha yeniden başlatın.",TipEn="Restarts the computer into Safe Mode. Restart the computer once more to return to normal.",Run=RunSafeMode});
  toolActions.Add(new ToolAction{NeedsWindow=true,Width=54,ButtonTr="Bios",ButtonEn="Bios",MenuTr="BIOS / UEFI ayarlarına yeniden başlat",MenuEn="Restart to BIOS / UEFI settings",TipTr="Bilgisayarı üretici yazılımı (BIOS/UEFI) ayarlarına yeniden başlatır.",TipEn="Restarts the computer into firmware (BIOS/UEFI) settings.",Run=RunBios});
 }

 bool exitRequested=false,busy=false,light=true,updateChecking=false,autoUpdateEnabled=true,silentUpdateActive=false,shutdownIsSleep=true,pendingDeviceRefresh=false;volatile bool toolRunning=false;string versionUpdatedNotice=null;bool finalMinuteBalloonShown=false;readonly HashSet<string> busyDisks=new HashSet<string>(StringComparer.Ordinal);string language="tr",theme="apple";Point dragPt;bool dragOn=false;readonly NotifyIcon tray=new NotifyIcon();readonly ContextMenuStrip trayMenu=new ContextMenuStrip();readonly FlowLayoutPanel list=new FlowLayoutPanel();readonly Label title=new Label(),subtitle=new Label(),shutdownStatus=new Label();readonly LinkLabel copyright=new LinkLabel();readonly AnimatedLogo logo=new AnimatedLogo();readonly GlassButton gear=new GlassButton(),shutdownStart=new GlassButton(),shutdownCancel=new GlassButton(),minButton=new GlassButton(),closeButton=new GlassButton();readonly PowerModePicker powerMode=new PowerModePicker();readonly DurationPicker shutdownDelay=new DurationPicker();readonly Timer shutdownTimer=new Timer(),shutdownResetTimer=new Timer(),autoRefreshTimer=new Timer();readonly ToolTip tips=new ToolTip();DateTime shutdownAt;const string ShutdownStateKey=@"Software\DiskSwitcher";readonly RefreshButton refresh=new RefreshButton();readonly StatusStrip bar=new StatusStrip();readonly ToolStripStatusLabel status=new ToolStripStatusLabel(),versionStatus=new ToolStripStatusLabel();readonly LoadingBar loadingBar=new LoadingBar();readonly GlassLayoutPanel layout=new GlassLayoutPanel();readonly List<DiskCard> cards=new List<DiskCard>();Label emptyLabel;List<DiskInfo> disks=new List<DiskInfo>();Palette p;readonly Timer spinTimer=new Timer(),speedTimer=new Timer();readonly Timer unplugTimer=new Timer();volatile bool speedSampling=false;volatile int speedFailures=0;

 string T(string tr,string en){return language=="en"?en:tr;}string Folder{get{return System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"DiskSwitcher");}}

 DateTime deviceRefreshStart=DateTime.MinValue;

 void HandleDeviceChange(IntPtr wParam,IntPtr lParam){long wp=wParam.ToInt64();if(wp==0x0007){unplugTimer.Stop();unplugTimer.Start();return;}if(wp!=0x8000&&wp!=0x8004)return;int devType=-1;if(lParam!=IntPtr.Zero){try{DEV_BROADCAST_HDR hdr=(DEV_BROADCAST_HDR)Marshal.PtrToStructure(lParam,typeof(DEV_BROADCAST_HDR));devType=hdr.dbch_devicetype;}catch{devType=-2;}}AppLog.Record("device.event_noted",AppLog.Data("Message",wp.ToString("X"),"DevType",devType.ToString("X")));if((DateTime.UtcNow-deviceRefreshStart).TotalMilliseconds<2500){AppLog.Record("device.refresh_debounced");return;}deviceRefreshStart=DateTime.UtcNow;BeginInvoke((MethodInvoker)delegate{AppLog.Record("device.refresh_triggered");if(busy||busyDisks.Count>0){pendingDeviceRefresh=true;AppLog.Record("device.refresh_deferred_busy");}else RefreshAsync(null);});}
 bool EjectedDeviceUnplugged(){try{using(RegistryKey root=Registry.CurrentUser.OpenSubKey(ShutdownStateKey)){if(root==null)return false;foreach(string name in root.GetSubKeyNames()){if(!name.StartsWith("ShutdownState_"))continue;using(RegistryKey k=root.OpenSubKey(name)){if(k==null)continue;if(k.GetValue("EjectedDiskId")==null)continue;if(!UsbEject.IsPluggedIn(Convert.ToString(k.GetValue("EjectedDiskParentId"))))return true;}}}return false;}catch(Exception ex){AppLog.Record("removable.unplug_check_failed",AppLog.ExceptionInfo(ex));return false;}}
 void EnableDeviceChangeNotifications(){AppLog.Record("device.notify_enabled",AppLog.Data("Mode","volume_autobroadcast","Note","WM_DEVICECHANGE volume events are broadcast to all top-level windows; RegisterDeviceNotification intentionally fails for DBT_DEVTYP_VOLUME"));} // MSDN: function fails if dbch_devicetype is DBT_DEVTYP_VOLUME
 [StructLayout(LayoutKind.Sequential)]struct DEV_BROADCAST_HDR{public int dbch_size;public int dbch_devicetype;public int dbch_reserved;}
 

internal MainForm(bool startMinimized){language=LoadLanguage();theme="apple";autoUpdateEnabled=LoadAutoUpdate();DetectVersionUpdate();FormBorderStyle=FormBorderStyle.None;Text="Disk Switcher";Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);StartPosition=FormStartPosition.CenterScreen;MinimumSize=new Size(640,480);ClientSize=new Size(720,720);Font=new Font("Segoe UI",9.5F);if(startMinimized){WindowState=FormWindowState.Minimized;ShowInTaskbar=false;}tips.AutoPopDelay=12000;tips.InitialDelay=450;tips.ReshowDelay=150;tips.ShowAlways=true;shutdownDelay.SelectedMinutesChanged+=delegate{AppLog.Record("shutdown.duration_selected",AppLog.Data("Minutes",shutdownDelay.SelectedMinutes));if(!shutdownTimer.Enabled&&!shutdownResetTimer.Enabled)shutdownStatus.Text=ReadyStatus();};shutdownResetTimer.Interval=10000;shutdownResetTimer.Tick+=delegate{shutdownResetTimer.Stop();shutdownStatus.Text=ReadyStatus();AppLog.Record("shutdown.cancel_notice_reset",AppLog.Data("Minutes",shutdownDelay.SelectedMinutes));};layout.Dock=DockStyle.Fill;layout.Padding=new Padding(22);layout.ColumnCount=1;layout.RowCount=5;layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,78));layout.RowStyles.Add(new RowStyle(SizeType.Percent,100));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,144));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,12));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,28));layout.RowStyles.Add(new RowStyle(SizeType.Absolute,24));

 var header=new Panel{Dock=DockStyle.Fill,BackColor=Color.Transparent};logo.Size=new Size(58,58);logo.Location=new Point(0,3);logo.BackColor=Color.Transparent;title.AutoSize=true;title.Location=new Point(68,1);title.Font=new Font("Firjar",22F,FontStyle.Bold);title.BackColor=Color.Transparent;subtitle.AutoSize=true;subtitle.Location=new Point(70,42);subtitle.Font=new Font("Segoe UI",9.5F);subtitle.BackColor=Color.Transparent;gear.Text="⚙";gear.Font=new Font("Segoe UI Symbol",14F);gear.Size=new Size(40,40);gear.Anchor=AnchorStyles.Top|AnchorStyles.Right;gear.Radius=20;gear.Click+=delegate{gear.BringToFront();SettingsClick(gear,EventArgs.Empty);};refresh.Size=new Size(40,40);refresh.Anchor=AnchorStyles.Top|AnchorStyles.Right;refresh.Radius=20;refresh.AccessibleName="Refresh";refresh.Click+=delegate{refresh.BringToFront();AppLog.Record("ui.refresh_clicked");RefreshAsync(T("Durum yenilendi.","Status refreshed."));};minButton.Text="—";minButton.Size=new Size(40,40);minButton.Radius=20;minButton.Font=new Font("Segoe UI",11F);minButton.Click+=delegate{AppLog.Record("ui.minimize_clicked");WindowState=FormWindowState.Minimized;};closeButton.Text="✕";closeButton.Size=new Size(40,40);closeButton.Radius=20;closeButton.Font=new Font("Segoe UI",11F);closeButton.Click+=delegate{AppLog.Record("ui.close_to_tray_clicked");OnFormClosing(new FormClosingEventArgs(CloseReason.UserClosing,false));};header.Resize+=delegate{int w=header.ClientSize.Width;closeButton.Location=new Point(w-48,7);minButton.Location=new Point(w-94,7);gear.Location=new Point(w-140,7);refresh.Location=new Point(w-186,7);};header.MouseDown+=CapDown;logo.MouseDown+=CapDown;title.MouseDown+=CapDown;subtitle.MouseDown+=CapDown;header.MouseMove+=CapMove;logo.MouseMove+=CapMove;title.MouseMove+=CapMove;subtitle.MouseMove+=CapMove;header.MouseUp+=CapUp;logo.MouseUp+=CapUp;title.MouseUp+=CapUp;subtitle.MouseUp+=CapUp;header.DoubleClick+=delegate{WindowState=WindowState==FormWindowState.Maximized?FormWindowState.Normal:FormWindowState.Maximized;};header.Controls.Add(logo);header.Controls.Add(title);header.Controls.Add(subtitle);header.Controls.Add(refresh);header.Controls.Add(gear);header.Controls.Add(minButton);header.Controls.Add(closeButton);

 var tools=new Panel{Dock=DockStyle.Fill,BackColor=Color.Transparent};powerMode.Location=new Point(0,46);powerMode.Size=new Size(165,34);powerMode.SelectedModeChanged+=delegate{if(!shutdownTimer.Enabled&&!shutdownResetTimer.Enabled)shutdownStatus.Text=ReadyStatus();};tools.Controls.Add(powerMode);shutdownDelay.SelectedMinutes=15;shutdownDelay.Size=new Size(78,34);shutdownDelay.Location=new Point(175,46);shutdownStart.Size=new Size(88,34);shutdownStart.Location=new Point(263,46);shutdownCancel.Size=new Size(76,34);shutdownCancel.Location=new Point(361,46);shutdownCancel.Enabled=false;shutdownStatus.AutoSize=false;shutdownStatus.Location=new Point(447,46);shutdownStatus.Size=new Size(110,34);shutdownStatus.TextAlign=ContentAlignment.MiddleLeft;shutdownStatus.BackColor=Color.Transparent;shutdownStart.Click+=delegate{StartShutdown();};shutdownCancel.Click+=delegate{CancelShutdown();};tools.Controls.Add(shutdownDelay);tools.Controls.Add(shutdownStart);tools.Controls.Add(shutdownCancel);tools.Controls.Add(shutdownStatus);DefineTools();int toolLeft=0;foreach(ToolAction a in toolActions){ToolAction tool=a;tool.Button.Size=new Size(tool.Width,34);tool.Button.Location=new Point(toolLeft,96);tool.Button.Click+=delegate{tool.Run();};tools.Controls.Add(tool.Button);toolLeft+=tool.Width+5;}shutdownTimer.Interval=1000;shutdownTimer.Tick+=delegate{UpdateShutdownCountdown();};autoRefreshTimer.Interval=600000;autoRefreshTimer.Tick+=delegate{if(!busy&&busyDisks.Count==0)RefreshAsync(null);};autoRefreshTimer.Start();

 loadingBar.Dock=DockStyle.Top;loadingBar.Height=8;list.Dock=DockStyle.Fill;list.AutoScroll=true;list.FlowDirection=FlowDirection.TopDown;list.WrapContents=false;list.Margin=new Padding(0);list.BackColor=Color.Transparent;list.HandleCreated+=delegate{Program.ThemeScrollbars(list,!light);};list.Resize+=delegate{ResizeCards();};bar.Dock=DockStyle.Fill;bar.SizingGrip=false;bar.ShowItemToolTips=true;bar.Items.Add(status);status.Spring=true;status.TextAlign=ContentAlignment.MiddleLeft;versionStatus.Text=AppVersion.Display;versionStatus.ToolTipText="Disk Switcher "+AppVersion.Display+"  ·  github.com/imV8er";Color versionLinkColor=Program.LightTheme()?Color.FromArgb(99,115,134):Color.FromArgb(155,168,184);versionStatus.ForeColor=versionLinkColor;versionStatus.LinkColor=versionLinkColor;versionStatus.ActiveLinkColor=versionLinkColor;versionStatus.VisitedLinkColor=versionLinkColor;versionStatus.IsLink=true;versionStatus.LinkBehavior=LinkBehavior.HoverUnderline;versionStatus.Click+=delegate{OpenLink(GitHubPage);};versionStatus.TextAlign=ContentAlignment.MiddleRight;bar.Items.Add(versionStatus);copyright.Dock=DockStyle.Fill;copyright.TextAlign=ContentAlignment.MiddleRight;copyright.Font=new Font("Firjar",8.5F,FontStyle.Bold);copyright.BackColor=Color.Transparent;copyright.LinkClicked+=delegate{try{Process.Start(new ProcessStartInfo("https://www.instagram.com/gokmenerbas/"){UseShellExecute=true});}catch(Exception ex){SetStatus(ex.Message,true);}};layout.Controls.Add(header,0,0);layout.Controls.Add(list,0,1);layout.Controls.Add(tools,0,2);layout.Controls.Add(loadingBar,0,3);layout.Controls.Add(bar,0,4);layout.Controls.Add(copyright,0,5);Controls.Add(layout);

 spinTimer.Interval=40;spinTimer.Tick+=delegate{refresh.Advance();};speedTimer.Interval=3000;speedTimer.Tick+=delegate{SampleAllSpeeds();};unplugTimer.Interval=1500;unplugTimer.Tick+=delegate{unplugTimer.Stop();bool anyEjected=false;foreach(DiskInfo d in disks)if(d.Ejected){anyEjected=true;break;}if(!anyEjected||!EjectedDeviceUnplugged())return;if(busy||busyDisks.Count>0)pendingDeviceRefresh=true;else RefreshAsync(null);};tray.Icon=Icon;UpdateTrayTip();tray.ContextMenuStrip=trayMenu;tray.Visible=true;tray.MouseClick+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left){AppLog.Record("tray.left_click");ShowMain();}};tray.DoubleClick+=delegate{AppLog.Record("tray.double_click");ShowMain();};trayMenu.Opening+=delegate{AppLog.Record("tray.menu_opened");BuildTray();};FormClosing+=HandleClosing;Shown+=delegate{EnableDeviceChangeNotifications();AppLog.Record("app.started",AppLog.Data("Executable",Application.ExecutablePath,"Version",Application.ProductVersion,"BetaVersion",AppVersion.Current,"StartMinimized",startMinimized,"Language",language,"LightTheme",Program.LightTheme()));RestoreShutdownState();RefreshAsync(StartupStatusText());if(startMinimized)BeginInvoke((MethodInvoker)delegate{Hide();});};ApplyLanguage();ApplyTheme();ScheduleUpdateCheck();}

 string LoadLanguage(){try{string f=System.IO.Path.Combine(Folder,"language.txt");return System.IO.File.Exists(f)&&System.IO.File.ReadAllText(f).Trim()=="en"?"en":"tr";}catch{return "tr";}}

 void SaveLanguage(){try{System.IO.Directory.CreateDirectory(Folder);System.IO.File.WriteAllText(System.IO.Path.Combine(Folder,"language.txt"),language,Encoding.UTF8);}catch{}}

 string ReadyStatus(){string d=DurationPicker.DurationText(shutdownDelay.SelectedMinutes,language);return language=="en"?"Ready · "+d:"Hazır · "+d;}

 string StartupStatusText(){return String.IsNullOrEmpty(versionUpdatedNotice)?T("Hazır.","Ready."):versionUpdatedNotice;}

 void DetectVersionUpdate(){
  try{
   string dir=Folder;if(!System.IO.Directory.Exists(dir))System.IO.Directory.CreateDirectory(dir);
   string marker=System.IO.Path.Combine(dir,"last-run-version.txt");
   string previous=System.IO.File.Exists(marker)?System.IO.File.ReadAllText(marker).Trim():null;
   System.IO.File.WriteAllText(marker,AppVersion.Current);
   if(previous!=null&&previous!=AppVersion.Current&&UpdateChecker.IsNewer(AppVersion.Current,previous)){
    versionUpdatedNotice=T("Sürüm güncellendi: "+AppVersion.Display+" (önceki: v"+previous+")","Version updated: "+AppVersion.Display+" (previous: v"+previous+")");
    AppLog.Record("update.version_change_detected",AppLog.Data("Previous","v"+previous,"Current",AppVersion.Current));
   }
  }catch(Exception ex){AppLog.Record("update.version_change_check_failed",AppLog.ExceptionInfo(ex));}
 }

 void ApplyLanguage(){title.Text="Disk Switcher";subtitle.Text=T("İşletim sistemini kullanmayan diskleri yönetin","Manage disks not in use by the operating system");powerMode.SetLanguage(language);shutdownDelay.SetLanguage(language);copyright.Text="© Gökmen Erbaş";copyright.Links.Clear();copyright.Links.Add(0,copyright.Text.Length,"https://www.instagram.com/gokmenerbas/");shutdownStart.Text=T("Başlat","Start");shutdownDelay.AccessibleName=T("Kapatma süresi","Shutdown delay");shutdownCancel.Text=T("İptal et","Cancel");if(!shutdownTimer.Enabled&&!shutdownResetTimer.Enabled)shutdownStatus.Text=ReadyStatus();gear.AccessibleName=T("Ayarlar","Settings");refresh.AccessibleName=T("Yenile","Refresh");tips.SetToolTip(refresh,T("Disk listesini yeniden tarar ve güncel durumları gösterir.","Scans disks again and displays their current state."));tips.SetToolTip(gear,T("Dil ve tüm diskler için toplu işlemleri açar.","Opens language and all-disk actions."));tips.SetToolTip(minButton,T("Simge durumuna küçültür","Minimizes the window"));tips.SetToolTip(closeButton,T("Pencereyi kapatır; uygulama tepside çalışmaya devam eder.","Closes the window; the app keeps running in the tray"));tips.SetToolTip(shutdownDelay,T("İşlemin kaç dakika sonra başlayacağını seçin.","Choose how many minutes before the action runs."));tips.SetToolTip(shutdownStart,T("Seçilen süre sonunda uyku veya kapatma geri sayımını başlatır.","Starts the sleep or shutdown countdown after the selected delay."));tips.SetToolTip(shutdownCancel,T("Bekleyen zamanlanmış işlemi iptal eder.","Cancels the scheduled action."));foreach(ToolAction a in toolActions){a.Button.Text=a.ButtonText(language);tips.SetToolTip(a.Button,a.Tip(language));}tips.SetToolTip(copyright,"Instagram · @gokmenerbas");RenderCards();}

 void ApplyTheme(){light=Program.LightTheme();p=theme=="apple"?Palette.MakeApple(light):Palette.Make(light);BackColor=p.Background;ForeColor=p.Text;layout.SetPalette(p);title.ForeColor=p.Text;subtitle.ForeColor=p.Secondary;powerMode.SetPalette(p);copyright.LinkColor=p.Accent;copyright.ActiveLinkColor=p.Accent;copyright.VisitedLinkColor=p.Accent;shutdownStatus.ForeColor=p.Secondary;shutdownDelay.SetPalette(p);Program.ThemeScrollbars(list,!light);foreach(GlassButton b in new GlassButton[]{shutdownStart,shutdownCancel,minButton,closeButton})b.SetPalette(p,false);foreach(ToolAction a in toolActions)a.Button.SetPalette(p,false);gear.SetPalette(p,false);refresh.SetPalette(p);loadingBar.SetPalette(p);if(bar.Renderer!=null){try{((IDisposable)bar.Renderer).Dispose();}catch{}}bar.Renderer=new GlassStatusRenderer(p);bar.BackColor=theme=="apple"?Color.Transparent:p.Surface;bar.ForeColor=p.Secondary;versionStatus.ForeColor=p.Secondary;versionStatus.LinkColor=p.Secondary;versionStatus.ActiveLinkColor=p.Secondary;versionStatus.VisitedLinkColor=p.Secondary;foreach(DiskCard c in cards)c.Apply(p,language);StyleMenu(trayMenu);Program.DarkTitle(this,!light);Invalidate(true);}

 protected override void OnHandleCreated(EventArgs e){base.OnHandleCreated(e);Program.DarkTitle(this,!Program.LightTheme());Program.ThemeScrollbars(list,!Program.LightTheme());}

 protected override void OnVisibleChanged(EventArgs e){base.OnVisibleChanged(e);speedFailures=0;speedTimer.Enabled=Visible&&!exitRequested;}

 protected override void WndProc(ref Message m){base.WndProc(ref m);if(m.Msg==0x001A||m.Msg==0x031A){try{BeginInvoke((MethodInvoker)delegate{ApplyTheme();});}catch{}}if(m.Msg==0x0219)HandleDeviceChange(m.WParam,m.LParam);}

 void StyleMenu(ToolStrip menu){if(menu.Renderer!=null){try{((IDisposable)menu.Renderer).Dispose();}catch{}}menu.Renderer=new MenuRenderer(p);menu.BackColor=p.Surface;menu.ForeColor=p.Text;foreach(ToolStripItem i in menu.Items){i.BackColor=p.Surface;i.ForeColor=i.Enabled?p.Text:p.Secondary;ToolStripMenuItem m=i as ToolStripMenuItem;if(m!=null){if(m.Text==T("Hepsini çevrimiçi yap","Bring all online"))m.ToolTipText=T("Kapalı yönetilebilir diskleri sırayla çevrimiçi yapar.","Brings eligible offline disks online one at a time.");else if(m.Text==T("Hepsini çevrimdışı yap","Take all offline"))m.ToolTipText=T("Açık, yönetilebilir diskleri sırayla çevrimdışı yapar.","Takes eligible online disks offline one at a time.");else if(m.Text==T("Durumlarını tersine çevir","Toggle all"))m.ToolTipText=T("Her yönetilebilir diski sırayla mevcut durumunun tersine alır.","Changes each eligible disk to its opposite state, one at a time.");if(m.HasDropDownItems)StyleMenu(m.DropDown);}}}

 void ResizeCards(){int w=Math.Max(360,list.ClientSize.Width-(list.VerticalScroll.Visible?28:8));foreach(DiskCard c in cards)c.Width=w;}

 void SetStatus(string s,bool error){status.Text=s;status.ForeColor=error?p.Danger:p.Secondary;AppLog.Record("ui.status",AppLog.Data("Error",error,"Text",s));}

 void SampleAllSpeeds(){if(speedSampling||exitRequested||busy||cards.Count==0||!Visible||WindowState==FormWindowState.Minimized)return;speedSampling=true;Task.Run(delegate{Dictionary<int,double[]> speeds=null;try{speeds=new Dictionary<int,double[]>();using(var searcher=new System.Management.ManagementObjectSearcher("SELECT Name,DiskReadBytesPersec,DiskWriteBytesPersec FROM Win32_PerfFormattedData_PerfDisk_PhysicalDisk"))using(var rows=searcher.Get())foreach(System.Management.ManagementBaseObject row in rows)using(row){int num;if(int.TryParse(Convert.ToString(row["Name"]).Split(' ')[0],out num))speeds[num]=new double[]{Convert.ToDouble(row["DiskReadBytesPersec"]),Convert.ToDouble(row["DiskWriteBytesPersec"])};}speedFailures=0;}catch(Exception ex){speedFailures++;AppLog.Record("disk.speed_sample_failed",AppLog.Data("ConsecutiveFailures",speedFailures,"Exception",AppLog.ExceptionInfo(ex)));if(speedFailures>=3){try{BeginInvoke((MethodInvoker)delegate{speedFailures=0;speedTimer.Stop();AppLog.Record("disk.speed_sampler_paused",AppLog.Data("Reason","repeated counter failures"));});}catch{}}}finally{speedSampling=false;}Dictionary<int,double[]> snapshot=speeds;if(snapshot!=null)try{BeginInvoke((MethodInvoker)delegate{foreach(DiskCard c in cards){double[] pair;if(snapshot.TryGetValue(c.DiskNumber,out pair))c.UpdateSpeeds(pair[0],pair[1]);}});}catch{}});}

 void Busy(bool value){AppLog.Record("ui.busy_state",AppLog.Data("Busy",value,"CardCount",cards.Count));busy=value;refresh.Spinning=value;if(value){spinTimer.Start();loadingBar.Start();}else{spinTimer.Stop();refresh.Spinning=false;if(busyDisks.Count==0)loadingBar.Finish();if(pendingDeviceRefresh&&busyDisks.Count==0){pendingDeviceRefresh=false;RefreshAsync(null);}}refresh.Enabled=!value;foreach(DiskCard c in cards)c.SetEnabled(!value);}

 bool IsDiskBusy(DiskInfo d){return d!=null&&busyDisks.Contains(d.UniqueId);}

 void SetCardBusy(DiskInfo d,bool value){string key=d==null?null:d.UniqueId;if(key==null)return;if(value&&largestScan!=null&&largestScan.DiskId==key)largestScan.Cancel();if(value)busyDisks.Add(key);else busyDisks.Remove(key);foreach(DiskCard c in cards)if(c.Info!=null&&c.Info.UniqueId==key)c.SetEnabled(!value);if(value){loadingBar.Start();}else if(busyDisks.Count==0&&!busy){loadingBar.Finish();if(pendingDeviceRefresh){pendingDeviceRefresh=false;RefreshAsync(null);}}AppLog.Record("ui.card_busy_state",AppLog.Data("Disk",DiskDetails(d),"Busy",value,"Remaining",busyDisks.Count));}

 string Signature(){var sb=new StringBuilder();foreach(DiskInfo d in disks){sb.Append(d.Number).Append('|').Append(d.UniqueId).Append('|').Append(d.Size).Append('|').Append(d.Offline).Append('|').Append(d.Ejected).Append('|').Append(d.Name).Append('|').Append(d.Brand).Append('|').Append(d.Bus).Append('|').Append(d.FreeSpace).Append('|').Append(d.UserLabel).Append('|').Append(d.PnpId).Append('|').Append(d.Protected).Append('|').Append(d.IsWindows).Append('|').Append(d.Removable).Append('|').Append(d.Letters==null?"":String.Join(",",d.Letters)).Append(';');}return sb.ToString();}
 void RefreshAsync(string success){if(busy){AppLog.Record("disk.refresh_ignored_busy");return;}if(busyDisks.Count>0){AppLog.Record("disk.refresh_ignored_card_busy",AppLog.Data("BusyDisks",busyDisks.Count));return;}AppLog.Record("disk.refresh_started");Busy(true);if(success!=null)SetStatus(T("Diskler taranıyor...","Scanning disks..."),false);DateTime started=DateTime.UtcNow;string lastSignature=Signature();bool ejectedPresent=false;Task.Run<List<DiskInfo>>(delegate{return Program.ReadDisks(out ejectedPresent);}).ContinueWith(delegate(Task<List<DiskInfo>> t){try{BeginInvoke((MethodInvoker)delegate{try{if(t.IsFaulted){Exception ex=t.Exception.Flatten().InnerExceptions[0];AppLog.Record("disk.refresh_failed",AppLog.Data("ElapsedMs",(long)(DateTime.UtcNow-started).TotalMilliseconds,"Exception",AppLog.ExceptionInfo(ex)));SetStatus(T("Disk listesi alınamadı: ","Could not read disks: ")+ex.Message,true);}else{disks=t.Result;MergeEjectedDisk(ejectedPresent);var snapshots=new List<Dictionary<string,object>>();foreach(DiskInfo d in disks)snapshots.Add(DiskDetails(d));AppLog.Record("disk.refresh_completed",AppLog.Data("ElapsedMs",(long)(DateTime.UtcNow-started).TotalMilliseconds,"Count",disks.Count,"Disks",snapshots,"Signature",Signature()));if(Signature()!=lastSignature)RenderCards();else AppLog.Record("disk.refresh_unchanged");if(success!=null)SetStatus(success,false);} }finally{Busy(false);} });}catch(Exception ex){AppLog.Record("disk.refresh_callback_failed",AppLog.ExceptionInfo(ex));}},TaskScheduler.Default);}

 Dictionary<string,object> DiskDetails(DiskInfo d){return AppLog.Data("Number",d.Number,"Name",d.Name,"Brand",d.Brand,"Bus",d.Bus,"SizeBytes",d.Size,"FreeSpace",d.FreeSpace,"ReadSpeed",d.ReadSpeed,"WriteSpeed",d.WriteSpeed,"UsedPercent",d.UsedPercent,"UniqueId",d.UniqueId,"Offline",d.Offline,"Removable",d.Removable,"Protected",d.Protected,"IsWindows",d.IsWindows,"PnpId",d.PnpId,"DriveLetters",d.Letters);}

 LargestFiles largestScan;

 // Scans the disk in the background, then shows the result in an Explorer search window.
 void FindLargestFiles(DiskInfo d){
  if(largestScan!=null){SetStatus(T("Büyük dosya taraması zaten sürüyor.","A large file scan is already running."),false);return;}
  var letters=new List<string>();foreach(string l in d.Letters)if(!String.IsNullOrWhiteSpace(l))letters.Add(l.TrimEnd(':'));
  if(letters.Count==0)return;
  string drives=String.Join(", ",letters.ConvertAll(delegate(string l){return l+":";}).ToArray());
  string windowName=T("En büyük 10 dosya","10 largest files")+" ("+String.Join(" ",letters.ToArray())+")";
  var scan=largestScan=new LargestFiles(letters,d.UniqueId);
  AppLog.Record("disk.largest_files_started",AppLog.Data("Number",d.Number,"Drives",drives));
  SetStatus(T("En büyük dosyalar aranıyor: ","Finding the largest files: ")+drives,false);
  var progress=new Timer();progress.Interval=1000;
  progress.Tick+=delegate{if(!busy&&busyDisks.Count==0&&!scan.Cancelled){status.ForeColor=p.Secondary;status.Text=T("En büyük dosyalar aranıyor: ","Finding the largest files: ")+drives+"  ·  "+scan.FileCount.ToString("N0")+T(" dosya tarandı"," files scanned");}};
  progress.Start();
  DateTime started=DateTime.UtcNow;
  Task.Run<int>(delegate{return scan.Run(Folder,windowName);}).ContinueWith(delegate(Task<int> t){try{BeginInvoke((MethodInvoker)delegate{
   progress.Dispose();largestScan=null;
   if(t.IsFaulted){Exception ex=t.Exception.Flatten().InnerExceptions[0];AppLog.Record("disk.largest_files_failed",AppLog.Data("Exception",AppLog.ExceptionInfo(ex)));SetStatus(T("Büyük dosyalar listelenemedi: ","Could not list the largest files: ")+ex.Message,true);return;}
   AppLog.Record("disk.largest_files_completed",AppLog.Data("ElapsedMs",(long)(DateTime.UtcNow-started).TotalMilliseconds,"Files",scan.FileCount,"SkippedFolders",scan.SkippedFolders,"Listed",t.Result,"Cancelled",scan.Cancelled));
   if(scan.Cancelled)return;
   if(t.Result==0){SetStatus(T("Listelenecek dosya bulunamadı.","No files to list."),false);return;}
   SetStatus(T("En büyük dosyalar Gezgin'de listelendi: ","Largest files listed in Explorer: ")+drives+(scan.SkippedFolders>0?String.Format(T("  ·  {0:N0} klasöre erişilemedi","  ·  {0:N0} folders were not accessible"),scan.SkippedFolders):""),false);
  });}catch(Exception ex){AppLog.Record("disk.largest_files_callback_failed",AppLog.Data("Exception",AppLog.ExceptionInfo(ex)));}});
 }

 void RenderCards(){if(p==null)return;list.SuspendLayout();try{var oldCards=new List<DiskCard>(cards);list.Controls.Clear();cards.Clear();if(emptyLabel!=null){try{emptyLabel.Font.Dispose();}catch{}try{emptyLabel.Dispose();}catch{}emptyLabel=null;}foreach(DiskCard c in oldCards)try{c.Dispose();}catch{}if(disks.Count==0){var empty=emptyLabel=new Label{AutoSize=false,Width=Math.Max(300,list.ClientSize.Width-24),Height=112,TextAlign=ContentAlignment.MiddleCenter,Font=new Font("Segoe UI",11F),Text=T("İşletim sisteminden bağımsız, yönetilebilir disk bulunamadı.","No eligible disks separate from the operating system were found."),ForeColor=p.Secondary};list.Controls.Add(empty);}foreach(DiskInfo d in disks){var c=new DiskCard(d,language,p);c.Width=Math.Max(360,list.ClientSize.Width-28);c.ToggleRequested+=delegate(DiskInfo target){if(target.Removable)ToggleRemovable(target);else ToggleAsync(target);};c.LargestFilesRequested+=FindLargestFiles;c.SetEnabled(!busy&&!IsDiskBusy(d));c.SetToolTip(tips);cards.Add(c);list.Controls.Add(c);}BuildTray();}finally{list.ResumeLayout();}}

 string DiskFailureText(List<DiskInfo> targets,string error){if(error==null)error="Unknown error.";if(error.IndexOf("Not Supported",StringComparison.OrdinalIgnoreCase)>=0){DiskInfo usb=targets.Find(delegate(DiskInfo d){return String.Equals(d.Bus,"USB",StringComparison.OrdinalIgnoreCase);});if(usb!=null)return T("Windows bu USB disk için çevrimdışı durumunu değiştirmeyi desteklemiyor (Not Supported). Ayrıntılar: Ayarlar > Uygulama günlüklerini aç.","Windows reports Not Supported when changing this USB disk's offline state. See Settings > Open application logs.");}return error;}

 void SaveEjectedDisk(DiskInfo d){string key=EjectKeyFor(d);try{using(RegistryKey k=Registry.CurrentUser.CreateSubKey(key)){k.SetValue("EjectedDiskNumber",d.Number);k.SetValue("EjectedDiskName",d.Name??"");k.SetValue("EjectedDiskBrand",d.Brand??"");k.SetValue("EjectedDiskBus",d.Bus??"");k.SetValue("EjectedDiskId",d.UniqueId??"");k.SetValue("EjectedDiskSize",d.Size);k.SetValue("EjectedDiskLetters",d.LetterText??"");k.SetValue("EjectedDiskUserLabel",d.UserLabel??"");k.SetValue("EjectedDiskPnpId",d.PnpId??"");k.SetValue("EjectedDiskParentId",d.ParentId??"");k.SetValue("EjectedDiskSavedUtc",DateTime.UtcNow.ToString("o",System.Globalization.CultureInfo.InvariantCulture));}AppLog.Record("removable.ejected_state_saved",AppLog.Data("Key",key,"Disk",DiskDetails(d)));}catch(Exception ex){AppLog.Record("removable.ejected_state_save_failed",AppLog.Data("Key",key,"Exception",AppLog.ExceptionInfo(ex)));}} string EjectKeyFor(DiskInfo d){string uid=d.UniqueId??"";if(String.IsNullOrEmpty(uid))uid=d.PnpId??("disk"+d.Number);System.Text.StringBuilder sb=new System.Text.StringBuilder();foreach(char ch in uid)sb.Append((ch>='A'&&ch<='Z')||ch>='a'&&ch<='z'||ch>='0'&&ch<='9'?ch:'_');string safe=sb.ToString();string keyHash;using(var sha=System.Security.Cryptography.SHA256.Create())keyHash=BitConverter.ToString(sha.ComputeHash(Encoding.UTF8.GetBytes(uid))).Replace("-","").Substring(0,32);safe=safe.Substring(0,Math.Min(24,safe.Length))+"_"+keyHash;return ShutdownStateKey+"\\"+"ShutdownState_"+safe;} void ClearEjectedDiskFor(string uniqueId){try{using(RegistryKey root=Registry.CurrentUser.OpenSubKey(ShutdownStateKey,true)){if(root==null)return;foreach(string name in root.GetSubKeyNames()){if(!name.StartsWith("ShutdownState_"))continue;using(RegistryKey k=root.OpenSubKey(name,true)){if(k==null)continue;string id=Convert.ToString(k.GetValue("EjectedDiskId",""));if(uniqueId==null||String.Equals(id,uniqueId,StringComparison.OrdinalIgnoreCase)){root.DeleteSubKey(name);AppLog.Record("removable.ejected_state_cleared",AppLog.Data("Key",name,"UniqueId",id));}}}}if(uniqueId==null){using(RegistryKey legacy=Registry.CurrentUser.CreateSubKey(ShutdownStateKey)){foreach(string n in new string[]{"EjectedDiskNumber","EjectedDiskName","EjectedDiskBrand","EjectedDiskBus","EjectedDiskId","EjectedDiskSize","EjectedDiskLetters","EjectedDiskUserLabel","EjectedDiskPnpId","EjectedDiskSavedUtc"})legacy.DeleteValue(n,false);}}}catch(Exception ex){AppLog.Record("removable.ejected_state_clear_failed",AppLog.ExceptionInfo(ex));}} void MergeEjectedDisk(bool ejectedPresent){try{List<Dictionary<string,object>> recs=new List<Dictionary<string,object>>();using(RegistryKey root=Registry.CurrentUser.OpenSubKey(ShutdownStateKey)){if(root!=null){foreach(string name in root.GetSubKeyNames()){if(!name.StartsWith("ShutdownState_"))continue;using(RegistryKey k=root.OpenSubKey(name)){if(k==null||k.GetValue("EjectedDiskId")==null)continue;var rec=new Dictionary<string,object>();foreach(string vn in new string[]{"EjectedDiskNumber","EjectedDiskName","EjectedDiskBrand","EjectedDiskBus","EjectedDiskId","EjectedDiskSize","EjectedDiskLetters","EjectedDiskUserLabel","EjectedDiskPnpId","EjectedDiskParentId","EjectedDiskSavedUtc"})rec[vn]=k.GetValue(vn);rec["__key"]=name;recs.Add(rec);}}}}foreach(Dictionary<string,object> rec in recs){string id=Convert.ToString(rec["EjectedDiskId"]);if(String.IsNullOrEmpty(id))continue;string key=Convert.ToString(rec["__key"]);string idn=id.EndsWith(":MSI",StringComparison.OrdinalIgnoreCase)?id.Substring(0,id.Length-4):id;DiskInfo found=disks.Find(delegate(DiskInfo x){string xu=x.UniqueId;if(xu.EndsWith(":MSI",StringComparison.OrdinalIgnoreCase))xu=xu.Substring(0,xu.Length-4);return String.Equals(xu,idn,StringComparison.OrdinalIgnoreCase);});DateTime saved=DateTime.MinValue;DateTime.TryParse(Convert.ToString(rec["EjectedDiskSavedUtc"]==null?"":Convert.ToString(rec["EjectedDiskSavedUtc"])),System.Globalization.CultureInfo.InvariantCulture,System.Globalization.DateTimeStyles.RoundtripKind,out saved);bool settled=saved==DateTime.MinValue||DateTime.UtcNow-saved>=TimeSpan.FromSeconds(15);bool realOnline=found!=null&&found.Size>0&&!found.Offline&&found.Letters!=null&&found.Letters.Length>0;if((found==null||found.Ejected)&&!UsbEject.IsPluggedIn(Convert.ToString(rec["EjectedDiskParentId"]))){ClearEjectedDiskFor(id);disks.RemoveAll(delegate(DiskInfo x){string xu=x.UniqueId;if(xu.EndsWith(":MSI",StringComparison.OrdinalIgnoreCase))xu=xu.Substring(0,xu.Length-4);return x.Ejected&&String.Equals(xu,idn,StringComparison.OrdinalIgnoreCase);});AppLog.Record("removable.ejected_device_unplugged",AppLog.Data("Key",key,"UniqueId",id));continue;}if(realOnline){if(settled){ClearEjectedDiskFor(id);found.Ejected=false;found.Offline=false;AppLog.Record("removable.ejected_state_cleared",AppLog.Data("Key",key,"UniqueId",id,"Reason","Disk is online with drive letters; eject record was stale"));}else AppLog.Record("removable.eject_settling",AppLog.Data("Key",key,"UniqueId",id,"AgeSeconds",saved==DateTime.MinValue?-1:(int)(DateTime.UtcNow-saved).TotalSeconds));continue;}if(found!=null){if(found.Ejected||found.Size>0)continue;}string pnpId=Convert.ToString(rec["EjectedDiskPnpId"]??"");disks.Add(new DiskInfo{Number=Convert.ToInt32(rec["EjectedDiskNumber"]==null?-1:rec["EjectedDiskNumber"]),Name=Convert.ToString(rec["EjectedDiskName"]??"Removable drive"),Brand=Convert.ToString(rec["EjectedDiskBrand"]??""),UserLabel=Convert.ToString(rec["EjectedDiskUserLabel"]??""),Bus=Convert.ToString(rec["EjectedDiskBus"]??"USB"),UniqueId=id,PnpId=pnpId,Offline=true,Size=Convert.ToInt64(rec["EjectedDiskSize"]==null?0L:rec["EjectedDiskSize"]),Letters=Convert.ToString(rec["EjectedDiskLetters"]??"").Split(new char[]{',',' '},StringSplitOptions.RemoveEmptyEntries),Removable=true,Ejected=true});AppLog.Record("removable.ejected_state_restored",AppLog.Data("Key",key,"UniqueId",id,"Ghost",true));}AppLog.Record("removable.merge_scan_done",AppLog.Data("Records",recs.Count,"EjectedPresent",ejectedPresent));}catch(Exception ex){AppLog.Record("removable.ejected_state_restore_failed",AppLog.ExceptionInfo(ex));}}
 void ToggleRemovable(DiskInfo d){if(busy||IsDiskBusy(d)){AppLog.Record("disk.toggle_ignored_busy",AppLog.Data("Disk",DiskDetails(d),"GlobalBusy",busy,"CardBusy",IsDiskBusy(d)));return;}AppLog.Record("disk.card_toggle_clicked",DiskDetails(d));SetCardBusy(d,true);SetStatus(T("Çıkarılabilir ortam işlemi yapılıyor...","Working on removable device..."),false);Task.Run(delegate{ToggleRemovableSync(d);});}
 void ReEjectCollateral(string restoredUniqueId){try{List<Dictionary<string,object>> recs=new List<Dictionary<string,object>>();using(RegistryKey root=Registry.CurrentUser.OpenSubKey(ShutdownStateKey)){if(root==null)return;foreach(string name in root.GetSubKeyNames()){if(!name.StartsWith("ShutdownState_"))continue;using(RegistryKey k=root.OpenSubKey(name)){if(k==null||k.GetValue("EjectedDiskId")==null)continue;var rec=new Dictionary<string,object>();rec["__key"]=name;rec["id"]=Convert.ToString(k.GetValue("EjectedDiskId"));rec["pnp"]=Convert.ToString(k.GetValue("EjectedDiskPnpId"));recs.Add(rec);}}}foreach(Dictionary<string,object> rec in recs){string id=Convert.ToString(rec["id"]);if(String.IsNullOrEmpty(id))continue;if(String.Equals(id,restoredUniqueId,StringComparison.OrdinalIgnoreCase))continue;string pnp=Convert.ToString(rec["pnp"]);if(String.IsNullOrEmpty(pnp))continue;try{if(UsbEject.RunElevated(pnp)==UsbEject.Done){AppLog.Record("removable.collateral_reejected",AppLog.Data("Id",id,"PnpId",pnp));ClearEjectedDiskFor(id);}}catch(Exception ex){AppLog.Record("removable.collateral_reeject_failed",AppLog.Data("Id",id,"Exception",AppLog.ExceptionInfo(ex)));}}}catch(Exception ex){AppLog.Record("removable.collateral_reeject_scan_failed",AppLog.Data("Exception",AppLog.ExceptionInfo(ex)));}}
 bool ToggleRemovableSync(DiskInfo d){List<DiskInfo> found=null;bool wasEjected=d.Ejected;bool bringOnline=wasEjected||d.Offline;string op=bringOnline?"restore":"eject";AppLog.Record("removable."+op+"_requested",DiskDetails(d));try{if(bringOnline){if(wasEjected){bool scanned=false;for(int sc=0;sc<3;sc++){try{Program.ScanDevices();scanned=true;}catch(Exception se){AppLog.Record("removable.restore_scan_failed",AppLog.Data("Attempt",sc,"Exception",AppLog.ExceptionInfo(se)));}if(sc<2)System.Threading.Thread.Sleep(800);}AppLog.Record("removable.restore_scan_done",AppLog.Data("Scanned",scanned));}found=null;DiskInfo restored=null;for(int attempt=0;attempt<4;attempt++){found=Program.ReadDisks();restored=found.Find(delegate(DiskInfo x){return x.UniqueId==d.UniqueId;});if(restored!=null&&restored.Size>0&&!restored.Ejected)break;if(attempt<3)System.Threading.Thread.Sleep(1000);}AppLog.Record("removable.restore_verification",AppLog.Data("Found",restored!=null&&!restored.Ejected,"SizeBytes",restored==null?0:restored.Size,"Offline",restored==null?true:restored.Offline,"Operational","Get-Disk inventory"));if(restored!=null&&restored.Size>0&&!restored.Ejected&&restored.Offline){Program.BringOnline(restored);found=Program.ReadDisks();restored=found.Find(delegate(DiskInfo x){return x.UniqueId==d.UniqueId;});}if(restored!=null&&restored.Size>0&&!restored.Ejected&&restored.Offline){for(int wv=0;wv<10;wv++){System.Threading.Thread.Sleep(500);found=Program.ReadDisks();restored=found.Find(delegate(DiskInfo x){return x.UniqueId==d.UniqueId;});if(restored!=null&&!restored.Offline)break;}}if(restored==null||restored.Size<=0||restored.Ejected||restored.Offline)throw new Exception(T("Windows diski bulamadı. USB aygıtını çıkarıp yeniden takın.","Windows did not find the disk. Unplug the USB device and plug it in again."));if(wasEjected)ReEjectCollateral(d.UniqueId);}else{string[] rootParts=d.LetterText.Split(new char[]{',',' '},StringSplitOptions.RemoveEmptyEntries);if(rootParts.Length==0)throw new Exception("A drive letter is required for safe eject.");string root=rootParts[0];if(root.Length<2||root[1]!=':')throw new Exception("A drive letter is required for safe eject.");if(String.IsNullOrEmpty(d.PnpId))throw new Exception("Device instance id is required for eject.");AppLog.Record("removable.eject_started",AppLog.Data("Drive",root,"Disk",d.Number,"PnpId",d.PnpId));d.ParentId=UsbEject.ParentId(d.PnpId);int ejectResult=UsbEject.RunElevated(d.PnpId);AppLog.Record("removable.eject_result",AppLog.Data("Drive",root,"Disk",d.Number,"Result",ejectResult));if(ejectResult==UsbEject.InUse)throw new Exception(T("sürücüyü başka bir program kullanıyor (açık dosya veya virüs taraması). Disk çıkarılmadı; biraz sonra yeniden deneyin.","another program is using the drive (an open file or a virus scan). The disk was not removed; try again in a moment."));if(ejectResult!=UsbEject.Done)throw new Exception(T("Windows aygıtı çıkaramadı (kod ","Windows could not remove the device (code ")+ejectResult+").");bool gone=false;for(int wait=0;wait<24;wait++){System.Threading.Thread.Sleep(250);if(!Directory.Exists(root+Path.DirectorySeparatorChar.ToString())){gone=true;break;}}if(!gone){using(Process ps2=Process.Start(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.SystemDirectory,"pnputil.exe"),Arguments="/scan-devices",UseShellExecute=false,CreateNoWindow=true,RedirectStandardOutput=true,RedirectStandardError=true})){ps2.WaitForExit(15000);}for(int wait2=0;wait2<24;wait2++){System.Threading.Thread.Sleep(250);if(!Directory.Exists(root+Path.DirectorySeparatorChar.ToString())){gone=true;break;}}}if(!gone)throw new Exception(T("Aygıt çıkarılamadı; sürücü hâlâ görünüyor.","The device could not be removed; the drive is still visible."));AppLog.Record("removable.eject_confirmed",AppLog.Data("Drive",root,"Disk",d.Number,"Gone",gone));d.Ejected=true;SaveEjectedDisk(d);}if(bringOnline){d.Ejected=false;if(wasEjected)ClearEjectedDiskFor(d.UniqueId);}else{d.Ejected=true;}AppLog.Record("removable."+op+"_completed",AppLog.Data("Disk",DiskDetails(d),"DriveLetters",d.Letters,"ReinsertMayBeRequired",d.Ejected));BeginInvoke((MethodInvoker)delegate{if(exitRequested)return;SetCardBusy(d,false);if(bringOnline&&found!=null)disks=found;RenderCards();SetStatus(d.Ejected?T("Ortam güvenle çıkarıldı. Çevrimiçi yap ile geri getirin.","Device ejected. Use Bring online to restore it."):T("Disk çevrimiçi ve erişilebilir.","Disk is online and available."),false);});return true;}catch(Exception ex){AppLog.Record("removable."+op+"_failed",AppLog.Data("Disk",DiskDetails(d),"Exception",AppLog.ExceptionInfo(ex)));try{BeginInvoke((MethodInvoker)delegate{if(exitRequested)return;SetCardBusy(d,false);SetStatus(T("Çıkarılabilir ortam işlemi başarısız: ","Removable drive action failed: ")+ex.Message,true);});}catch{}return false;}} void ToggleAsync(DiskInfo d){if(busy||IsDiskBusy(d)){AppLog.Record("disk.toggle_ignored_busy",AppLog.Data("Disk",DiskDetails(d),"GlobalBusy",busy,"CardBusy",IsDiskBusy(d)));return;}AppLog.Record("disk.card_toggle_clicked",DiskDetails(d));SetCardBusy(d,true);SetStatus(T("Disk durumu değiştiriliyor...","Changing disk state..."),false);Task.Run<DiskBatchResult>(delegate{return Program.ExecuteBatch(new List<DiskInfo>{d});}).ContinueWith(delegate(Task<DiskBatchResult> t){try{BeginInvoke((MethodInvoker)delegate{if(exitRequested)return;if(t.IsFaulted){Exception ex=t.Exception.Flatten().InnerExceptions[0];AppLog.Record("disk.card_toggle_callback_failed",AppLog.Data("Disk",DiskDetails(d),"Exception",AppLog.ExceptionInfo(ex)));SetStatus(T("İşlem tamamlanamadı: ","Action failed: ")+ex.Message,true);}else{disks=t.Result.Disks??disks;if(t.Result.Failed>0)SetStatus(T("Disk durumu değiştirilemedi: ","Disk state change failed: ")+DiskFailureText(new List<DiskInfo>{d},t.Result.Error),true);else SetStatus(d.Offline?T("Disk çevrimiçi ve erişilebilir.","Disk is online and available."):T("Disk çevrimdışı. Veriler silinmedi.","Disk is offline. Data was not deleted."),false);}SetCardBusy(d,false);RenderCards();});}catch(Exception ex){SetCardBusy(d,false);AppLog.Record("disk.card_toggle_ui_update_failed",AppLog.ExceptionInfo(ex));}},TaskScheduler.Default);}

 void SettingsClick(object s,EventArgs e){AppLog.Record("settings.opened");try{if(!Visible)Show();if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;Activate();gear.BringToFront();BuildTray();trayMenu.Show(gear,new Point(0,gear.Height));}catch(Exception ex){AppLog.Record("settings.menu_failed",AppLog.ExceptionInfo(ex));}}

 ContextMenuStrip NewMenu(){var m=new ContextMenuStrip();StyleMenu(m);return m;}

 void AddLanguages(ToolStripMenuItem parent){var tr=new ToolStripMenuItem("Türkçe"){Checked=language=="tr"};var en=new ToolStripMenuItem("English"){Checked=language=="en"};tr.Click+=delegate{BeginInvoke((MethodInvoker)delegate{ChangeLanguage("tr");});};en.Click+=delegate{BeginInvoke((MethodInvoker)delegate{ChangeLanguage("en");});};parent.DropDownItems.Add(tr);parent.DropDownItems.Add(en);}

 ToolStripMenuItem BatchItem(string tr,string en,int mode){var item=new ToolStripMenuItem(T(tr,en)){Enabled=!busy&&busyDisks.Count==0};item.Click+=delegate{AppLog.Record("disk.batch_menu_clicked",AppLog.Data("Mode",mode,"Label",T(tr,en)));BeginInvoke((MethodInvoker)delegate{RunAllDisks(mode);});};return item;}

 ToolStripMenuItem AllDiskMenu(){var all=new ToolStripMenuItem(T("Tüm diskler","All disks"));all.DropDownItems.Add(BatchItem("Hepsini çevrimiçi yap","Bring all online",0));all.DropDownItems.Add(BatchItem("Hepsini çevrimdışı yap","Take all offline",1));all.DropDownItems.Add(BatchItem("Durumlarını tersine çevir","Toggle all",2));return all;}

 ToolStripMenuItem AuthorMenuItem(){var author=new ToolStripMenuItem("© Gökmen Erbaş"){ToolTipText="Instagram · @gokmenerbas"};author.Click+=delegate{AppLog.Record("action.open_instagram");OpenInstagram();};return author;}

 ToolStripMenuItem CheckUpdatesMenuItem(){var item=new ToolStripMenuItem(T("Güncellemeleri denetle","Check for updates")){ToolTipText=T("GitHub'daki en yeni sürümü denetler.","Checks for the newest version on GitHub.")};item.Click+=delegate{AppLog.Record("update.manual_check_requested");CheckForUpdate(true);};return item;}

 ToolStripMenuItem LogsMenuItem(){var item=new ToolStripMenuItem(T("Uygulama günlüklerini aç","Open application logs")){ToolTipText=T("Ayrıntılı tanılama kayıtlarının bulunduğu klasörü açar.","Opens the folder containing detailed diagnostic logs.")};item.Click+=delegate{AppLog.Record("logs.folder_open_requested",AppLog.Data("Folder",AppLog.FolderPath));try{System.IO.Directory.CreateDirectory(AppLog.FolderPath);Process.Start(new ProcessStartInfo{FileName=AppLog.FolderPath,UseShellExecute=true});}catch(Exception ex){AppLog.Record("logs.folder_open_failed",AppLog.ExceptionInfo(ex));SetStatus(ex.Message,true);}};return item;}

 void OpenInstagram(){try{Process.Start(new ProcessStartInfo("https://www.instagram.com/gokmenerbas/"){UseShellExecute=true});}catch(Exception ex){SetStatus(ex.Message,true);}}

 void ScheduleUpdateCheck(){var t=new Timer{Interval=5000};t.Tick+=delegate{t.Stop();t.Dispose();CheckForUpdate(false);};t.Start();}

 void CheckForUpdate(bool manual){if(exitRequested||updateChecking)return;updateChecking=true;AppLog.Record("update.check_started",AppLog.Data("Current",AppVersion.Current,"Manual",manual));Task.Run<string>(delegate{return UpdateChecker.FetchLatestVersion();}).ContinueWith(delegate(Task<string> t){try{BeginInvoke((MethodInvoker)delegate{updateChecking=false;string latest=t.IsFaulted?null:t.Result;AppLog.Record("update.check_completed",AppLog.Data("Latest",latest,"Current",AppVersion.Current,"Manual",manual,"Error",t.Exception==null?null:t.Exception.Flatten().InnerExceptions[0].Message));if(!String.IsNullOrEmpty(latest)&&UpdateChecker.IsNewer(latest,AppVersion.Current)){if(!manual&&autoUpdateEnabled&&!silentUpdateActive){silentUpdateActive=true;BeginInvoke((MethodInvoker)delegate{StartSilentUpdate(latest);});}else OfferUpdate(latest,UpdateChecker.LatestAssetUrl!=null&&!silentUpdateActive);return;}if(manual){if(String.IsNullOrEmpty(latest))MessageBox.Show(this,T("Sürüm denetimi yapılamadı. İnternet bağlantınızı kontrol edip tekrar deneyin.","The update check failed. Check your internet connection and try again."),"Disk Switcher",MessageBoxButtons.OK,MessageBoxIcon.Warning);else MessageBox.Show(this,T("Disk Switcher "+AppVersion.Display+" en güncel sürümü kullanıyorsunuz.\n\nGitHub'daki en yeni sürüm: v"+latest,"You are using the latest version of Disk Switcher "+AppVersion.Display+".\n\nLatest version on GitHub: v"+latest),"Disk Switcher",MessageBoxButtons.OK,MessageBoxIcon.Information);}});}catch(Exception ex){updateChecking=false;AppLog.Record("update.check_callback_failed",AppLog.ExceptionInfo(ex));}},TaskScheduler.Default);}

 bool LoadAutoUpdate(){try{string f=System.IO.Path.Combine(Folder,"autoUpdate.txt");return !System.IO.File.Exists(f)||System.IO.File.ReadAllText(f).Trim()=="1";}catch{return true;}}
 void SaveAutoUpdate(){try{System.IO.Directory.CreateDirectory(Folder);System.IO.File.WriteAllText(System.IO.Path.Combine(Folder,"autoUpdate.txt"),autoUpdateEnabled?"1":"0",Encoding.UTF8);AppLog.Record("update.auto_update_setting_saved",AppLog.Data("Enabled",autoUpdateEnabled));}catch(Exception ex){AppLog.Record("update.auto_update_setting_save_failed",AppLog.ExceptionInfo(ex));}}
 ToolStripMenuItem AutoUpdateMenuItem(){var item=new ToolStripMenuItem(T("Otomatik güncelleme","Automatic update")){Checked=autoUpdateEnabled,ToolTipText=T("Açıkken yeni sürüm açılışta sessizce indirilip kurulur. Kapatınca yalnızca bildirim gösterilir.","When enabled, a newer version is downloaded and installed silently at startup. When off, only a notification is shown.")};item.Click+=delegate{autoUpdateEnabled=!autoUpdateEnabled;SaveAutoUpdate();AppLog.Record("update.auto_update_toggled",AppLog.Data("Enabled",autoUpdateEnabled));BuildTray();SetStatus(autoUpdateEnabled?T("Otomatik güncelleme açıldı.","Automatic update enabled."):T("Otomatik güncelleme kapatıldı.","Automatic update disabled."),false);};return item;}

 void StartSilentUpdate(string latest){
 SetStatus(T("Yeni sürüm tespit edildi: v"+latest+" — güncelleniyor...","New version detected: v"+latest+" — updating..."),false);
  AppLog.Record("update.silent_update_started",AppLog.Data("Latest",latest,"Current",AppVersion.Current,"Asset",UpdateChecker.LatestAssetName,"AssetSize",UpdateChecker.LatestAssetSize));
  Task.Run(delegate{
   try{
    string assetUrl=UpdateChecker.LatestAssetUrl;string assetName=UpdateChecker.LatestAssetName;long assetSize=UpdateChecker.LatestAssetSize;string assetDigest=UpdateChecker.LatestAssetDigest;
    if(assetUrl==null){AppLog.Record("update.silent_update_no_asset",AppLog.Data("Latest",latest));BeginInvoke((MethodInvoker)delegate{silentUpdateActive=false;OfferUpdate(latest);});return;}
    string dir=System.IO.Path.Combine(Folder,"update");System.IO.Directory.CreateDirectory(dir);
    string staging=System.IO.Path.Combine(dir,"DiskSwitcher-"+latest+".exe.download");
    if(System.IO.File.Exists(staging))System.IO.File.Delete(staging);
   long lastProgressTick=0;long bytes=UpdateChecker.DownloadToFile(assetUrl,staging,delegate(long done,long total){long now=DateTime.UtcNow.Ticks;if(done>0&&total>0&&done<total&&now-lastProgressTick<2500000)return;lastProgressTick=now;string text;if(total>0){int percent=(int)Math.Min(100,done*100/total);text=T("Yeni sürüm indiriliyor: %"+percent+"% (v"+latest+")","Downloading new version: "+percent+"% (v"+latest+")");}else{text=T("Yeni sürüm indiriliyor...","Downloading new version...");}try{BeginInvoke((MethodInvoker)delegate{SetStatus(text,false);});}catch{}} ,assetSize,assetDigest);
    AppLog.Record("update.download_completed",AppLog.Data("Bytes",bytes,"Expected",UpdateChecker.LatestAssetSize,"Staging",staging));
    if(assetSize>0&&bytes!=assetSize){try{System.IO.File.Delete(staging);}catch{}AppLog.Record("update.silent_update_size_mismatch",AppLog.Data("Bytes",bytes,"Expected",assetSize));BeginInvoke((MethodInvoker)delegate{silentUpdateActive=false;SetStatus(T("Otomatik güncelleme başarısız; sürüm sayfası açılıyor.","Automatic update failed; opening the release page."),true);OfferUpdate(latest);});return;}
   BeginInvoke((MethodInvoker)delegate{SetStatus(T("Yeni sürüm indirildi, güncelleniyor...","New version downloaded, updating..."),false);});
    bool installerUpdate=assetName!=null&&assetName.IndexOf("setup",StringComparison.OrdinalIgnoreCase)>=0;
    string selfScript;
    if(installerUpdate){
     string installerPath=System.IO.Path.Combine(dir,"DiskSwitcher-"+latest+"-setup.exe");
     bool staged=false;try{if(System.IO.File.Exists(installerPath))System.IO.File.Delete(installerPath);System.IO.File.Move(staging,installerPath);staged=System.IO.File.Exists(installerPath);}catch(Exception ex){AppLog.Record("update.installer_stage_failed",AppLog.ExceptionInfo(ex));}if(!staged){AppLog.Record("update.installer_stage_failed_final");BeginInvoke((MethodInvoker)delegate{silentUpdateActive=false;SetStatus(T("Otomatik güncelleme başarısız; sürüm sayfası açılıyor.","Automatic update failed; opening the release page."),true);OfferUpdate(latest);});return;}
     selfScript=BuildInstallerUpdateScript(installerPath,UpdateChecker.RequireDigest(assetDigest));
     AppLog.Record("update.installer_update_selected",AppLog.Data("Asset",UpdateChecker.LatestAssetName,"Installer",installerPath));
    AppLog.Record("update.install_mode_selected",AppLog.Data("InstallerUpdate",installerUpdate,"Asset",UpdateChecker.LatestAssetName,"InstallerPath",System.IO.Path.Combine(dir,"DiskSwitcher-"+latest+"-setup.exe")));
    }else{
    string current=Application.ExecutablePath;string currentDir=System.IO.Path.GetDirectoryName(current);string plainExe=System.IO.Path.Combine(currentDir,"DiskSwitcher.exe");string bak=current+".bak";
    try{if(System.IO.File.Exists(current)&&!String.Equals(System.IO.Path.GetFullPath(current),System.IO.Path.GetFullPath(bak),StringComparison.OrdinalIgnoreCase))System.IO.File.Copy(current,bak,true);}catch(Exception ex){AppLog.Record("update.backup_failed",AppLog.ExceptionInfo(ex));}
    UpdateChecker.PendingStagingPath=staging;UpdateChecker.PendingTargetPath=current;UpdateChecker.PendingPlainExePath=plainExe;
    selfScript=BuildSelfUpdateScript(UpdateChecker.RequireDigest(assetDigest));
    }
    string psExe=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),@"WindowsPowerShell"+((char)92)+"v1.0"+((char)92)+"powershell.exe");
    string encoded=Convert.ToBase64String(Encoding.Unicode.GetBytes(selfScript));
   var psi=new ProcessStartInfo(psExe,"-NoLogo -NoProfile -NonInteractive -WindowStyle Hidden -EncodedCommand "+encoded){UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden};
    Process helper=Process.Start(psi);
    AppLog.Record("update.helper_launched",AppLog.Data("HelperPid",helper==null?-1:helper.Id,"ScriptEncodedLength",encoded.Length));
   BeginInvoke((MethodInvoker)delegate{SetStatus(T("Güncelleme tamamlanıyor, uygulama yeniden başlatılacak...","Update finishing, application will restart..."),false);AppLog.Record("update.self_exit_for_update",AppLog.Data("Latest",latest));exitRequested=true;try{tray.Visible=false;}catch{}Close();});
   }catch(Exception ex){
    AppLog.Record("update.silent_update_failed",AppLog.ExceptionInfo(ex));
    silentUpdateActive=false;
    if(ex is UpdateVerificationException)BeginInvoke((MethodInvoker)delegate{AppLog.Record("update.rejected_unverified",AppLog.Data("Latest",latest,"Reason",ex.Message));string text=RejectedUpdateText();SetStatus(text,true);MessageBox.Show(text,"Disk Switcher",MessageBoxButtons.OK,MessageBoxIcon.Warning);});
    else BeginInvoke((MethodInvoker)delegate{SetStatus(T("Otomatik güncelleme başarısız; sürüm sayfası açılıyor.","Automatic update failed; opening the release page."),true);OfferUpdate(latest);});
   }
  });
 }

 string RejectedUpdateText(){return T("Güncelleme doğrulanamadığı için kurulmadı ve indirilen dosya silindi. Mevcut sürümü kullanmaya devam edebilirsiniz.","The update could not be verified, so it was not installed and the downloaded file was removed. You can keep using the current version.");}

 // Holds the file open (others may read, not write, delete or rename) from the hash check until $lock is disposed.
 void AppendVerification(StringBuilder sb,string file,string sha,string app){
  sb.AppendLine("$lock=$null;$verified=$false");
  sb.AppendLine("try{$lock=[IO.File]::Open("+file+",'Open','Read','Read');$hasher=[Security.Cryptography.SHA256]::Create();$verified=(([BitConverter]::ToString($hasher.ComputeHash($lock))) -replace '-','') -eq '"+sha+"'}catch{Log ('verification error: '+$_.Exception.Message)}");
  sb.AppendLine("if(-not $verified){if($lock){$lock.Dispose()};Remove-Item -LiteralPath "+file+" -Force -ErrorAction SilentlyContinue;Log 'update rejected: SHA-256 verification failed';if(Test-Path -LiteralPath "+app+"){Start-Process -FilePath "+app+" -ArgumentList '--startup'};Add-Type -AssemblyName System.Windows.Forms;[void][Windows.Forms.MessageBox]::Show('"+RejectedUpdateText().Replace("'","''")+"','Disk Switcher');exit 0}");
 }

 string BuildSelfUpdateScript(string sha){
   string staging=UpdateChecker.PendingStagingPath;string current=UpdateChecker.PendingTargetPath;string plainExe=UpdateChecker.PendingPlainExePath;
   string bak=current+".bak";string logPath=System.IO.Path.Combine(Folder,"update-helper.log");
   StringBuilder sb=new StringBuilder();
   sb.AppendLine("$ErrorActionPreference='Stop'");
   sb.AppendLine("function Log($m){try{Add-Content -LiteralPath $log -Value ((Get-Date -Format o)+' '+$m) -Encoding UTF8}catch{}}");
   sb.AppendLine("$oldpid="+AppLog.Pid);
   sb.AppendLine("$src='"+staging.Replace("'","''")+"'");
   sb.AppendLine("$dst1='"+current.Replace("'","''")+"'");
   sb.AppendLine("$dst2='"+plainExe.Replace("'","''")+"'");
   sb.AppendLine("$bak='"+bak.Replace("'","''")+"'");
   sb.AppendLine("$log='"+logPath.Replace("'","''")+"'");
   sb.AppendLine("Log 'self-update helper started'");
   sb.AppendLine("$exited=$false;for($i=0;$i -lt 120;$i++){$proc=Get-Process -Id $oldpid -ErrorAction SilentlyContinue;if(-not $proc){$exited=$true;break}Start-Sleep -Milliseconds 500}");
   sb.AppendLine("Start-Sleep -Milliseconds 700");
   sb.AppendLine("if(-not $exited){Log 'old process still running; keeping existing executable';if(Test-Path -LiteralPath $dst1){Start-Process -FilePath $dst1 -ArgumentList '--startup'};exit 0}");
   AppendVerification(sb,"$src",sha,"$dst1");
   sb.AppendLine("try{Copy-Item -LiteralPath $src -Destination $dst1 -Force;if((Test-Path -LiteralPath $dst2) -and ($dst2 -ne $dst1)){Copy-Item -LiteralPath $src -Destination $dst2 -Force};Log 'copy ok'}catch{Log ('copy failed: '+$_.Exception.Message);try{if(Test-Path -LiteralPath $bak){Copy-Item -LiteralPath $bak -Destination $dst1 -Force;Log 'rollback from backup ok'}}catch{Log ('rollback failed: '+$_.Exception.Message)}}");
   sb.AppendLine("$lock.Dispose()");
   sb.AppendLine("if(Test-Path -LiteralPath $dst1){Start-Process -FilePath $dst1 -ArgumentList '--startup'}");
   return sb.ToString();
  }

 string BuildInstallerUpdateScript(string installer,string sha){
   StringBuilder sb=new StringBuilder();
   string fallbackApp=Application.ExecutablePath;
   string logPath=System.IO.Path.Combine(Folder,"update-helper.log");
   sb.AppendLine("$ErrorActionPreference='Stop'");
   sb.AppendLine("function Log($m){try{Add-Content -LiteralPath $log -Value ((Get-Date -Format o)+' '+$m) -Encoding UTF8}catch{}}");
   sb.AppendLine("$oldpid="+AppLog.Pid);
   sb.AppendLine("$installer='"+installer.Replace("'","''")+"'");
   sb.AppendLine("$fallbackApp='"+fallbackApp.Replace("'","''")+"'");
   sb.AppendLine("$log='"+logPath.Replace("'","''")+"'");
   sb.AppendLine("$app=$fallbackApp");
   sb.AppendLine("Log 'installer-update helper started'");
   sb.AppendLine("$exited=$false;for($i=0;$i -lt 120;$i++){$proc=Get-Process -Id $oldpid -ErrorAction SilentlyContinue;if(-not $proc){$exited=$true;break}Start-Sleep -Milliseconds 500}");
   sb.AppendLine("Start-Sleep -Milliseconds 700");
   sb.AppendLine("if(-not $exited){Log 'old process still running; keeping existing executable';if(Test-Path -LiteralPath $app){Start-Process -FilePath $app -ArgumentList '--startup'};exit 0}");
   sb.AppendLine("try{$u=Get-ItemProperty 'HKCU:\\Software\\Microsoft\\Windows\\CurrentVersion\\Uninstall\\{3E7B5372-6638-481F-A110-89E65D3D517E}_is1' -ErrorAction SilentlyContinue;if($u -and $u.InstallLocation){$cand=Join-Path ([string]$u.InstallLocation) 'DiskSwitcher.exe';if(Test-Path -LiteralPath $cand){$app=$cand}}}catch{}");
   sb.AppendLine("if(-not (Test-Path -LiteralPath $installer)){Log 'installer file missing';if(Test-Path -LiteralPath $app){Start-Process -FilePath $app -ArgumentList '--startup'};exit 0}");
   AppendVerification(sb,"$installer",sha,"$app");
   sb.AppendLine("try{$p=Start-Process -FilePath $installer -ArgumentList '/VERYSILENT','/SP-','/NORESTART' -Wait -PassThru;Log ('installer exit code: '+$p.ExitCode)}catch{Log ('installer failed: '+$_.Exception.Message)}");
   sb.AppendLine("$lock.Dispose()");
   sb.AppendLine("if(Test-Path -LiteralPath $app){Start-Process -FilePath $app -ArgumentList '--startup'}");
   return sb.ToString();
  }

 void OfferUpdate(string latest){OfferUpdate(latest,false);}

 void OfferUpdate(string latest,bool canInstall){AppLog.Record("update.offer_shown",AppLog.Data("Latest",latest,"Current",AppVersion.Current));

 using(var dlg=new Form()){

  dlg.Text=T("Güncelleme mevcut","Update available");dlg.FormBorderStyle=FormBorderStyle.FixedDialog;dlg.StartPosition=FormStartPosition.CenterScreen;dlg.MaximizeBox=false;dlg.MinimizeBox=false;dlg.ShowInTaskbar=false;dlg.ClientSize=new Size(470,200);dlg.Font=Font;dlg.BackColor=p.Background;dlg.ForeColor=p.Text;dlg.HandleCreated+=delegate{Program.DarkTitle(dlg,!light);};

  var msg=new Label{AutoSize=false,Location=new Point(22,18),Size=new Size(426,96),ForeColor=p.Text,BackColor=Color.Transparent,Text=T("Disk Switcher "+AppVersion.Display+" kullanıyorsunuz.\nGitHub'da daha yeni bir sürüm yayınlandı: v"+latest+".\n\n","You are running Disk Switcher "+AppVersion.Display+".\nA newer version has been published on GitHub: v"+latest+".\n\n")+(canInstall?T("Şimdi güncellensin mi? Uygulama yeniden başlatılır.","Update now? The application will restart."):T("Sürüm sayfası açılsın mı?","Open the release page?"))};

  var btnClose=new GlassButton{Text=T("Kapat","Close"),DialogResult=DialogResult.Cancel,Size=new Size(110,34),Location=new Point(338,144),Radius=10};btnClose.SetPalette(p,false);

  var btnOpen=new GlassButton{Text=canInstall?T("Güncelle","Update"):T("Sürümü aç","Open release page"),DialogResult=DialogResult.OK,Size=new Size(180,34),Location=new Point(136,144),Font=new Font(Font,FontStyle.Bold),Radius=10};btnOpen.SetPalette(p,true);

  dlg.Controls.Add(msg);dlg.Controls.Add(btnOpen);dlg.Controls.Add(btnClose);dlg.AcceptButton=btnOpen;dlg.CancelButton=btnClose;

  if(dlg.ShowDialog(this)==DialogResult.OK){if(canInstall){if(!silentUpdateActive){silentUpdateActive=true;StartSilentUpdate(latest);}return;}AppLog.Record("update.release_page_opened",AppLog.Data("Latest",latest));try{Process.Start(new ProcessStartInfo("https://github.com/imV8er/"+UpdateChecker.ActiveRepo+"/releases/latest"){UseShellExecute=true});}catch(Exception ex){AppLog.Record("update.release_page_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Tarayıcı açılamadı: ","Could not open the browser: ")+ex.Message,true);}}

 }

}

 

 void ChangeLanguage(string value){AppLog.Record("settings.language_changed",AppLog.Data("Previous",language,"Selected",value));language=value;SaveLanguage();ApplyLanguage();SetStatus(value=="tr"?T("Dil Türkçe olarak ayarlandı.","Language set to Turkish."):T("Dil İngilizce olarak ayarlandı.","Language set to English."),false);BuildTray();}

 

void DoShutdownAction(bool sleep,int minutes){powerMode.IsSleep=sleep;shutdownDelay.SelectedMinutes=minutes;StartShutdown();}

ContextMenuStrip BuildDurationMenu(bool sleep){var m=NewMenu();foreach(int minutes in new int[]{1,5,15,30,60,120,240,480,720,1440}){int value=minutes;ToolStripMenuItem it=new ToolStripMenuItem(DurationPicker.DurationText(value,language));it.Click+=new EventHandler((o,e2)=>DoShutdownAction(sleep,value));m.Items.Add(it);}StyleMenu(m);return m;}

void BuildTray(){StyleMenu(trayMenu);var oldItems=new List<ToolStripItem>();foreach(ToolStripItem oldItem in trayMenu.Items)oldItems.Add(oldItem);foreach(ToolStripItem oldItem in oldItems)oldItem.Dispose();trayMenu.Items.Clear();
 trayMenu.Items.Add(new ToolStripMenuItem("Disk Switcher · "+AppVersion.Display){Enabled=false});trayMenu.Items.Add(new ToolStripSeparator());
 if(disks.Count==0)trayMenu.Items.Add(new ToolStripMenuItem(T("Yönetilebilir disk yok","No manageable disks")){Enabled=false});
 foreach(DiskInfo d in disks)trayMenu.Items.Add(DiskMenuItem(d));
 trayMenu.Items.Add(AllDiskMenu());
 var refreshItem=new ToolStripMenuItem(T("Diskleri yenile","Refresh disks")){Enabled=!busy};refreshItem.Click+=delegate{AppLog.Record("tray.refresh_clicked");RefreshAsync(T("Durum yenilendi.","Status refreshed."));};trayMenu.Items.Add(refreshItem);
 trayMenu.Items.Add(new ToolStripSeparator());
 trayMenu.Items.Add(ToolsMenu());
 trayMenu.Items.Add(new ToolStripMenuItem(T("Otomatik uyku","Automatic sleep")){DropDown=BuildDurationMenu(true),Enabled=!shutdownTimer.Enabled});
 trayMenu.Items.Add(new ToolStripMenuItem(T("Otomatik kapatma","Automatic shutdown")){DropDown=BuildDurationMenu(false),Enabled=!shutdownTimer.Enabled});
 if(shutdownTimer.Enabled){var cancelItem=new ToolStripMenuItem(T("Geri sayımı iptal et","Cancel the countdown"));cancelItem.Click+=delegate{CancelShutdown();};trayMenu.Items.Add(cancelItem);}
 trayMenu.Items.Add(new ToolStripSeparator());
 var settings=new ToolStripMenuItem(T("Ayarlar","Settings"));var lang=new ToolStripMenuItem(T("Dil","Language"));AddLanguages(lang);
 settings.DropDownItems.Add(lang);settings.DropDownItems.Add(AutoUpdateMenuItem());settings.DropDownItems.Add(CheckUpdatesMenuItem());settings.DropDownItems.Add(new ToolStripSeparator());settings.DropDownItems.Add(LogsMenuItem());
 var github=new ToolStripMenuItem(T("GitHub sayfası","GitHub page")){ToolTipText="github.com/imV8er"};github.Click+=delegate{OpenLink(GitHubPage);};settings.DropDownItems.Add(github);settings.DropDownItems.Add(AuthorMenuItem());
 trayMenu.Items.Add(settings);
 var exit=new ToolStripMenuItem(T("Çıkış","Exit")){Enabled=true};exit.Click+=delegate{AppLog.Record("app.exit_requested");if(shutdownTimer.Enabled){if(MessageBox.Show(T("Geri sayım devam ediyor. Çıkarsanız iptal edilir. Çıkılsın mı?","A countdown is running. Exiting cancels it. Exit?"),"Disk Switcher",MessageBoxButtons.YesNo,MessageBoxIcon.Question)!=DialogResult.Yes)return;CancelShutdown();}exitRequested=true;tray.Visible=false;Close();};trayMenu.Items.Add(exit);StyleMenu(trayMenu);}

 ToolStripMenuItem ToolsMenu(){var menu=new ToolStripMenuItem(T("Araçlar","Tools"));foreach(ToolAction a in toolActions){ToolAction tool=a;if(tool.StartsGroup)menu.DropDownItems.Add(new ToolStripSeparator());var item=new ToolStripMenuItem(tool.MenuText(language)){ToolTipText=tool.Tip(language)};item.Click+=delegate{if(tool.NeedsWindow)ShowMain();tool.Run();};menu.DropDownItems.Add(item);}return menu;}

 ToolStripMenuItem DiskMenuItem(DiskInfo d){
  bool closed=d.Offline||d.Ejected;string title=String.IsNullOrWhiteSpace(d.UserLabel)?d.Name:d.UserLabel;if(!closed&&!String.IsNullOrEmpty(d.LetterText))title=d.LetterText+"  "+title;if(closed)title+="  ·  "+T("Çevrimdışı","Offline");
  var menu=new ToolStripMenuItem(title);
  if(!d.Protected){var toggle=new ToolStripMenuItem(closed?T("Çevrimiçi yap","Bring online"):d.Removable?T("Çıkar","Eject"):T("Çevrimdışı yap","Take offline")){Enabled=!busy&&!IsDiskBusy(d)};toggle.Click+=delegate{AppLog.Record("tray.disk_toggle_clicked",DiskDetails(d));if(d.Removable)ToggleRemovable(d);else ToggleAsync(d);};menu.DropDownItems.Add(toggle);}
  if(!closed){if(menu.HasDropDownItems)menu.DropDownItems.Add(new ToolStripSeparator());
   new DiskActions(d,language,p,delegate{ShowMain();return this;},delegate{ShowMain();FindLargestFiles(d);},delegate{BeginInvoke((MethodInvoker)RenderCards);}).AddTo(menu.DropDownItems);}
  return menu;
 }


 void StartShutdown(){if(shutdownTimer.Enabled){AppLog.Record("shutdown.duplicate_start_prevented",AppLog.Data("ScheduledAtLocal",shutdownAt.ToString("o")));return;}if(!powerMode.IsSleep){RestoreShutdownState();if(shutdownTimer.Enabled){AppLog.Record("shutdown.existing_schedule_reused",AppLog.Data("ScheduledAtLocal",shutdownAt.ToString("o")));return;}}shutdownResetTimer.Stop();int minutes=shutdownDelay.SelectedMinutes;bool isSleep=powerMode.IsSleep;string command=isSleep?"Sleep":"shutdown.exe /s /t 0 when the countdown ends";AppLog.Record("shutdown.schedule_requested",AppLog.Data("Minutes",minutes,"Mode",isSleep?"Sleep":"Shutdown","Command",command));try{shutdownAt=DateTime.Now.AddMinutes(minutes);shutdownIsSleep=isSleep;finalMinuteBalloonShown=false;SaveShutdownState();shutdownTimer.Start();powerMode.Enabled=false;shutdownDelay.Enabled=false;shutdownStart.Enabled=false;shutdownCancel.Enabled=true;UpdateShutdownCountdown();AppLog.Record("shutdown.scheduled",AppLog.Data("Minutes",minutes,"Mode",isSleep?"Sleep":"Shutdown","ScheduledAtLocal",shutdownAt.ToString("o")));}catch(Exception ex){AppLog.Record("shutdown.schedule_failed",AppLog.Data("Command",command,"Exception",AppLog.ExceptionInfo(ex)));SetStatus(T("Zamanlama başlatılamadı: ","Could not schedule action: ")+ex.Message,true);}}

 void SaveShutdownState(){try{using(RegistryKey k=Registry.CurrentUser.CreateSubKey(ShutdownStateKey)){k.SetValue("ShutdownAt",shutdownAt.ToString("o"),RegistryValueKind.String);k.SetValue("ShutdownIsSleep",shutdownIsSleep?"1":"0",RegistryValueKind.String);k.CreateSubKey("ScheduleSession",RegistryKeyPermissionCheck.ReadWriteSubTree,RegistryOptions.Volatile).Dispose();}AppLog.Record("shutdown.state_persisted",AppLog.Data("ScheduledAtLocal",shutdownAt.ToString("o")));}catch(Exception ex){AppLog.Record("shutdown.state_persist_failed",AppLog.ExceptionInfo(ex));}} void ClearShutdownState(string reason){try{using(RegistryKey k=Registry.CurrentUser.CreateSubKey(ShutdownStateKey)){k.DeleteValue("ShutdownAt",false);k.DeleteValue("ShutdownIsSleep",false);k.DeleteValue("ShutdownPid",false);k.DeleteSubKey("ScheduleSession",false);}AppLog.Record("shutdown.state_cleared",AppLog.Data("Reason",reason));}catch(Exception ex){AppLog.Record("shutdown.state_clear_failed",AppLog.ExceptionInfo(ex));}} void RestoreShutdownState(){try{string value=null;string modeValue=null;using(RegistryKey k=Registry.CurrentUser.OpenSubKey(ShutdownStateKey)){if(k!=null){value=k.GetValue("ShutdownAt") as string;modeValue=k.GetValue("ShutdownIsSleep") as string;}}DateTime at;if(String.IsNullOrEmpty(value)||!DateTime.TryParse(value,null,System.Globalization.DateTimeStyles.RoundtripKind,out at)){AppLog.Record("shutdown.restore_no_schedule");return;}if(at<=DateTime.Now){ClearShutdownState("Expired before app start");return;}using(RegistryKey session=Registry.CurrentUser.OpenSubKey(ShutdownStateKey+@"\ScheduleSession")){if(session==null){ClearShutdownState("Scheduled in an earlier Windows session");return;}}shutdownAt=at;shutdownIsSleep=modeValue=="1";finalMinuteBalloonShown=false;powerMode.IsSleep=shutdownIsSleep;shutdownTimer.Start();powerMode.Enabled=false;shutdownDelay.Enabled=false;shutdownStart.Enabled=false;shutdownCancel.Enabled=true;UpdateShutdownCountdown();AppLog.Record("shutdown.schedule_restored",AppLog.Data("ScheduledAtLocal",at.ToString("o"),"RemainingSeconds",(long)(at-DateTime.Now).TotalSeconds));}catch(Exception ex){AppLog.Record("shutdown.restore_failed",AppLog.ExceptionInfo(ex));}} void UpdateShutdownCountdown(){TimeSpan left=shutdownAt-DateTime.Now;if(left.TotalSeconds<=0){shutdownTimer.Stop();CloseShutdownAlert();bool overdue=left.TotalSeconds<-120;ClearShutdownState(overdue?"Missed":"Elapsed");ResetShutdownControls();if(overdue){shutdownStatus.Text=ReadyStatus();SetStatus(T("Zamanlanan süre bilgisayar uyurken geçti; işlem iptal edildi.","The scheduled time passed while the computer was asleep; the action was cancelled."),false);}else if(shutdownIsSleep){shutdownStatus.Text=T("Uyku moduna geçiliyor","Entering sleep mode");Application.SetSuspendState(PowerState.Suspend,true,false);shutdownStatus.Text=ReadyStatus();AppLog.Record("shutdown.sleep_resumed",AppLog.Data("ScheduledAtLocal",shutdownAt.ToString("o")));}else{RunShutdownNow();}UpdateTrayTip();AppLog.Record("shutdown.countdown_elapsed",AppLog.Data("ScheduledAtLocal",shutdownAt.ToString("o"),"Mode",shutdownIsSleep?"Sleep":"Shutdown","Overdue",overdue));return;}if(!finalMinuteBalloonShown&&left.TotalSeconds<=30){finalMinuteBalloonShown=true;string bTitle=shutdownIsSleep?T("Otomatik uyku","Automatic sleep"):T("Otomatik kapatma","Automatic shutdown");string bBody=shutdownIsSleep?T("Bilgisayar 30 saniye içinde uyku moduna geçecek.","The computer will enter sleep mode within 30 seconds."):T("Bilgisayar 30 saniye içinde kapatılacak.","The computer will shut down within 30 seconds.");tray.ShowBalloonTip(10,bTitle,bBody,ToolTipIcon.Warning);ShowTrayAlert(bTitle,bBody);SetStatus(bTitle+" — "+bBody,true);AppLog.Record("shutdown.final_minute_balloon_shown",AppLog.Data("Mode",shutdownIsSleep?"Sleep":"Shutdown","RemainingSeconds",(long)left.TotalSeconds));}string clock=left.TotalHours>=1?String.Format("{0:00}:{1:00}:{2:00}",(int)left.TotalHours,left.Minutes,left.Seconds):String.Format("{0:00}:{1:00}",left.Minutes,left.Seconds);shutdownStatus.Text=T("Kalan: "+clock,"Remaining: "+clock);UpdateTrayTip();}

 void ResetShutdownControls(){powerMode.Enabled=true;shutdownDelay.Enabled=true;shutdownStart.Enabled=true;shutdownCancel.Enabled=false;}
 // Timeout 0 without /f: Windows lets applications with unsaved work hold the shutdown.
 void RunShutdownNow(){try{using(Process sp=Process.Start(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.SystemDirectory,"shutdown.exe"),Arguments="/s /t 0",UseShellExecute=false,CreateNoWindow=true})){if(!sp.WaitForExit(5000)||sp.ExitCode!=0)throw new Exception("shutdown.exe failed.");}shutdownStatus.Text=ReadyStatus();}catch(Exception ex){AppLog.Record("shutdown.run_failed",AppLog.ExceptionInfo(ex));shutdownStatus.Text=ReadyStatus();SetStatus(T("Kapatma başlatılamadı: ","Could not shut down: ")+ex.Message,true);}}
 Form shutdownAlert;const int SNOOZE_MINUTES=9;
 void CloseShutdownAlert(){Form f=shutdownAlert;shutdownAlert=null;if(f!=null)try{f.Dispose();}catch{}}
 void SnoozeShutdown(){CloseShutdownAlert();if(!shutdownTimer.Enabled)return;shutdownAt=shutdownAt.AddMinutes(SNOOZE_MINUTES);finalMinuteBalloonShown=false;SaveShutdownState();UpdateShutdownCountdown();SetStatus(T(SNOOZE_MINUTES+" dakika ertelendi.","Postponed by "+SNOOZE_MINUTES+" minutes."),false);AppLog.Record("shutdown.snoozed",AppLog.Data("Minutes",SNOOZE_MINUTES,"ScheduledAtLocal",shutdownAt.ToString("o")));}
 void ShowTrayAlert(string titleText,string bodyText){try{CloseShutdownAlert();var f=new Form();shutdownAlert=f;f.FormBorderStyle=FormBorderStyle.None;f.TopMost=true;f.ShowInTaskbar=false;f.StartPosition=FormStartPosition.Manual;f.Font=new Font("Segoe UI",10F);f.BackColor=p!=null?p.Surface:Color.FromArgb(32,32,38);f.Size=new Size(360,150);var l=new Label{AutoSize=false,Location=new Point(0,0),Size=new Size(360,96),Text=titleText+"\n"+bodyText,ForeColor=p!=null?p.Text:Color.White,BackColor=Color.Transparent,Padding=new Padding(16,12,16,8)};var cancel=new GlassButton{Text=T("İptal et","Cancel"),Size=new Size(110,34),Location=new Point(86,102),TabStop=false};cancel.SetPalette(p,false,true);cancel.Click+=delegate{CancelShutdown();};var snooze=new GlassButton{Text=T("Ertele ("+SNOOZE_MINUTES+" dk)","Snooze ("+SNOOZE_MINUTES+" min)"),Size=new Size(140,34),Location=new Point(204,102),TabStop=false};snooze.SetPalette(p,true);snooze.Click+=delegate{SnoozeShutdown();};f.Controls.Add(l);f.Controls.Add(snooze);f.Controls.Add(cancel);Screen scr=Screen.PrimaryScreen;try{scr=Screen.FromPoint(Cursor.Position);}catch{}if(scr==null)scr=Screen.PrimaryScreen;Rectangle wa=scr.WorkingArea;f.Location=new Point(wa.Right-f.Width-12,wa.Bottom-f.Height-12);f.Show();AppLog.Record("ui.tray_alert_shown",AppLog.Data("Title",titleText));}catch(Exception ex){AppLog.Record("ui.tray_alert_failed",AppLog.ExceptionInfo(ex));}}
  void UpdateTrayTip(){string s="Disk Switcher "+AppVersion.Display;if(shutdownTimer.Enabled){TimeSpan left=shutdownAt-DateTime.Now;if(left.TotalSeconds>0){string clock=left.TotalHours>=1?String.Format("{0:00}:{1:00}:{2:00}",(int)left.TotalHours,left.Minutes,left.Seconds):String.Format("{0:00}:{1:00}",left.Minutes,left.Seconds);s+=(shutdownIsSleep?T(" · uyku "," · sleep "):T(" · kapatma "," · shutdown "))+clock;}}try{tray.Text=s.Length>127?s.Substring(0,127):s;}catch{}}

 void CancelShutdown(){AppLog.Record("shutdown.cancel_requested");try{if(!shutdownIsSleep){using(Process ab=Process.Start(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"shutdown.exe"),Arguments="/a",UseShellExecute=false,CreateNoWindow=true,WindowStyle=ProcessWindowStyle.Hidden})){if(ab!=null&&ab.WaitForExit(5000)&&ab.ExitCode!=0)AppLog.Record("shutdown.abort_nonzero_exit",AppLog.Data("ExitCode",ab.ExitCode));}}shutdownTimer.Stop();CloseShutdownAlert();ClearShutdownState("Cancelled");powerMode.Enabled=true;shutdownDelay.Enabled=true;shutdownStart.Enabled=true;shutdownCancel.Enabled=false;shutdownStatus.Text=T("Geri sayım iptal edildi","Countdown cancelled");shutdownResetTimer.Stop();shutdownResetTimer.Start();UpdateTrayTip();AppLog.Record("shutdown.cancelled",AppLog.Data("Minutes",shutdownDelay.SelectedMinutes,"NoticeResetAfterSeconds",10));}catch(Exception ex){AppLog.Record("shutdown.cancel_failed",AppLog.ExceptionInfo(ex));SetStatus(T("İptal başarısız: ","Cancellation failed: ")+ex.Message,true);}}

 void RunAllDisks(int mode){if(busy||busyDisks.Count>0){AppLog.Record("disk.batch_ignored_busy",AppLog.Data("Mode",mode,"BusyDisks",busyDisks.Count));return;}Func<DiskInfo,bool> selected=delegate(DiskInfo d){return mode==0?d.Offline:(mode==1?!d.Offline:true);};List<DiskInfo> allTargets=disks.FindAll(delegate(DiskInfo d){return !d.Protected&&selected(d);});if(allTargets.Count==0){AppLog.Record("disk.batch_no_targets",AppLog.Data("Mode",mode));SetStatus(T("İşlem gerektiren disk yok.","No disks need this action."),false);return;}List<DiskInfo> removableTargets=allTargets.FindAll(delegate(DiskInfo d){return d.Removable||String.Equals(d.Bus,"USB",StringComparison.OrdinalIgnoreCase);});List<DiskInfo> targets=allTargets.FindAll(delegate(DiskInfo d){return !removableTargets.Contains(d);});if(largestScan!=null)largestScan.Cancel();AppLog.Record("disk.batch_requested",AppLog.Data("Mode",mode,"Targets",allTargets.ConvertAll(delegate(DiskInfo d){return DiskDetails(d);}),"RemovableActionCount",removableTargets.Count));Busy(true);SetStatus(mode==0?T("Tüm diskler açılıyor...","Opening all disks..."):mode==1?T("Tüm diskler kapatılıyor...","Closing all disks..."):T("Disk durumları sırayla değiştiriliyor...","Changing disk states one at a time..."),false);var removableIdx=0;int removableFailed=0;Func<string> removableSummary=delegate(){return removableTargets.Count==0?"":String.Format(T(" · çıkarılabilir: {0} başarılı, {1} hata."," · removable: {0} succeeded, {1} failed."),removableTargets.Count-removableFailed,removableFailed);};Action processNextRemovable=null;Action<Task<DiskBatchResult>> OnBatchDone=null;processNextRemovable=delegate(){if(removableIdx<removableTargets.Count){DiskInfo rd=removableTargets[removableIdx++];Task.Run( delegate{ bool ok=false;try{ok=ToggleRemovableSync(rd);}catch(Exception ex){AppLog.Record("removable.batch_item_failed",AppLog.ExceptionInfo(ex));} bool ep=false;List<DiskInfo> fresh=null;try{fresh=Program.ReadDisks(out ep);}catch{} BeginInvoke((MethodInvoker)delegate{if(!ok)removableFailed++;if(fresh!=null){disks=fresh;MergeEjectedDisk(ep);}RenderCards();processNextRemovable();}); }); return;}if(targets.Count==0){Busy(false);SetStatus(removableSummary().TrimStart(' ','·'),removableFailed>0);return;}Task.Run<DiskBatchResult>(delegate{return Program.ExecuteBatch(targets);}).ContinueWith(OnBatchDone,TaskScheduler.Default);};OnBatchDone=delegate(Task<DiskBatchResult> t){try{BeginInvoke((MethodInvoker)delegate{bool refreshStarted=false;try{if(t.IsFaulted){Exception ex=t.Exception.Flatten().InnerExceptions[0];AppLog.Record("disk.batch_ui_callback_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Disk işlemi tamamlanamadı: ","Disk operation failed: ")+ex.Message,true);}else{disks=t.Result.Disks??disks;MergeEjectedDisk(false);RenderCards();string summary=String.Format(T("{0} disk değişti, {1} hata.","{0} disk(s) changed, {1} error(s)."),t.Result.Changed,t.Result.Failed);summary+=removableSummary();if(t.Result.Failed>0&&!String.IsNullOrEmpty(t.Result.Error))summary+=" "+DiskFailureText(targets,t.Result.Error);SetStatus(summary,t.Result.Failed>0||removableFailed>0);Busy(false);refreshStarted=true;RefreshAsync(null);} }catch(Exception ex){AppLog.Record("disk.batch_ui_update_failed",AppLog.ExceptionInfo(ex));}finally{if(!refreshStarted)Busy(false);} });}catch(Exception ex){AppLog.Record("disk.batch_ui_update_failed",AppLog.ExceptionInfo(ex));}};processNextRemovable();}

 bool StartToolProcess(ProcessStartInfo psi){if(toolRunning){AppLog.Record("tool.already_running");SetStatus(T("Bir araç zaten çalışıyor.","A tool is already running."),true);return false;}Process pr=Process.Start(psi);if(pr!=null){toolRunning=true;pr.EnableRaisingEvents=true;pr.Exited+=delegate{toolRunning=false;try{pr.Dispose();}catch{}};}return true;} void RunNetwork(){AppLog.Record("action.network_reset_requested",AppLog.Data("Command","ipconfig /flushdns & ipconfig /release & ipconfig /renew & netsh winsock reset & netsh int ip reset & start https://fast.com"));try{StartToolProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"cmd.exe"),Arguments="/k ipconfig /flushdns & ipconfig /release & ipconfig /renew & netsh winsock reset & netsh int ip reset & start https://fast.com",UseShellExecute=true,Verb="runas",WorkingDirectory=Environment.GetFolderPath(Environment.SpecialFolder.System)});}catch(Exception ex){AppLog.Record("action.network_reset_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Ağ onarımı başlatılamadı: ","Could not start network repair: ")+ex.Message,true);}}

 void RunRepair(){AppLog.Record("action.repair_requested",AppLog.Data("Commands",new string[]{"sfc /scannow","DISM /Online /Cleanup-Image /RestoreHealth"}));try{string sys=Environment.GetFolderPath(Environment.SpecialFolder.System);StartToolProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"cmd.exe"),Arguments="/k sfc /scannow & dism /Online /Cleanup-Image /RestoreHealth",UseShellExecute=true,Verb="runas",WorkingDirectory=sys});}catch(Exception ex){AppLog.Record("action.repair_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Onarım başlatılamadı: ","Could not start repair: ")+ex.Message,true);}}

 void RunDiskManagement(){AppLog.Record("action.disk_management_requested",AppLog.Data("Command","diskmgmt.msc"));try{StartToolProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"diskmgmt.msc"),UseShellExecute=true});}catch(Exception ex){AppLog.Record("action.disk_management_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Disk Yönetimi açılamadı: ","Could not open Disk Management: ")+ex.Message,true);}}

 const string GitHubPage="https://github.com/imV8er";

 void OpenLink(string url){AppLog.Record("action.link_opened",AppLog.Data("Url",url));try{Process.Start(new ProcessStartInfo(url){UseShellExecute=true});}catch(Exception ex){SetStatus(T("Bağlantı açılamadı: ","Could not open the link: ")+ex.Message,true);}}

 void RunChrome(){OpenLink("https://www.google.com/chrome/update/");}

 void RunWinget(){AppLog.Record("action.winget_requested",AppLog.Data("Command","winget upgrade --all"));try{StartToolProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"cmd.exe"),Arguments="/k winget upgrade --all",UseShellExecute=true,WorkingDirectory=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)});}catch(Exception ex){AppLog.Record("action.winget_failed",AppLog.ExceptionInfo(ex));SetStatus(T("WinGet başlatılamadı: ","Could not start WinGet: ")+ex.Message,true);}}

 void RunActivate(){AppLog.Record("action.activate_requested",AppLog.Data("Command","powershell -NoProfile -Command \"irm https://get.activated.win | iex\""));try{StartToolProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"cmd.exe"),Arguments="/k powershell -NoProfile -Command \"irm https://get.activated.win | iex\"",UseShellExecute=true,WorkingDirectory=Environment.GetFolderPath(Environment.SpecialFolder.UserProfile)});}catch(Exception ex){AppLog.Record("action.activate_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Activate başlatılamadı: ","Could not start Activate: ")+ex.Message,true);}}

void RunDrivers(){AppLog.Record("action.driver_update_requested",AppLog.Data("Command","pnputil /scan-devices & UsoClient StartScan"));try{StartToolProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"cmd.exe"),Arguments="/k pnputil /scan-devices & UsoClient StartScan & start ms-settings:windowsupdate-optionalupdates",UseShellExecute=true,Verb="runas",WorkingDirectory=Environment.GetFolderPath(Environment.SpecialFolder.System)});}catch(Exception ex){AppLog.Record("action.driver_update_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Sürücü taraması başlatılamadı: ","Could not start driver scan: ")+ex.Message,true);}}

 bool ConfirmBiosRestart(){using(var dlg=new Form()){dlg.Text=T("BIOS / UEFI Yeniden Başlatma","BIOS / UEFI Restart");dlg.FormBorderStyle=FormBorderStyle.FixedDialog;dlg.StartPosition=FormStartPosition.CenterParent;dlg.MaximizeBox=false;dlg.MinimizeBox=false;dlg.ShowInTaskbar=false;dlg.ClientSize=new Size(440,164);dlg.Font=Font;dlg.BackColor=p.Background;dlg.ForeColor=p.Text;dlg.HandleCreated+=delegate{Program.DarkTitle(dlg,!light);};var msg=new Label{AutoSize=false,Location=new Point(22,20),Size=new Size(396,76),ForeColor=p.Text,BackColor=Color.Transparent,Text=T("Bilgisayarınız şimdi yeniden başlatılacak ve üretici yazılımı (BIOS/UEFI) ayarlarına girilecek. Kaydedilmemiş çalışmalarınızı kaydettiğinizden emin olun.\n\nDevam etmek istiyor musunuz?","Your computer will restart now and enter firmware (BIOS/UEFI) settings. Make sure you have saved any unsaved work.\n\nDo you want to continue?")};var btnCancel=new GlassButton{Text=T("Vazgeç","Cancel"),DialogResult=DialogResult.Cancel,Size=new Size(110,34),Location=new Point(308,110),Radius=10};btnCancel.SetPalette(p,false);var btnRestart=new GlassButton{Text=T("Şimdi yeniden başlat","Restart now"),DialogResult=DialogResult.OK,Size=new Size(164,34),Location=new Point(134,110),Font=new Font(Font,FontStyle.Bold),Radius=10};btnRestart.SetPalette(p,true);dlg.Controls.Add(msg);dlg.Controls.Add(btnRestart);dlg.Controls.Add(btnCancel);dlg.CancelButton=btnCancel;return dlg.ShowDialog(this)==DialogResult.OK;}}

 void RunBios(){AppLog.Record("action.bios_restart_requested",AppLog.Data("Command","shutdown.exe /r /fw /t 0"));if(!ConfirmBiosRestart()){AppLog.Record("action.bios_restart_cancelled");return;}try{StartToolProcess(new ProcessStartInfo{FileName=System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.System),"shutdown.exe"),Arguments="/r /fw /t 0",UseShellExecute=true,Verb="runas"});}catch(Exception ex){AppLog.Record("action.bios_restart_failed",AppLog.ExceptionInfo(ex));SetStatus(T("BIOS'a yeniden başlatma başlatılamadı: ","Could not restart to BIOS: ")+ex.Message,true);}}

  bool ConfirmSafeModeRestart(){using(var dlg=new Form()){dlg.Text=T("Güvenli Mod Yeniden Başlatma","Safe Mode Restart");dlg.FormBorderStyle=FormBorderStyle.FixedDialog;dlg.StartPosition=FormStartPosition.CenterParent;dlg.MaximizeBox=false;dlg.MinimizeBox=false;dlg.ShowInTaskbar=false;dlg.ClientSize=new Size(440,164);dlg.Font=Font;dlg.BackColor=p.Background;dlg.ForeColor=p.Text;dlg.HandleCreated+=delegate{Program.DarkTitle(dlg,!light);};var msg=new Label{AutoSize=false,Location=new Point(22,20),Size=new Size(396,76),ForeColor=p.Text,BackColor=Color.Transparent,Text=T("Bilgisayarınız şimdi yeniden başlatılacak ve Windows Güvenli Mod'da açılacak. Kaydedilmemiş çalışmalarınızı kaydettiğinizden emin olun.\n\nDevam etmek istiyor musunuz?","Your computer will restart now and boot Windows into Safe Mode. Make sure you have saved any unsaved work.\n\nDo you want to continue?")};var btnCancel=new GlassButton{Text=T("Vazgeç","Cancel"),DialogResult=DialogResult.Cancel,Size=new Size(110,34),Location=new Point(308,110),Radius=10};btnCancel.SetPalette(p,false);var btnRestart=new GlassButton{Text=T("Şimdi yeniden başlat","Restart now"),DialogResult=DialogResult.OK,Size=new Size(164,34),Location=new Point(134,110),Font=new Font(Font,FontStyle.Bold),Radius=10};btnRestart.SetPalette(p,true);dlg.Controls.Add(msg);dlg.Controls.Add(btnRestart);dlg.Controls.Add(btnCancel);dlg.CancelButton=btnCancel;return dlg.ShowDialog(this)==DialogResult.OK;}}

 const string SafeModeScript=@"
$ErrorActionPreference='Continue'
$bcd=Join-Path $env:windir 'System32\bcdedit.exe'
function Invoke-Bcd{$o=& $bcd @args;if($LASTEXITCODE -ne 0){throw ($o|Out-String)};$o}
$name='Disk Switcher Safe Mode'
$guid='\{[0-9a-fA-F]{8}(-[0-9a-fA-F]{4}){3}-[0-9a-fA-F]{12}\}'
& $bcd /deletevalue '{current}' safeboot | Out-Null
$id=$null
foreach($block in (((Invoke-Bcd /enum osloader /v) -join ""`n"") -split ""`n\s*`n"")){if($block -match [regex]::Escape($name) -and $block -match $guid){$id=$Matches[0];break}}
if(-not $id){$copy=(Invoke-Bcd /copy '{current}' /d $name) -join ' ';if($copy -notmatch $guid){throw 'Boot entry could not be created.'};$id=$Matches[0]}
Invoke-Bcd /set $id safeboot minimal | Out-Null
& $bcd /displayorder $id /remove | Out-Null
Invoke-Bcd /bootsequence $id | Out-Null
& (Join-Path $env:windir 'System32\shutdown.exe') /r /t 0
exit $LASTEXITCODE
";
  void RunSafeMode(){AppLog.Record("action.safe_mode_restart_requested",AppLog.Data("Command","one-time safeboot entry via bcdedit /bootsequence, then shutdown /r /t 0"));if(!ConfirmSafeModeRestart()){AppLog.Record("action.safe_mode_restart_cancelled");return;}try{string exe=System.IO.Path.Combine(Environment.SystemDirectory,@"WindowsPowerShell\v1.0\powershell.exe");Process pr=Process.Start(new ProcessStartInfo{FileName=exe,Arguments="-NoLogo -NoProfile -NonInteractive -EncodedCommand "+Convert.ToBase64String(Encoding.Unicode.GetBytes(SafeModeScript)),UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden});if(pr!=null)Task.Run(delegate{pr.WaitForExit();int code=pr.ExitCode;pr.Dispose();AppLog.Record("action.safe_mode_restart_exit",AppLog.Data("ExitCode",code));if(code!=0)BeginInvoke((MethodInvoker)delegate{SetStatus(T("Güvenli Mod hazırlanamadı; bilgisayar yeniden başlatılmadı.","Safe Mode could not be prepared; the computer was not restarted."),true);});});}catch(Exception ex){AppLog.Record("action.safe_mode_restart_failed",AppLog.ExceptionInfo(ex));SetStatus(T("Güvenli Mod'a yeniden başlatma başlatılamadı: ","Could not restart to Safe Mode: ")+ex.Message,true);}}

   void CapDown(object s,MouseEventArgs e){if(e.Button!=MouseButtons.Left)return;dragOn=true;dragPt=Control.MousePosition;if(s is Control c)c.Capture=true;}

  void CapMove(object s,MouseEventArgs e){if(!dragOn)return;Point cur=Control.MousePosition;Location=new Point(Location.X+cur.X-dragPt.X,Location.Y+cur.Y-dragPt.Y);dragPt=cur;}

  void CapUp(object s,MouseEventArgs e){dragOn=false;if(s is Control c&&c.Capture)c.Capture=false;}

  void ShowMain(){AppLog.Record("ui.main_window_requested");if(!Visible)Show();if(WindowState==FormWindowState.Minimized)WindowState=FormWindowState.Normal;ShowInTaskbar=true;Activate();BringToFront();}

 protected override void Dispose(bool disposing){if(disposing){try{tray.Visible=false;}catch{}try{tray.Dispose();}catch{}try{trayMenu.Dispose();}catch{}try{tips.Dispose();}catch{}try{spinTimer.Dispose();}catch{}try{speedTimer.Dispose();}catch{}try{shutdownTimer.Dispose();}catch{}try{shutdownResetTimer.Dispose();}catch{}try{autoRefreshTimer.Dispose();}catch{}try{unplugTimer.Dispose();}catch{}}base.Dispose(disposing);} void HandleClosing(object s,FormClosingEventArgs e){AppLog.Record("app.window_closing",AppLog.Data("Reason",e.CloseReason.ToString(),"ExitRequested",exitRequested));if(!exitRequested&&e.CloseReason==CloseReason.UserClosing){e.Cancel=true;Hide();ShowInTaskbar=false;SetStatus(T("Disk Switcher bildirim alanında çalışıyor.","Disk Switcher is running in the notification area."),false);}else{tray.Visible=false;speedTimer.Stop();spinTimer.Stop();shutdownTimer.Stop();shutdownResetTimer.Stop();autoRefreshTimer.Stop();AppLog.Record("app.stopped");}}

}

internal sealed class AnimatedLogo:Control {

 readonly Timer animTimer=new Timer{Interval=30};

 bool hovered=false;float hoverT=0f,spinAngle=0f,phase=0f;

 internal AnimatedLogo(){Cursor=Cursors.Default;SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.SupportsTransparentBackColor,true);BackColor=Color.Transparent;MouseEnter+=delegate{hovered=true;animTimer.Start();};MouseLeave+=delegate{hovered=false;animTimer.Start();};animTimer.Tick+=delegate{if(hovered){hoverT=Math.Min(1f,hoverT+0.12f);phase+=0.14f;spinAngle=(spinAngle+7.5f)%360f;}else{hoverT=Math.Max(0f,hoverT-0.1f);if(hoverT<=0.001f){hoverT=0f;phase=0f;spinAngle=0f;animTimer.Stop();}}Invalidate();};}

 protected override void OnPaint(PaintEventArgs e){

  if(Width<8||Height<8)return;

  Graphics g=e.Graphics;g.SmoothingMode=SmoothingMode.AntiAlias;g.InterpolationMode=InterpolationMode.HighQualityBicubic;g.PixelOffsetMode=PixelOffsetMode.HighQuality;

  float sc=Math.Min(Width,Height)/256f;GraphicsState st=g.Save();g.ScaleTransform(sc,sc);

  for(int i=4;i>=1;i--){using(var sp=DiskCard.RR(new Rectangle((int)(18-i*0.6f),(int)(22+i*1.6f),(int)(220+i*1.2f),(int)(214+i*1.2f)),52))using(var sb=new SolidBrush(Color.FromArgb(14,4,10,22)))g.FillPath(sb,sp);}

  using(var baseDepth=DiskCard.RR(new Rectangle(18,24,220,214),52))using(var depthBrush=new LinearGradientBrush(new PointF(18,24),new PointF(238,238),Color.FromArgb(255,16,36,68),Color.FromArgb(255,8,16,34)))g.FillPath(depthBrush,baseDepth);

  using(var body=DiskCard.RR(new Rectangle(18,16,220,212),52)){

   using(var bodyBrush=new LinearGradientBrush(new PointF(20,16),new PointF(236,228),Color.FromArgb(255,36,66,114),Color.FromArgb(255,14,24,46)))g.FillPath(bodyBrush,body);

   g.SetClip(body);

   using(var glowPath=new GraphicsPath()){glowPath.AddEllipse(44,34,168,168);using(var pgb=new PathGradientBrush(glowPath)){pgb.CenterColor=Color.FromArgb((int)(95+hoverT*45),72,195,255);pgb.SurroundColors=new Color[]{Color.Transparent};g.FillPath(pgb,glowPath);}}

   float sweepX=-60f+hoverT*(float)(Math.Sin(phase*0.7f)*45f);

   using(var sheen=new GraphicsPath()){sheen.AddEllipse(-10+sweepX,-34,276,138);using(var sb=new LinearGradientBrush(new PointF(128,16),new PointF(128,104),Color.FromArgb((int)(105+hoverT*30),255,255,255),Color.Transparent))g.FillPath(sb,sheen);}

   g.ResetClip();

   using(var rimPen=new Pen(Color.FromArgb((int)(145+hoverT*55),190,230,255),2.5f))g.DrawPath(rimPen,body);

  }

  using(var ps=new SolidBrush(Color.FromArgb(90,4,10,22)))g.FillEllipse(ps,54,62,148,136);

  using(var pSide=new LinearGradientBrush(new PointF(56,128),new PointF(200,192),Color.FromArgb(255,90,135,190),Color.FromArgb(255,28,48,82)))g.FillEllipse(pSide,56,58,144,134);

  using(var pTop=new LinearGradientBrush(new PointF(58,48),new PointF(198,180),Color.FromArgb(255,218,236,255),Color.FromArgb(255,118,152,196)))g.FillEllipse(pTop,56,48,144,132);

  if(hoverT>0.01f){

   GraphicsState ds=g.Save();g.TranslateTransform(128,114);g.RotateTransform(spinAngle);

   using(var sweep=new LinearGradientBrush(new RectangleF(-68,-62,136,124),Color.FromArgb((int)(95*hoverT),255,255,255),Color.FromArgb(0,255,255,255),35f))g.FillEllipse(sweep,-68,-62,136,124);

   using(var groove=new Pen(Color.FromArgb((int)(85*hoverT),40,90,150),2.2f)){groove.StartCap=LineCap.Round;groove.EndCap=LineCap.Round;g.DrawArc(groove,-58,-54,116,108,20,65);g.DrawArc(groove,-58,-54,116,108,200,65);}

   g.Restore(ds);

  }

  using(var pRim=new Pen(Color.FromArgb(200,255,255,255),2.2f))g.DrawEllipse(pRim,56,48,144,132);

  using(var recess=new LinearGradientBrush(new PointF(78,70),new PointF(178,160),Color.FromArgb(255,22,38,66),Color.FromArgb(255,42,72,118)))g.FillEllipse(recess,76,67,104,94);

  float arcOffset=hoverT>0.01f?(spinAngle*0.65f):0f;

  using(var arcGlow=new Pen(Color.FromArgb((int)(95+hoverT*45),72,235,195),14f)){arcGlow.StartCap=LineCap.Round;arcGlow.EndCap=LineCap.Round;g.DrawArc(arcGlow,88,78,80,72,305+arcOffset,290);}

  using(var arcPen=new Pen(Color.FromArgb(255,92,240,200),7.5f)){arcPen.StartCap=LineCap.Round;arcPen.EndCap=LineCap.Round;g.DrawArc(arcPen,88,78,80,72,305+arcOffset,290);}

  using(var hub=new LinearGradientBrush(new PointF(112,98),new PointF(144,130),Color.FromArgb(255,245,250,255),Color.FromArgb(255,135,175,220)))g.FillEllipse(hub,110,96,36,34);

  using(var stemPen=new Pen(Color.FromArgb(255,92,240,200),7.5f)){stemPen.StartCap=LineCap.Round;stemPen.EndCap=LineCap.Round;float rad=(float)(arcOffset*Math.PI/180.0);float sx=128f+(float)Math.Sin(rad)*32f,sy=114f-(float)Math.Cos(rad)*32f;float ex=128f+(float)Math.Sin(rad)*18f,ey=114f-(float)Math.Cos(rad)*18f;if(hoverT<=0.01f)g.DrawLine(stemPen,128,66,128,96);else g.DrawLine(stemPen,sx,sy,ex,ey);}

  float toggleWave=hoverT>0.01f?(0.5f+0.5f*(float)Math.Sin(phase*1.4f)):1f;

  float knobT=1f-(hoverT*(1f-toggleWave));

  float knobX=152f+knobT*40f;

  Color pillC1=Color.FromArgb(255,(int)(62+knobT*30),(int)(140+knobT*80),(int)(235-knobT*57));

  Color pillC2=Color.FromArgb(255,(int)(30+knobT*6),(int)(105+knobT*47),(int)(210+knobT*15));

  using(var pillShadow=DiskCard.RR(new Rectangle(148,164,84,44),22))using(var psb=new SolidBrush(Color.FromArgb(120,4,10,22)))g.FillPath(psb,pillShadow);

  using(var pill=DiskCard.RR(new Rectangle(146,158,84,44),22)){

   using(var pb=new LinearGradientBrush(new PointF(146,158),new PointF(230,202),pillC1,pillC2))g.FillPath(pb,pill);

   using(var pr=new Pen(Color.FromArgb(195,235,255,255),2f))g.DrawPath(pr,pill);

  }

  using(var knob=new LinearGradientBrush(new PointF(knobX,164),new PointF(knobX+32,196),Color.White,Color.FromArgb(255,200,225,245)))g.FillEllipse(knob,knobX,164,32,32);

  g.Restore(st);

 }

 protected override void Dispose(bool disposing){if(disposing)animTimer.Dispose();base.Dispose(disposing);}

}

internal sealed class GlassLayoutPanel:TableLayoutPanel {

 Palette p=Palette.Make(true);

 internal GlassLayoutPanel(){DoubleBuffered=true;SetStyle(ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw,true);}

 internal void SetPalette(Palette palette){if(palette!=null)p=palette;Invalidate();}

 protected override void OnPaintBackground(PaintEventArgs e){

  Rectangle r=ClientRectangle;if(r.Width<2||r.Height<2){base.OnPaintBackground(e);return;}

  e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;

  Backdrop.Update(p,r);if(Backdrop.Sharp!=null)e.Graphics.DrawImage(Backdrop.Sharp,0,0);





 }

}

internal sealed class GlassStatusRenderer:ToolStripProfessionalRenderer {

 readonly Palette p;

 internal GlassStatusRenderer(Palette palette){p=palette;RoundedEdges=false;}

 protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e){

  Rectangle r=e.AffectedBounds;if(r.Width<2||r.Height<2)return;

  e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;

  using(var path=DiskCard.RR(new Rectangle(0,0,r.Width-1,r.Height-1),14)){

   using(var b=new LinearGradientBrush(r,p.GlassTop,p.GlassBottom,90f))e.Graphics.FillPath(b,path);

   using(var pen=new Pen(p.Border))e.Graphics.DrawPath(pen,path);

  }

  using(var sp=new Pen(p.Specular))e.Graphics.DrawLine(sp,10,1,r.Width-11,1);

 }

 protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e){}

}

internal class GlassButton:Control,IButtonControl {

 Palette p=Palette.Make(true);bool accent=false,danger=false,hover=false,pressed=false,isDefault=false,keyActive=false;internal int Radius=10;

 public DialogResult DialogResult{get;set;}

 public void NotifyDefault(bool value){if(isDefault!=value){isDefault=value;Invalidate();}}

 public void PerformClick(){if(Enabled&&CanSelect)OnClick(EventArgs.Empty);}

 internal GlassButton(){Cursor=Cursors.Hand;TabStop=true;EnabledChanged+=delegate{Cursor=Enabled?Cursors.Hand:Cursors.Default;};SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.SupportsTransparentBackColor,true);BackColor=Color.Transparent;MouseEnter+=delegate{hover=true;Invalidate();};MouseLeave+=delegate{hover=false;pressed=false;Invalidate();};MouseDown+=delegate(object s,MouseEventArgs e){if(e.Button==MouseButtons.Left){pressed=true;Invalidate();}};MouseUp+=delegate{if(pressed){pressed=false;Invalidate();}};}

 internal void SetPalette(Palette palette,bool isAccent){SetPalette(palette,isAccent,false);}
  internal void SetPalette(Palette palette,bool isAccent,bool isDanger){if(palette!=null)p=palette;accent=isAccent;danger=isDanger;Invalidate();}

 protected override void OnClick(EventArgs e){base.OnClick(e);if(DialogResult!=DialogResult.None){Form f=FindForm();if(f!=null)f.DialogResult=DialogResult;}}

 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(!Enabled)return;if(e.KeyCode==Keys.Enter&&!keyActive){keyActive=true;OnClick(EventArgs.Empty);e.Handled=true;}else if(e.KeyCode==Keys.Space){keyActive=true;pressed=true;Invalidate();e.Handled=true;}} protected override void OnKeyUp(KeyEventArgs e){base.OnKeyUp(e);if(e.KeyCode==Keys.Space&&keyActive){keyActive=false;pressed=false;Invalidate();e.Handled=true;if(Enabled)OnClick(EventArgs.Empty);}else if(e.KeyCode==Keys.Enter){keyActive=false;}}

 protected override void OnPaint(PaintEventArgs e){

  Rectangle r=ClientRectangle;if(r.Width<4||r.Height<4)return;

  e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;

  Color top,bot,edge,fg;

  if(!Enabled){top=Color.FromArgb(95,p.Button);bot=Color.FromArgb(75,p.Button);edge=Color.FromArgb(90,p.Border);fg=p.Secondary;}

  else if(accent){Color a1=Color.FromArgb(Math.Min(255,p.Accent.R+20),Math.Min(255,p.Accent.G+20),Math.Min(255,p.Accent.B+20));Color a2=Color.FromArgb(Math.Max(0,p.Accent.R-18),Math.Max(0,p.Accent.G-18),Math.Max(0,p.Accent.B-18));top=pressed?a2:(hover?a1:p.Accent);bot=pressed?a2:a2;edge=hover?Color.FromArgb(210,Math.Min(255,p.Accent.R+45),Math.Min(255,p.Accent.G+45),Math.Min(255,p.Accent.B+45)):Color.FromArgb(165,p.Accent);fg=p.AccentText;}

  else if(danger){Color g1=Color.FromArgb(Math.Min(255,p.Danger.R+24),Math.Min(255,p.Danger.G+24),Math.Min(255,p.Danger.B+24));Color g2=Color.FromArgb(Math.Max(0,p.Danger.R-24),Math.Max(0,p.Danger.G-24),Math.Max(0,p.Danger.B-24));top=pressed?g2:(hover?g1:p.Danger);bot=g2;edge=hover?Color.FromArgb(210,Math.Min(255,p.Danger.R+45),Math.Min(255,p.Danger.G+45),Math.Min(255,p.Danger.B+45)):Color.FromArgb(165,p.Danger);fg=Color.White;}

  else{top=pressed?p.Hover:(hover?p.Hover:p.GlassTop);bot=pressed?p.Button:p.GlassBottom;edge=hover?Color.FromArgb(180,p.Accent):p.Border;fg=p.ButtonText;}

  int rad=p.PillRadius>0?Math.Min(p.PillRadius,Height/2):Radius;using(var path=DiskCard.RR(new Rectangle(0,0,r.Width-1,r.Height-1),rad)){

   using(var b=new LinearGradientBrush(r,top,bot,90f))e.Graphics.FillPath(b,path);

   using(var pen=new Pen(edge,isDefault?2f:1f))e.Graphics.DrawPath(pen,path);

  }

  if(Enabled)using(var sp=new Pen(accent?Color.FromArgb(75,255,255,255):p.Specular))e.Graphics.DrawLine(sp,Radius,1,r.Width-Radius-1,1);

  if(!String.IsNullOrEmpty(Text))TextRenderer.DrawText(e.Graphics,Text,Font,r,fg,TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);

  if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(r,-4,-4),fg,p.Surface);

 }

}

internal sealed class PowerModePicker:Control {

 Palette p=Palette.Make(true);bool isSleep=true,hover=false;string lang="tr";ContextMenuStrip openMenu;

 internal event EventHandler SelectedModeChanged;

 internal bool IsSleep { get{return isSleep;} set{if(isSleep==value)return;isSleep=value;Invalidate();if(SelectedModeChanged!=null)SelectedModeChanged(this,EventArgs.Empty);} }

 internal void SetPalette(Palette palette){if(palette!=null)p=palette;Invalidate();}

 internal void SetLanguage(string language){lang=language??"tr";AccessibleName=lang=="en"?"Automatic sleep or shutdown":"Otomatik uyku veya kapatma";Invalidate();}

 internal PowerModePicker(){Size=new Size(165,24);TabStop=true;Cursor=Cursors.Hand;AccessibleRole=AccessibleRole.ComboBox;AccessibleName="Power mode";EnabledChanged+=delegate{Cursor=Enabled?Cursors.Hand:Cursors.Default;};SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.SupportsTransparentBackColor,true);BackColor=Color.Transparent;MouseEnter+=delegate{hover=true;Invalidate();};MouseLeave+=delegate{hover=false;Invalidate();};}

 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);Rectangle r=ClientRectangle;if(r.Width<4||r.Height<4)return;e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;Color top=!Enabled?Color.FromArgb(95,p.Button):(hover?p.Hover:p.GlassTop);Color bot=!Enabled?Color.FromArgb(75,p.Button):p.GlassBottom;Color edge=hover?Color.FromArgb(180,p.Accent):p.Border;using(var path=DiskCard.RR(new Rectangle(0,0,r.Width-1,r.Height-1),p.SmallRadius)){using(var b=new LinearGradientBrush(r,top,bot,90f))e.Graphics.FillPath(b,path);using(var pen=new Pen(edge))e.Graphics.DrawPath(pen,path);}string text=isSleep?(lang=="en"?"Automatic sleep":"Otomatik uyku"):(lang=="en"?"Automatic shutdown":"Otomatik kapatma");TextRenderer.DrawText(e.Graphics,text,Font,new Rectangle(8,0,r.Width-26,r.Height),Enabled?p.Text:p.Secondary,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);using(var pen=new Pen(Enabled?p.Secondary:p.Border,1.5F)){int cx=r.Width-12,cy=r.Height/2-1;e.Graphics.DrawLines(pen,new Point[]{new Point(cx-3,cy-2),new Point(cx,cy+2),new Point(cx+3,cy-2)});if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(r,-4,-4),p.Text,p.Surface);}}

 protected override void OnClick(EventArgs e){base.OnClick(e);ShowOptions();}
 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(!Enabled)return;if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Enter||e.KeyCode==Keys.Down||e.KeyCode==Keys.Up){ShowOptions();e.Handled=true;}}

 void ShowOptions(){if(!Enabled)return;if(openMenu!=null){try{openMenu.Close();}catch{}}var menu=openMenu=new ContextMenuStrip();menu.Renderer=new MenuRenderer(p);menu.Font=Font;var sleepItem=new ToolStripMenuItem(lang=="en"?"Automatic sleep":"Otomatik uyku"){Checked=isSleep};sleepItem.Click+=delegate{IsSleep=true;};var shutItem=new ToolStripMenuItem(lang=="en"?"Automatic shutdown":"Otomatik kapatma"){Checked=!isSleep};shutItem.Click+=delegate{IsSleep=false;};menu.Items.Add(sleepItem);menu.Items.Add(shutItem);menu.Closed+=delegate{if(openMenu==menu)openMenu=null;try{BeginInvoke((MethodInvoker)delegate{menu.Dispose();});}catch{menu.Dispose();}};menu.Show(this,new Point(0,Height));}

}

internal sealed class DurationPicker:Control {

 readonly int[] options=new int[]{1,5,15,30,60,120,240,480,720,1440};Palette p=Palette.Make(true);string lang="tr";int selected=15;bool hover=false;ContextMenuStrip openMenu;

 internal event EventHandler SelectedMinutesChanged;

 internal int SelectedMinutes { get{return selected;} set{if(Array.IndexOf(options,value)<0)throw new ArgumentOutOfRangeException("value");if(selected==value)return;selected=value;AccessibleName=DurationText(selected,lang);Invalidate();if(SelectedMinutesChanged!=null)SelectedMinutesChanged(this,EventArgs.Empty);} }

 internal void SetPalette(Palette palette){if(palette!=null)p=palette;Invalidate();}

 internal DurationPicker(){Size=new Size(78,32);MinimumSize=new Size(68,32);TabStop=true;Cursor=Cursors.Hand;EnabledChanged+=delegate{Cursor=Enabled?Cursors.Hand:Cursors.Default;};AccessibleRole=AccessibleRole.ComboBox;AccessibleName="Shutdown delay";SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.SupportsTransparentBackColor,true);BackColor=Color.Transparent;MouseEnter+=delegate{hover=true;Invalidate();};MouseLeave+=delegate{hover=false;Invalidate();};}

 internal static string DurationText(int minutes,string language){string n=minutes<60?minutes.ToString(System.Globalization.CultureInfo.InvariantCulture):(minutes/60).ToString(System.Globalization.CultureInfo.InvariantCulture);return n+(language=="en"?(minutes<60?" min":" hr"):(minutes<60?" dk":" saat"));} internal void SetLanguage(string language){lang=language??"tr";Invalidate();}

 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);Rectangle r=ClientRectangle;if(r.Width<4||r.Height<4)return;e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;Color top=!Enabled?Color.FromArgb(95,p.Button):(hover&&!Focused?p.Hover:p.GlassTop);Color bot=!Enabled?Color.FromArgb(75,p.Button):p.GlassBottom;Color edge=hover?Color.FromArgb(180,p.Accent):p.Border;using(var path=DiskCard.RR(new Rectangle(0,0,r.Width-1,r.Height-1),p.PickerRadius)){using(var b=new LinearGradientBrush(r,top,bot,90f))e.Graphics.FillPath(b,path);using(var pen=new Pen(edge))e.Graphics.DrawPath(pen,path);}if(Enabled)using(var sp=new Pen(p.Specular))e.Graphics.DrawLine(sp,10,1,r.Width-11,1);int arrowStart=r.Width-24;using(var pen=new Pen(p.Border))e.Graphics.DrawLine(pen,arrowStart,6,arrowStart,r.Height-7);TextRenderer.DrawText(e.Graphics,DurationPicker.DurationText(selected,lang),Font,new Rectangle(6,1,arrowStart-9,r.Height-2),Enabled?p.Text:p.Secondary,TextFormatFlags.Left|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);using(var pen=new Pen(Enabled?p.Secondary:p.Border,1.7F)){int cx=arrowStart+12,cy=r.Height/2-1;e.Graphics.DrawLines(pen,new Point[]{new Point(cx-4,cy-2),new Point(cx,cy+2),new Point(cx+4,cy-2)});}if(Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(e.Graphics,Rectangle.Inflate(r,-4,-4),p.Text,p.Surface);}

 protected override void OnClick(EventArgs e){base.OnClick(e);ShowOptions();}

 protected override void OnKeyDown(KeyEventArgs e){base.OnKeyDown(e);if(!Enabled)return;int idx=Array.IndexOf(options,selected);if(e.KeyCode==Keys.Space||e.KeyCode==Keys.Enter||(e.KeyCode==Keys.Down&&e.Shift)){ShowOptions();e.Handled=true;}else if(e.KeyCode==Keys.Down||e.KeyCode==Keys.Right){if(idx<options.Length-1)SelectedMinutes=options[idx+1];e.Handled=true;}else if(e.KeyCode==Keys.Up||e.KeyCode==Keys.Left){if(idx>0)SelectedMinutes=options[idx-1];e.Handled=true;}else if(e.KeyCode==Keys.Home){SelectedMinutes=options[0];e.Handled=true;}else if(e.KeyCode==Keys.End){SelectedMinutes=options[options.Length-1];e.Handled=true;}}

 void ShowOptions(){if(!Enabled)return;if(openMenu!=null){try{openMenu.Close();}catch{}}var menu=openMenu=new ContextMenuStrip();menu.Renderer=new MenuRenderer(p);menu.Font=Font;foreach(int value in options){int choice=value;var item=new ToolStripMenuItem(DurationPicker.DurationText(choice,lang)){Checked=choice==selected};item.Click+=delegate{SelectedMinutes=choice;};menu.Items.Add(item);}menu.Closed+=delegate{if(openMenu==menu)openMenu=null;try{BeginInvoke((MethodInvoker)delegate{menu.Dispose();});}catch{menu.Dispose();}};menu.Show(this,new Point(0,Height));}

}

internal sealed class RefreshButton:GlassButton {int angle=0;bool spinning=false;internal bool Spinning{get{return spinning;}set{spinning=value;Invalidate();}}internal void Advance(){angle=(angle+18)%360;Invalidate();}internal void SetPalette(Palette palette){SetPalette(palette,false);}static Font glyphFont=null;protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);GraphicsState s=e.Graphics.Save();e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;e.Graphics.TranslateTransform(ClientSize.Width/2f,ClientSize.Height/2f);if(spinning)e.Graphics.RotateTransform(angle);if(glyphFont==null)glyphFont=new Font("Segoe UI Symbol",16F);using(var b=new SolidBrush(Enabled?ForeColor:Color.Gray)){using(var sf=new StringFormat{Alignment=StringAlignment.Center,LineAlignment=StringAlignment.Center})e.Graphics.DrawString("↻",glyphFont,b,0f,0f,sf);}e.Graphics.Restore(s);}}

// The actions for one disk. The card's context menu and the disk's entry in the main menu are both built here; add new disk actions in AddTo.
internal sealed class DiskActions {
 readonly DiskInfo info;readonly string lang;readonly Palette p;readonly Func<Form> owner;readonly Action findLargest,renamed;
 internal DiskActions(DiskInfo disk,string language,Palette palette,Func<Form> ownerForm,Action findLargestFiles,Action afterRename){info=disk;lang=language;p=palette;owner=ownerForm;findLargest=findLargestFiles;renamed=afterRename;}

 internal static void OpenFolder(DiskInfo d){if(d.Letters==null||d.Letters.Length==0)return;try{Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"explorer.exe"),d.Letters[0].TrimEnd(':')+":\\"){UseShellExecute=true});}catch{}}

 string ActiveLetter(){if(info.Offline||info.Ejected||info.Letters==null||info.Letters.Length==0)return null;string l=info.Letters[0];if(String.IsNullOrWhiteSpace(l))return null;return l.TrimEnd(':');}

 internal void AddTo(ToolStripItemCollection items){
  bool active=ActiveLetter()!=null;

  var mOpen=new ToolStripMenuItem(lang=="en"?"Open folder":"Klasörü aç"){Enabled=active};mOpen.Click+=delegate{OpenFolder(info);};

  var mFmt=new ToolStripMenuItem(lang=="en"?"Format disk":"Diski biçimlendir"){Enabled=active&&!info.IsWindows&&!info.Protected};mFmt.Click+=delegate{string l=ActiveLetter();if(l==null||info.IsWindows||info.Protected)return;try{Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/k format "+l+":"){UseShellExecute=true,Verb="runas"});}catch{}};

  var mChk=new ToolStripMenuItem(lang=="en"?"Repair (CHKDSK)":"Onar (CHKDSK)"){Enabled=active};mChk.Click+=delegate{string l=ActiveLetter();if(l==null)return;try{Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"cmd.exe"),"/k chkdsk "+l+": /f"){UseShellExecute=true,Verb="runas"});}catch{}};

  var mRen=new ToolStripMenuItem(lang=="en"?"Rename":"Yeniden adlandır"){Enabled=active};mRen.Click+=delegate{string l=ActiveLetter();if(l==null)return;RenameVolume(l);};

  var mOpt=new ToolStripMenuItem(lang=="en"?"Optimize & Defragment":"En iyi duruma getir ve birleştir"){Enabled=active};mOpt.Click+=delegate{try{Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"dfrgui.exe")){UseShellExecute=true});}catch{}};

  items.Add(mOpen);items.Add(new ToolStripSeparator());items.Add(mFmt);items.Add(mChk);items.Add(mRen);items.Add(mOpt);

  var mClean=new ToolStripMenuItem(lang=="en"?"Disk Cleanup (cleanmgr)":"Disk Temizleme (cleanmgr)"){Enabled=active};mClean.Click+=delegate{string l=ActiveLetter();if(l==null)return;try{Process.Start(new ProcessStartInfo(System.IO.Path.Combine(Environment.SystemDirectory,"cleanmgr.exe"),"/d "+l+":"){UseShellExecute=true});}catch(Exception ex){AppLog.Record("disk.cleanup_failed",AppLog.Data("Exception",AppLog.ExceptionInfo(ex)));}};

  var mBig=new ToolStripMenuItem(lang=="en"?"Find 10 largest files":"En büyük 10 dosyayı bul"){Enabled=active};mBig.Click+=delegate{if(ActiveLetter()!=null)findLargest();};

  items.Add(new ToolStripSeparator());items.Add(mClean);items.Add(mBig);

 }

 void RenameVolume(string letter){

  using(var dlg=new Form()){

   dlg.Text=lang=="en"?"Rename Volume":"Birim Etiketini Değiştir";dlg.FormBorderStyle=FormBorderStyle.FixedDialog;dlg.StartPosition=FormStartPosition.CenterParent;dlg.MaximizeBox=false;dlg.MinimizeBox=false;dlg.ShowInTaskbar=false;dlg.ClientSize=new Size(360,130);dlg.BackColor=p.Background;dlg.ForeColor=p.Text;

   var lbl=new Label{Text=lang=="en"?"New volume label:":"Yeni birim etiketi:",Location=new Point(16,14),AutoSize=true,ForeColor=p.Text};

   var tb=new TextBox{Text=info.UserLabel??"",Location=new Point(16,38),Width=328,BackColor=p.Surface,ForeColor=p.Text};

   var ok=new GlassButton{Text=lang=="en"?"Save":"Kaydet",DialogResult=DialogResult.OK,Location=new Point(166,80),Size=new Size(84,32),Radius=8};ok.SetPalette(p,true);

   var cancel=new GlassButton{Text=lang=="en"?"Cancel":"İptal",DialogResult=DialogResult.Cancel,Location=new Point(260,80),Size=new Size(84,32),Radius=8};cancel.SetPalette(p,false);

   dlg.Controls.AddRange(new Control[]{lbl,tb,ok,cancel});dlg.AcceptButton=ok;dlg.CancelButton=cancel;

   if(dlg.ShowDialog(owner())==DialogResult.OK){

    string safe=(tb.Text??"").Replace("'","''");

    try{string rscript="Set-Volume -DriveLetter '"+letter+"' -NewFileSystemLabel '"+safe+"' -ErrorAction Stop";string renc=Convert.ToBase64String(Encoding.Unicode.GetBytes(rscript));string pexe=System.IO.Path.Combine(Environment.SystemDirectory,"WindowsPowerShell\\v1.0\\powershell.exe");using(Process rp=Process.Start(new ProcessStartInfo{FileName=pexe,Arguments="-NoLogo -NoProfile -NonInteractive -EncodedCommand "+renc,UseShellExecute=true,Verb="runas",WindowStyle=ProcessWindowStyle.Hidden})){if(rp==null||!rp.WaitForExit(30000))throw new Exception("Rename timed out.");if(rp.ExitCode!=0)throw new Exception("Set-Volume failed with exit code "+rp.ExitCode+".");}info.UserLabel=tb.Text;renamed();}catch(Exception ex){try{MessageBox.Show(owner(),"Could not rename volume: "+ex.Message,"Disk Switcher",MessageBoxButtons.OK,MessageBoxIcon.Warning);}catch{}}

   }

  }

 }

}

internal sealed class DiskCard:Panel {

 ContextMenuStrip contextMenu;readonly DiskInfo info;internal DiskInfo Info{get{return info;}}readonly Label name=new Label(),details=new Label(),state=new Label();readonly GlassButton action=new GlassButton();readonly Timer hoverTimer=new Timer();int hover=0;bool over=false;Palette p;string lang;public event Action<DiskInfo> ToggleRequested,LargestFilesRequested;

 internal DiskCard(DiskInfo d,string language,Palette palette){info=d;lang=language;p=palette;Height=100;Margin=new Padding(0,0,0,9);BackColor=Color.Transparent;SetStyle(ControlStyles.UserPaint|ControlStyles.AllPaintingInWmPaint|ControlStyles.OptimizedDoubleBuffer|ControlStyles.ResizeRedraw|ControlStyles.SupportsTransparentBackColor,true);

 name.AutoSize=false;name.Location=new Point(72,11);name.Size=new Size(350,25);name.Font=new Font("Segoe UI Semibold",11F,FontStyle.Bold);name.Text=String.IsNullOrWhiteSpace(d.UserLabel)?(String.IsNullOrWhiteSpace(d.Name)?"Disk "+d.Number:d.Name):d.UserLabel+"  ·  "+d.Name;name.BackColor=Color.Transparent;Controls.Add(name);

 name.DoubleClick += (s,e)=>DiskActions.OpenFolder(info);

 details.AutoSize=false;details.Location=new Point(72,39);details.Size=new Size(390,24);details.Font=new Font("Segoe UI",9F);details.BackColor=Color.Transparent;Controls.Add(details);

 state.AutoSize=false;state.TextAlign=ContentAlignment.MiddleRight;state.Size=new Size(128,22);state.Anchor=AnchorStyles.Top|AnchorStyles.Right;state.Location=new Point(Width-150,10);state.Font=new Font("Firjar",8.5F,FontStyle.Bold);state.BackColor=Color.Transparent;Controls.Add(state);

 action.Size=new Size(128,32);action.Anchor=AnchorStyles.Top|AnchorStyles.Right;action.Location=new Point(Width-150,44);action.Font=new Font("Firjar",9F,FontStyle.Regular);action.Radius=10;action.Click+=delegate{if(ToggleRequested!=null)ToggleRequested(info);};action.Visible=!d.Protected;Controls.Add(action);Resize+=delegate{state.Location=new Point(ClientSize.Width-150,10);action.Location=new Point(ClientSize.Width-150,44);details.Width=Math.Max(180,ClientSize.Width-242);name.Width=Math.Max(180,ClientSize.Width-242);};

  hoverTimer.Interval=20;hoverTimer.Tick+=delegate{int target=over?100:0;if(hover==target){hoverTimer.Stop();return;}hover+=over?20:-20;if(hover<0)hover=0;if(hover>100)hover=100;Invalidate();};WireHover(this);foreach(Control c in Controls)WireHover(c);

  Apply(p,lang);

  this.MouseDoubleClick += (s,e)=>{if(e.Button==MouseButtons.Left)DiskActions.OpenFolder(info);};

  BuildContextMenu();}

 void BuildContextMenu(){

  if(contextMenu!=null){try{contextMenu.Dispose();}catch{}contextMenu=null;}var cm=contextMenu=new ContextMenuStrip();cm.Renderer=new MenuRenderer(p);

  new DiskActions(info,lang,p,delegate{return FindForm();},delegate{if(LargestFilesRequested!=null)LargestFilesRequested(info);},delegate{name.Text=String.IsNullOrWhiteSpace(info.UserLabel)?(String.IsNullOrWhiteSpace(info.Name)?"Disk "+info.Number:info.Name):info.UserLabel+"  ·  "+info.Name;}).AddTo(cm.Items);

  this.ContextMenuStrip=cm;foreach(Control c in Controls)c.ContextMenuStrip=cm;

 }

 void WireHover(Control c){c.MouseEnter+=delegate{over=true;hoverTimer.Start();};c.MouseLeave+=delegate{Point q=PointToClient(Cursor.Position);if(!ClientRectangle.Contains(q)){over=false;hoverTimer.Start();}};}

 internal void SetEnabled(bool value){action.Enabled=value;}

 internal void SetToolTip(ToolTip tip){if(tip==null)return;if(info.Removable)tip.SetToolTip(action,lang=="en"?"Safely ejects through Windows. Bring online rescans and enables the device.":"Windows ile güvenle çıkarır. Çevrimiçi yap aygıtı yeniden etkinleştirip tarar.");else tip.SetToolTip(action,lang=="en"?(info.Offline?"Brings this disk online so its volumes can be accessed.":"Takes this disk offline so Windows cannot access its volumes."):(info.Offline?"Diski çevrimiçi yapar; bölümlerine erişilebilir.":"Diski çevrimdışı yapar; Windows bölümlerine erişemez."));}

 internal int DiskNumber{get{return info.Number;}}

 internal void UpdateSpeeds(double read,double write){if(info.Offline||info.Ejected||info.Size<=0||(info.ReadSpeed==read&&info.WriteSpeed==write))return;info.ReadSpeed=read;info.WriteSpeed=write;Invalidate();}


 internal void Apply(Palette palette,string language){p=palette;lang=language;name.ForeColor=p.Text;details.ForeColor=p.Secondary;state.ForeColor=(info.Offline||info.Ejected)?p.Secondary:p.Success;string brand=String.IsNullOrEmpty(info.Brand)?(lang=="en"?"Unknown brand":"Marka bilinmiyor"):info.Brand;string bus=String.IsNullOrEmpty(info.Bus)?(lang=="en"?"Storage":"Depolama"):info.Bus;string size=(info.Size/1000000000.0).ToString("0.#",System.Globalization.CultureInfo.InvariantCulture)+" GB";string letters=String.IsNullOrEmpty(info.LetterText)?(lang=="en"?"No drive letter":"Sürücü harfi yok"):info.LetterText;string removable=info.Removable?(lang=="en"?"  ·  Removable media":"  ·  Çıkarılabilir ortam"):"";details.Text=String.Format("Disk {0}  ·  {1}  ·  {2}  ·  {3}  ·  {4}{5}",info.Number,brand,bus,size,letters,removable);state.Text=(info.Offline||info.Ejected)?(lang=="en"?"OFFLINE":"ÇEVRİMDIŞI"):(lang=="en"?"ONLINE":"ÇEVRİMİÇİ");action.Text=info.Removable?((info.Ejected||info.Offline)?(lang=="en"?"Bring online":"Çevrimiçi yap"):(lang=="en"?"Eject":"Çıkar")):(info.Offline?(lang=="en"?"Bring online":"Çevrimiçi yap"):(lang=="en"?"Take offline":"Çevrimdışı yap"));action.SetPalette(p,info.Offline||info.Ejected,!info.Offline&&!info.Ejected);BuildContextMenu();Invalidate();}

 protected override void OnPaintBackground(PaintEventArgs e){base.OnPaintBackground(e);if(Width<4||Height<4)return;e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;Rectangle card=new Rectangle(0,0,Width-1,Height-1);if(p.Liquid){Form f=FindForm();if(f!=null&&Backdrop.Sharp!=null){Point o=PointToScreen(Point.Empty);Point fo=f.PointToScreen(Point.Empty);e.Graphics.DrawImage(Backdrop.Sharp,new Rectangle(fo.X-o.X,fo.Y-o.Y,Backdrop.Sharp.Width,Backdrop.Sharp.Height));}using(var tb=new SolidBrush(Color.FromArgb(16,255,255,255)))using(var pathT=RR(card,p.CardRadius))e.Graphics.FillPath(tb,pathT);}else{Color top=Mix(p.GlassTop,p.Hover,hover/140f);Color bot=Mix(p.GlassBottom,p.Hover,hover/160f);using(var b=new LinearGradientBrush(ClientRectangle,top,bot,90f))using(var path=RR(card,p.CardRadius))e.Graphics.FillPath(b,path);}Color edge=hover==0?p.Border:Mix(p.Border,p.Accent,hover/150f);using(var pen=new Pen(edge))using(var path=RR(card,p.CardRadius))e.Graphics.DrawPath(pen,path);using(var sp=new Pen(p.Specular))e.Graphics.DrawLine(sp,14,1,Width-15,1);}

 protected override void OnPaint(PaintEventArgs e){base.OnPaint(e);e.Graphics.SmoothingMode=SmoothingMode.AntiAlias;Color c=(info.Offline||info.Ejected)?p.Secondary:p.Success;using(var sh=new SolidBrush(Color.FromArgb(45,0,0,0)))e.Graphics.FillEllipse(sh,18,29,36,36);using(var orb=new LinearGradientBrush(new Rectangle(17,27,36,36),Color.FromArgb(255,Math.Min(255,c.R+40),Math.Min(255,c.G+40),Math.Min(255,c.B+40)),Color.FromArgb(255,Math.Max(0,c.R-40),Math.Max(0,c.G-40),Math.Max(0,c.B-40)),135f))e.Graphics.FillEllipse(orb,17,27,36,36);using(var core=new SolidBrush(p.Surface))e.Graphics.FillEllipse(core,26,36,18,18);using(var rim=new Pen(Color.FromArgb(140,255,255,255),1.4F))e.Graphics.DrawArc(rim,18,28,34,34,200,140);using(var pen=new Pen(c,2.6F)){pen.StartCap=LineCap.Round;pen.EndCap=LineCap.Round;e.Graphics.DrawArc(pen,24,34,22,22,215,290);}

 DrawUsageBar(e.Graphics);

 DrawSpeedText(e.Graphics);

 }

 void DrawUsageBar(Graphics g){if(info.Size<=0||info.Offline||info.Ejected)return;int barX=72;int barY=65;int barW=Math.Max(100,(int)(Width*0.5f));int barH=8;float pct=(float)Math.Max(0,Math.Min(1,info.UsedPercent/100.0));using(var path=RR(new Rectangle(barX,barY,barW,barH),4)){using(var bg=new SolidBrush(Color.FromArgb(60,0,0,0)))g.FillPath(bg,path);int fillW=(int)(barW*pct);if(fillW>0){using(var fillPath=RR(new Rectangle(barX,barY,fillW,barH),4)){Color fillColor=info.UsedPercent>90?p.Danger:(info.UsedPercent>70?Color.FromArgb(255,200,120):p.Success);using(var fillBrush=new LinearGradientBrush(new Rectangle(barX,barY,fillW,barH),Color.FromArgb(255,Math.Min(255,fillColor.R+30),Math.Min(255,fillColor.G+30),Math.Min(255,fillColor.B+30)),fillColor,90f))g.FillPath(fillBrush,fillPath);}}using(var pen=new Pen(Color.FromArgb(80,255,255,255)))g.DrawPath(pen,path);}using(var sf=new StringFormat{Alignment=StringAlignment.Far,LineAlignment=StringAlignment.Center}){string pctText=info.UsedPercent.ToString("0.#")+"%";using(var fnt=new Font("Segoe UI",7F))using(var br=new SolidBrush(p.Secondary))g.DrawString(pctText,fnt,br,new Rectangle(barX+barW+5,barY-1,50,barH+2),sf);}}

 void DrawSpeedText(Graphics g){if(info.Size<=0||info.Offline||info.Ejected)return;int x=72;int y=76;string speedText=info.SpeedText;using(var sf=new StringFormat{Alignment=StringAlignment.Near,LineAlignment=StringAlignment.Center}){using(var fnt=new Font("Segoe UI",7.5F))using(var br=new SolidBrush(p.Secondary))g.DrawString(speedText,fnt,br,new Rectangle(x,y,Width-x-160,18),sf);}}

 static Color Mix(Color a,Color b,float t){t=Math.Max(0,Math.Min(1,t));return Color.FromArgb((int)(a.A+(b.A-a.A)*t),(int)(a.R+(b.R-a.R)*t),(int)(a.G+(b.G-a.G)*t),(int)(a.B+(b.B-a.B)*t));}

 internal static GraphicsPath RR(Rectangle r,int n){n=Math.Max(0,Math.Min(n,Math.Min(r.Width,r.Height)/2));var x=new GraphicsPath();int d=n*2;x.AddArc(r.X,r.Y,d,d,180,90);x.AddArc(r.Right-d,r.Y,d,d,270,90);x.AddArc(r.Right-d,r.Bottom-d,d,d,0,90);x.AddArc(r.X,r.Bottom-d,d,d,90,90);x.CloseFigure();return x;}

 protected override void Dispose(bool disposing){if(disposing){hoverTimer.Dispose();if(contextMenu!=null)contextMenu.Dispose();try{name.Font.Dispose();}catch{}try{details.Font.Dispose();}catch{}try{state.Font.Dispose();}catch{}try{action.Font.Dispose();}catch{}}base.Dispose(disposing);}

}








