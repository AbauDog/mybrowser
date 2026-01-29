
# Script to convert transparent PNG to Multi-Size ICO using System.Drawing
add-type -AssemblyName System.Drawing

$inputFile = "icon\notepad.png"
$outputFile = "icon\notepad_new.ico"

# Ensure absolute paths
$currentDir = Get-Location
$inputPath = Join-Path $currentDir $inputFile
$outputPath = Join-Path $currentDir $outputFile

Write-Host "Converting $inputPath to $outputPath"

if (-not (Test-Path $inputPath)) {
    Write-Error "Input file not found: $inputPath"
    exit 1
}

try {
    # Load original image
    $srcImg = [System.Drawing.Image]::FromFile($inputPath)
    
    # Define sizes
    $sizes = @(16, 32, 48, 256)
    
    # Memory stream to build ICO
    $ms = New-Object System.IO.MemoryStream
    
    # 1. Write Header
    # Reserved(2)=0, Type(2)=1(Icon), Count(2)=High(Sizes.Count)
    $writer = New-Object System.IO.BinaryWriter($ms)
    $writer.Write([int16]0)
    $writer.Write([int16]1) 
    $writer.Write([int16]$sizes.Count)

    $offset = 6 + (16 * $sizes.Count) # Header + Entries
    
    $pngBuffers = @()

    # 2. Prepare Images & Write Entries
    foreach ($size in $sizes) {
        # Resize image
        $newBitmap = New-Object System.Drawing.Bitmap($size, $size)
        $g = [System.Drawing.Graphics]::FromImage($newBitmap)
        $g.InterpolationMode = [System.Drawing.Drawing2D.InterpolationMode]::HighQualityBicubic
        $g.DrawImage($srcImg, 0, 0, $size, $size)
        $g.Flush()
        
        # Save as PNG to memory
        $imgMs = New-Object System.IO.MemoryStream
        $newBitmap.Save($imgMs, [System.Drawing.Imaging.ImageFormat]::Png)
        $buffer = $imgMs.ToArray()
        $pngBuffers += , $buffer
        
        $len = $buffer.Length
        
        # Write Directory Entry
        # Width(1), Height(1), Colors(1), Res(1), Planes(2), BPP(2), Size(4), Offset(4)
        $w = if ($size -ge 256) { 0 } else { [byte]$size }
        $h = if ($size -ge 256) { 0 } else { [byte]$size }
        
        $writer.Write([byte]$w)
        $writer.Write([byte]$h)
        $writer.Write([byte]0) # Colors
        $writer.Write([byte]0) # Reserved
        $writer.Write([int16]1) # Planes
        $writer.Write([int16]32) # BPP
        $writer.Write([int32]$len) # Size
        $writer.Write([int32]$offset) # Offset
        
        $offset += $len
        
        $g.Dispose()
        $newBitmap.Dispose()
        $imgMs.Dispose()
    }

    # 3. Write Image Data
    foreach ($buffer in $pngBuffers) {
        $writer.Write($buffer)
    }

    # Save to file
    [System.IO.File]::WriteAllBytes($outputPath, $ms.ToArray())
    
    $writer.Close()
    $ms.Dispose()
    $srcImg.Dispose()

    Write-Host "Success: Created Multi-Size ICO at $outputPath"
}
catch {
    Write-Error "Failed to convert: $_"
    exit 1
}
