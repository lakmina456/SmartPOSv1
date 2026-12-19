# Windows OCR for every rendered page. Not app code.
$ErrorActionPreference = "Stop"
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$null = [Windows.Media.Ocr.OcrEngine, Windows.Foundation, ContentType = WindowsRuntime]
$null = [Windows.Graphics.Imaging.BitmapDecoder, Windows.Foundation, ContentType = WindowsRuntime]
$null = [Windows.Storage.StorageFile, Windows.Foundation, ContentType = WindowsRuntime]
$null = [Windows.Storage.Streams.IRandomAccessStream, Windows.Foundation, ContentType = WindowsRuntime]

function Await-WinRt($op, [Type]$resultType) {
    $asTaskGeneric = [System.WindowsRuntimeSystemExtensions].GetMethods() |
        Where-Object { $_.Name -eq "AsTask" -and $_.IsGenericMethod -and $_.GetParameters().Count -eq 1 -and $_.GetParameters()[0].ParameterType.Name -eq "IAsyncOperation``1" } |
        Select-Object -First 1
    $asTask = $asTaskGeneric.MakeGenericMethod($resultType)
    $task = $asTask.Invoke($null, @($op))
    $task.Wait()
    return $task.Result
}

$engine = [Windows.Media.Ocr.OcrEngine]::TryCreateFromUserProfileLanguages()
if (-not $engine) { throw "No OCR engine" }

$root = "f:\work\SaaS\SmartPOSv1\SmartPOSv1\reports\reference-docs2-extract"
$pagesRoot = Join-Path $root "pages"
$ocrRoot = Join-Path $root "ocr"
New-Item -ItemType Directory -Force -Path $ocrRoot | Out-Null

$folders = Get-ChildItem $pagesRoot -Directory | Sort-Object Name
$i = 0
foreach ($folder in $folders) {
    $i++
    $outFile = Join-Path $ocrRoot ($folder.Name + ".txt")
    if ((Test-Path $outFile) -and ((Get-Item $outFile).Length -gt 20)) { continue }
    $sb = New-Object System.Text.StringBuilder
    $jpgs = Get-ChildItem $folder.FullName -Filter "*.jpg" | Sort-Object Name
    foreach ($jpg in $jpgs) {
        [void]$sb.AppendLine(("===== " + $jpg.BaseName + " ====="))
        try {
            $file = Await-WinRt ([Windows.Storage.StorageFile]::GetFileFromPathAsync($jpg.FullName)) ([Windows.Storage.StorageFile])
            $stream = Await-WinRt ($file.OpenAsync([Windows.Storage.FileAccessMode]::Read)) ([Windows.Storage.Streams.IRandomAccessStream])
            $decoder = Await-WinRt ([Windows.Graphics.Imaging.BitmapDecoder]::CreateAsync($stream)) ([Windows.Graphics.Imaging.BitmapDecoder])
            $bitmap = Await-WinRt ($decoder.GetSoftwareBitmapAsync()) ([Windows.Graphics.Imaging.SoftwareBitmap])
            $result = Await-WinRt ($engine.RecognizeAsync($bitmap)) ([Windows.Media.Ocr.OcrResult])
            [void]$sb.AppendLine($result.Text)
            $stream.Dispose()
        } catch {
            [void]$sb.AppendLine(("OCR_ERROR: " + $_.Exception.Message))
        }
    }
    [IO.File]::WriteAllText($outFile, $sb.ToString(), [Text.UTF8Encoding]::new($false))
    if ($i % 20 -eq 0) { Write-Output ("ocr folders " + $i + "/" + $folders.Count) }
}
Write-Output ("ocr done folders=" + $folders.Count)
