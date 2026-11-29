$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$path=Join-Path (Split-Path -Parent $PSScriptRoot) 'src/WpfKit.Gallery/Assets'
New-Item -ItemType Directory -Force $path | Out-Null
$bmp=[System.Drawing.Bitmap]::new(128,128,[System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g=[System.Drawing.Graphics]::FromImage($bmp)
$g.SmoothingMode=[System.Drawing.Drawing2D.SmoothingMode]::AntiAlias
$bg=[System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml('#182334'))
$accent=[System.Drawing.SolidBrush]::new([System.Drawing.ColorTranslator]::FromHtml('#70A9FF'))
$g.FillRectangle($bg,0,0,128,128)
$g.FillRectangle($accent,20,24,36,36);$g.FillRectangle($accent,72,24,36,36)
$g.FillRectangle($accent,20,76,88,28)
$g.Dispose();$bg.Dispose();$accent.Dispose()
$bmp.Save((Join-Path $path 'Kit.png'),[System.Drawing.Imaging.ImageFormat]::Png)
# DIB ICO, no PNG-only icon.
$writer=[IO.BinaryWriter]::new([IO.File]::Create((Join-Path $path 'Kit.ico')))
try{
 $size=128;$length=40+$size*$size*4+16*$size
 $writer.Write([uint16]0);$writer.Write([uint16]1);$writer.Write([uint16]1)
 $writer.Write([byte]128);$writer.Write([byte]128);$writer.Write([byte]0);$writer.Write([byte]0);$writer.Write([uint16]1);$writer.Write([uint16]32);$writer.Write([uint32]$length);$writer.Write([uint32]22)
 $writer.Write([int]40);$writer.Write([int]128);$writer.Write([int]256);$writer.Write([uint16]1);$writer.Write([uint16]32);$writer.Write([int]0);$writer.Write([int](128*128*4));1..4|ForEach-Object{$writer.Write([int]0)}
 for($y=127;$y -ge 0;$y--){for($x=0;$x -lt 128;$x++){$p=$bmp.GetPixel($x,$y);$writer.Write([byte]$p.B);$writer.Write([byte]$p.G);$writer.Write([byte]$p.R);$writer.Write([byte]$p.A)}}
 $writer.Write([byte[]]([byte[]]::new(16*128)))
}finally{$writer.Dispose();$bmp.Dispose()}
