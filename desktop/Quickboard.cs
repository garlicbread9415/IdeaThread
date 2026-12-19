using System;
using System.IO;
using System.Drawing;
using System.Reflection;
using System.Windows.Forms;
using System.Threading;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
[assembly: AssemblyTitle("IdeaThread")]
[assembly: AssemblyProduct("IdeaThread")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Program {
    internal static byte[] Resource(string name) {
        using (var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(name))
        using (var buf = new MemoryStream()) {
            stream.CopyTo(buf);
            return buf.ToArray();
        }
    }
    static Assembly Resolve(object sender, ResolveEventArgs e) {
        var name = new AssemblyName(e.Name).Name;
        if (name != "Microsoft.Web.WebView2.Core" && name != "Microsoft.Web.WebView2.WinForms") return null;
        return Assembly.Load(Resource(name+".dll"));
    }
    [STAThread]
    static void Main(string[] args) {
        AppDomain.CurrentDomain.AssemblyResolve += Resolve;
        bool test = args.Length==1 && args[0]=="--self-test";
        bool created;
        using (var guard = new Mutex(true, test ? "Local\\QuickboardSelfTest" : "Local\\QuickboardDesktop.v1",out created)) {
            if (!created) { if(!test)MessageBox.Show("IdeaThread is already open.", "IdeaThread"); return; }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try { Run(test); }
            catch(Exception e) { Fail(test,e); }
        }
    }
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static void Run(bool test) {
        var root = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            test ? "Quickboard-Test" : "Quickboard");
        string runtime = Path.Combine(root,"Runtime","1.0.2903.40");
        Directory.CreateDirectory(runtime);
        foreach(var file in new[]{"WebView2Loader.dll","LICENSE.txt","NOTICE.txt"})
            File.WriteAllBytes(Path.Combine(runtime,file),Resource(file));
        CoreWebView2Environment.SetLoaderDllFolderPath(runtime);
        Application.Run(new Board(root,test));
    }
    internal static void Fail(bool test,Exception ex) {
        Environment.ExitCode=1;
        if(test)File.WriteAllText("quickboard-test.log",ex.ToString());
        else MessageBox.Show("IdeaThread could not start. Check that Microsoft Edge WebView2 Runtime is installed.\n\n"+ex.Message,"IdeaThread",MessageBoxButtons.OK,MessageBoxIcon.Error);
    }
}
sealed class Board : Form {
    readonly WebView2 view = new WebView2();
    readonly bool test;
    readonly string root;
    bool ready, closing;
    int pass;
    const string url="https://quickboard.local/index.html";
    public Board(string folder,bool selfTest) {
        root=folder;test=selfTest;
        Text="IdeaThread";
        Icon=Icon.ExtractAssociatedIcon(Application.ExecutablePath);
        StartPosition=FormStartPosition.CenterScreen;
        Size=new Size(1200,800);
        MinimumSize=new Size(440,420);
        if(test){Opacity=0;ShowInTaskbar=false;}
        view.Dock=DockStyle.Fill;
        Controls.Add(view);
        Shown+=Start;
        FormClosing+=SaveOnClose;
    }
    async void Start(object sender,EventArgs args) {
        try {
            var env=await CoreWebView2Environment.CreateAsync(null,Path.Combine(root,"Profile"));
            await view.EnsureCoreWebView2Async(env);
            var core=view.CoreWebView2;
            core.Settings.AreBrowserAcceleratorKeysEnabled=false;
            core.Settings.AreDefaultContextMenusEnabled=false;
            core.Settings.IsZoomControlEnabled=false;
            core.Settings.IsStatusBarEnabled=false;
            core.Settings.IsWebMessageEnabled=false;
            core.Settings.IsSwipeNavigationEnabled=false;
            core.NewWindowRequested+=(s,e)=>e.Handled=true;
            core.NavigationStarting+=(s,e)=>e.Cancel=e.Uri!=url;
            core.AddWebResourceRequestedFilter("https://quickboard.local/*",CoreWebView2WebResourceContext.All);
            core.WebResourceRequested+=(s,e)=>{
                if(e.Request.Uri==url) e.Response=env.CreateWebResourceResponse(new MemoryStream(Program.Resource("index.html")),200,"OK",
                    "Content-Type: text/html; charset=utf-8\r\nCache-Control: no-store\r\nContent-Security-Policy: default-src 'none'; script-src 'unsafe-inline'; style-src 'unsafe-inline'; img-src blob: data:; connect-src 'none'");
                else e.Response=env.CreateWebResourceResponse(null,404,"Not Found","");
            };
            core.DocumentTitleChanged+=(s,e)=>Text=core.DocumentTitle;
            core.NavigationCompleted+=Loaded;
            if(test)await core.AddScriptToExecuteOnDocumentCreatedAsync("window.quickboardSelfTest=true");
            core.Navigate(url);
        } catch(Exception e){Program.Fail(test,e);Close();}
    }
    async void Loaded(object sender,CoreWebView2NavigationCompletedEventArgs e) {
        try {
            if(!e.IsSuccess)throw new Exception(e.WebErrorStatus.ToString());
            var core=view.CoreWebView2;
            if(await core.ExecuteScriptAsync("typeof currentBoard==='function' && !!currentBoard() && c.width>0")!="true")
                throw new Exception("The board did not initialize.");
            ready=true;view.Focus();
            if(!test)return;
            if(pass++==0){
                string r=await core.ExecuteScriptAsync("(()=>{type(null,{x:200,y:210});input.value='Desktop smoke test';syncText();finish();return items.at(-1).text})()");
                if(r!="\"Desktop smoke test\"")throw new Exception("Editing failed: "+r);
                core.Reload();return;
            }
            var result=await core.ExecuteScriptAsync("(()=>{openHub('Files');hub.close();openWheel('tool');closeWheel();return items.at(-1).text==='Desktop smoke test' && !!indexedDB && !!crypto.randomUUID})()");
            if(result!="true")throw new Exception("Reload failed: "+result);
            File.WriteAllText("quickboard-test.log","PASS: embedded board, text, local save, reload, file menu, wheel");
            Close();
        }catch(Exception ex){Program.Fail(test,ex);ready=false;Close();}
    }
    async void SaveOnClose(object sender,FormClosingEventArgs e) {
        if(!ready||test)return;
        e.Cancel=true;
        if(closing)return;
        closing=true;
        try{
            if(await view.CoreWebView2.ExecuteScriptAsync("(()=>{finish();return storeBoard()})()")!="true")
                throw new Exception("Save failed.");
        }catch{
            if(MessageBox.Show("The board could not be saved. Close anyway?","IdeaThread",MessageBoxButtons.YesNo,MessageBoxIcon.Warning,MessageBoxDefaultButton.Button2)!=DialogResult.Yes){closing=false;return;}
        }
        ready=false;Close();
    }
}



