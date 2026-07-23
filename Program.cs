var builder = WebApplication.CreateBuilder(args);

// Adiciona os serviços do MVC (Controllers + Views)
builder.Services.AddControllersWithViews();

// Limite de tamanho do upload (ROMs de GBA raramente passam de 32MB, mas deixamos margem)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 64 * 1024 * 1024; // 64 MB
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

// O middleware de ficheiros estáticos só serve extensões conhecidas por padrão.
// .gba/.gbc/.gb não são tipos reconhecidos, por isso adicionamos os mapeamentos manualmente.
var contentTypeProvider = new Microsoft.AspNetCore.StaticFiles.FileExtensionContentTypeProvider();
contentTypeProvider.Mappings[".gba"] = "application/octet-stream";
contentTypeProvider.Mappings[".gbc"] = "application/octet-stream";
contentTypeProvider.Mappings[".gb"] = "application/octet-stream";

app.UseStaticFiles(new Microsoft.AspNetCore.Builder.StaticFileOptions
{
    ContentTypeProvider = contentTypeProvider
});

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();