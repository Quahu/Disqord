param(
    [Parameter(Mandatory)]
    [string] $SourceFile,

    [Parameter(Mandatory)]
    [string] $DestinationFile
)

$ErrorActionPreference = 'Stop'

$document = [System.Text.Json.JsonDocument]::Parse([System.IO.File]::ReadAllText($SourceFile))
$writerOptions = [System.Text.Json.JsonWriterOptions]@{
    Encoder = [System.Text.Encodings.Web.JavaScriptEncoder]::UnsafeRelaxedJsonEscaping
}

$temporaryFile = "$DestinationFile.tmp"
$destination = [System.IO.File]::Create($temporaryFile)
$compressor = [System.IO.Compression.GZipStream]::new($destination, [System.IO.Compression.CompressionLevel]::Optimal)
$writer = [System.Text.Json.Utf8JsonWriter]::new($compressor, $writerOptions)
$document.WriteTo($writer)
$writer.Dispose()
$compressor.Dispose()
$document.Dispose()

Move-Item -LiteralPath $temporaryFile -Destination $DestinationFile -Force
