using GbaWebEmulator.Models;
using Microsoft.AspNetCore.Mvc;

namespace GbaWebEmulator.Controllers;

public class GamesController : Controller
{
    // Extensões de ROM aceites (GBA / GBC / GB).
    private static readonly string[] AllowedExtensions = { ".gba", ".gbc", ".gb" };
    private readonly string _romsFolder;
    private readonly ILogger<GamesController> _logger;

    public GamesController(IWebHostEnvironment env, ILogger<GamesController> logger)
    {
        _logger = logger;
        _romsFolder = Path.Combine(env.WebRootPath, "roms");
        Directory.CreateDirectory(_romsFolder);
    }

    // GET /Games -> lista as ROMs já carregadas
    public IActionResult Index()
    {
        var roms = Directory.GetFiles(_romsFolder)
            .Where(f => AllowedExtensions.Contains(Path.GetExtension(f).ToLowerInvariant()))
            .Select(f =>
            {
                var info = new FileInfo(f);
                return new RomFile
                {
                    FileName = info.Name,
                    SizeInBytes = info.Length,
                    UploadedAt = info.LastWriteTimeUtc
                };
            })
            .OrderBy(r => r.FileName)
            .ToList();

        return View(roms);
    }

    // GET /Games/Upload
    public IActionResult Upload() => View();

    // POST /Games/Upload
    [HttpPost]
    [ValidateAntiForgeryToken]
    [RequestSizeLimit(64 * 1024 * 1024)]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        if (file == null || file.Length == 0)
        {
            ModelState.AddModelError("", "Escolhe um ficheiro de ROM válido.");
            return View();
        }

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
        {
            ModelState.AddModelError("", $"Extensão não suportada ({extension}). Usa .gba, .gbc ou .gb.");
            return View();
        }

        // Sanitiza o nome do ficheiro para evitar path traversal
        var safeName = Path.GetFileName(file.FileName);
        var destination = Path.Combine(_romsFolder, safeName);

        using (var stream = new FileStream(destination, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        _logger.LogInformation("ROM carregada: {FileName} ({Size} bytes)", safeName, file.Length);

        TempData["Mensagem"] = $"'{safeName}' carregada com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    // GET /Games/Play?fileName=jogo.gba
    public IActionResult Play(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName))
            return RedirectToAction(nameof(Index));

        var safeName = Path.GetFileName(fileName); // evita path traversal
        var fullPath = Path.Combine(_romsFolder, safeName);

        if (!System.IO.File.Exists(fullPath))
        {
            TempData["Mensagem"] = "Ficheiro não encontrado.";
            return RedirectToAction(nameof(Index));
        }

        ViewBag.RomUrl = $"/roms/{Uri.EscapeDataString(safeName)}";
        ViewBag.RomName = safeName;
        return View();
    }

    // POST /Games/Delete
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Delete(string fileName)
    {
        var safeName = Path.GetFileName(fileName);
        var fullPath = Path.Combine(_romsFolder, safeName);

        if (System.IO.File.Exists(fullPath))
        {
            System.IO.File.Delete(fullPath);
            TempData["Mensagem"] = $"'{safeName}' removida.";
        }

        return RedirectToAction(nameof(Index));
    }
}