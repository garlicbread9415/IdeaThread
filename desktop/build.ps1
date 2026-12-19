$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$lib="sdk/pkg/lib/net462"
if (!(Test-Path "$lib/Microsoft.Web.WebView2.Core.dll")) {
 New-Item -ItemType Directory -Force sdk | Out-Null
 Invoke-WebRequest https://api.nuget.org/v3-flatcontainer/microsoft.web.webview2/1.0.2903.40/microsoft.web.webview2.1.0.2903.40.nupkg -OutFile sdk/webview.zip
 Expand-Archive sdk/webview.zip sdk/pkg
}
$refs=@()
foreach($file in @("$lib/Microsoft.Web.WebView2.Core.dll","$lib/Microsoft.Web.WebView2.WinForms.dll","sdk/pkg/runtimes/win-x64/native/WebView2Loader.dll")){
 if((Get-AuthenticodeSignature $file).Status -ne "Valid"){throw "Invalid SDK signature $file"}
 $refs+="/resource:$file,$([IO.Path]::GetFileName($file))"
}
Add-Type -AssemblyName System.Drawing
$bmp=New-Object System.Drawing.Bitmap(256,256)
$g=[Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode='AntiAlias'
$mint=New-Object System.Drawing.SolidBrush([Drawing.ColorTranslator]::FromHtml('#6af7aa'))
$g.FillRectangle($mint,48,4,160,248)
$g.FillRectangle($mint,4,48,248,160)
foreach($i in 4,164){foreach($j in 4,164){$g.FillEllipse($mint,$i,$j,88,88)}}
$pen=New-Object Drawing.Pen([Drawing.ColorTranslator]::FromHtml('#103828'),22)
$pen.StartCap='Round'
$pen.EndCap='Round'
$g.DrawBeziers($pen,[Drawing.Point[]]@('38,160','124,5','132,18','86,182','194,17','203,59','167,143','155,178','184,175','219,134'))
$png=New-Object IO.MemoryStream
$bmp.Save($png,[Drawing.Imaging.ImageFormat]::Png)
$ico=New-Object IO.BinaryWriter([IO.File]::Create("$PSScriptRoot/Quickboard.ico"))
$ico.Write([byte[]]@(0,0,1,0,1,0,0,0,0,0,1,0,32,0))
$ico.Write([int]$png.Length)
$ico.Write([int]22)
$ico.Write($png.ToArray())
$ico.Close()
& "$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /target:winexe /platform:x64 /optimize+ /out:../Quickboard.exe /win32icon:Quickboard.ico /win32manifest:app.manifest /reference:System.Windows.Forms.dll /reference:System.Drawing.dll "/reference:$lib/Microsoft.Web.WebView2.Core.dll" "/reference:$lib/Microsoft.Web.WebView2.WinForms.dll" @refs /resource:../index.html,index.html /resource:sdk/pkg/LICENSE.txt,LICENSE.txt /resource:sdk/pkg/NOTICE.txt,NOTICE.txt Quickboard.cs
if($LASTEXITCODE){throw "Build failed"}
