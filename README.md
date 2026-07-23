# GBA Web Emulator (ASP.NET Core MVC)

Site em ASP.NET Core MVC (.NET 8) que permite carregar ROMs próprias (.gba, .gbc, .gb)
e jogá-las diretamente no browser, usando o [EmulatorJS](https://emulatorjs.org)
(motor open-source, core mGBA compilado para WebAssembly, carregado via CDN).

## ⚠️ Aviso legal

Este projeto **não inclui, não distribui e não disponibiliza nenhuma ROM comercial**
(ex: Pokémon Fire Red, etc). É apenas a infraestrutura (upload + player).

Carregar e jogar ROMs de jogos que não possuis (ou que não tens direito legal de usar,
ex: um dump feito por ti a partir de um cartucho original que compraste) pode
constituir violação de direitos de autor, consoante a legislação do teu país.
A responsabilidade pelo conteúdo carregado é inteiramente tua.

## Como correr o projeto

Pré-requisitos: [.NET 8 SDK](https://dotnet.microsoft.com/download) instalado.

```bash
cd GbaWebEmulator
dotnet restore
dotnet run
```

Depois abre o browser em `http://localhost:5080` (ou a porta indicada na consola).

### No Visual Studio Code

1. Abre a pasta `GbaWebEmulator` no VS Code.
2. Instala a extensão **C# Dev Kit** (ou "C#" da Microsoft), se ainda não tiveres.
3. No terminal integrado: `dotnet run` (ou usa o "Run and Debug" do VS Code, F5).
4. O browser deve abrir automaticamente (`launchBrowser: true` no `launchSettings.json`).

## Como usar

1. Vai a **Carregar ROM** e escolhe um ficheiro `.gba`, `.gbc` ou `.gb` que possuis legalmente.
2. Volta à **Biblioteca**, clica **▶ Jogar**.
3. O EmulatorJS carrega o core do WebAssembly via CDN e corre a ROM no browser.

## Estrutura do projeto

```
GbaWebEmulator/
├── Controllers/
│   ├── HomeController.cs      # redireciona para a biblioteca / página de erro
│   └── GamesController.cs     # listar, upload, jogar e apagar ROMs
├── Models/
│   └── RomFile.cs
├── Views/
│   ├── Games/
│   │   ├── Index.cshtml       # biblioteca de ROMs
│   │   ├── Upload.cshtml      # formulário de upload
│   │   └── Play.cshtml        # player (EmulatorJS)
│   ├── Home/Error.cshtml
│   └── Shared/_Layout.cshtml
├── wwwroot/
│   ├── css/site.css
│   └── roms/                  # ROMs carregadas ficam aqui (ignoradas pelo git)
├── Program.cs
├── appsettings.json
└── GbaWebEmulator.csproj
```

## Possíveis melhorias

- Autenticação (ASP.NET Core Identity) para que cada utilizador só veja as suas ROMs.
- Guardar "save states" do jogo (o EmulatorJS já suporta isto no browser via IndexedDB).
- Suporte a outros sistemas (NES, SNES, Mega Drive) — basta mudar `EJS_core` na view `Play.cshtml`.
- Base de dados (EF Core) em vez de ler a pasta `wwwroot/roms` diretamente.
