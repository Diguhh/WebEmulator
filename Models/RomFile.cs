namespace GbaWebEmulator.Models;

public class RomFile
{
    public string FileName { get; set; } = string.Empty;
    public long SizeInBytes { get; set; }
    public DateTime UploadedAt { get; set; }

    public string SizeDisplay => SizeInBytes < 1024 * 1024
        ? $"{SizeInBytes / 1024.0:0.0} KB"
        : $"{SizeInBytes / 1024.0 / 1024.0:0.0} MB";
}
