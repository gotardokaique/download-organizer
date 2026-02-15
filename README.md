# 📂 Download Organizer (.NET 8)

Organiza automaticamente arquivos de um diretório (ex: Downloads ou Documents) por tipo, criando apenas as pastas necessárias e movendo os arquivos com segurança.

Simples. Funcional. Multiplataforma (Linux e Windows).

---

# 🚀 O que faz

✅ Menu interativo no terminal  
✅ Prévia antes de mover arquivos  
✅ Confirmação manual  
✅ Criação dinâmica de pastas (somente quando necessário)  
✅ Ignora arquivos temporários (.part, .crdownload, .tmp)  
✅ Evita sobrescrita automática (`arquivo (2).pdf`)  
✅ Estrutura modular e separação de responsabilidades

---

# 🧠 Como funciona

1️⃣ Você escolhe o diretório (Downloads, Documents ou custom).  
2️⃣ O sistema analisa os arquivos existentes.  
3️⃣ Exibe uma prévia mostrando quantos arquivos irão para cada pasta.  
4️⃣ Você confirma.  
5️⃣ O sistema cria apenas as pastas necessárias.  
6️⃣ Move os arquivos de forma segura.  
7️⃣ Retorna ao menu principal.

---

# 📁 Estrutura criada (exemplo)

Se existirem:

```
Downloads/
  contrato.pdf
  foto.jpg
  relatorio.docx
```

Após execução:

```
Downloads/
  PDF/
    contrato.pdf
  IMAGES/
    foto.jpg
  DOCS/
    relatorio.docx
```

Se `OrganizeByMonth = true`:

```
PDF/
  2026-02/
    contrato.pdf
```

📌 Pastas só são criadas se houver arquivos para aquela categoria.

---

# 🛠 Requisitos

🔹 .NET 8 SDK instalado

Verifique com:

```bash
dotnet --version
```

Se não tiver instalado:
https://dotnet.microsoft.com/download

---

# ▶️ Como executar

Na pasta do projeto:

```bash
dotnet run
```

Menu exibido:

```
1) Organizar Downloads
2) Organizar Documents
3) Organizar diretório customizado
0) Sair
```

O sistema mostrará uma prévia antes de mover qualquer arquivo.

---

# ⚙️ Configuração

Arquivo: `appsettings.json`

```json
{
  "Organizer": {
    "OrganizeByMonth": false,
    "PollDelayMs": 300,
    "MaxWaitMs": 15000,
    "Rules": {
      "PDF": [".pdf"],
      "DOCS": [".doc", ".docx", ".odt", ".rtf", ".txt"],
      "IMAGES": [".png", ".jpg", ".jpeg", ".webp", ".gif", ".svg"],
      "ZIPS": [".zip", ".rar", ".7z", ".tar", ".gz"],
      "INSTALLERS": [".deb", ".rpm", ".AppImage", ".sh"],
      "AUDIO": [".mp3", ".wav", ".flac"],
      "VIDEO": [".mp4", ".mkv", ".avi"]
    }
  }
}
```

Você pode adicionar novas categorias facilmente.

---

# 🏗 Estrutura do Projeto

```
Config/
  OrganizerConfig.cs
  ConfigLoader.cs

Services/
  MenuService.cs
  PreviewService.cs
  OrganizerService.cs

Utils/
  FileUtils.cs

Models/
  PreviewResult.cs
  OrganizeResult.cs

Program.cs
```

🔹 MenuService → Interface de console  
🔹 PreviewService → Geração de prévia  
🔹 OrganizerService → Lógica principal  
🔹 FileUtils → Utilidades de IO  
🔹 ConfigLoader → Leitura de configuração

---

# 📦 Publicar como binário (Linux)

```bash
dotnet publish -c Release -r linux-x64 --self-contained true
```

Executável ficará em:

```
bin/Release/net8.0/linux-x64/publish/
```

Você pode mover para:

```bash
~/.local/bin/
```

E executar com:

```bash
download-organizer
```

---

# 🌍 Compatibilidade

✔ Linux  
✔ Windows  
✔ .NET 8

---

# 📌 Próximos passos

- Argumentos CLI (modo não interativo)
- Modo Watch (monitoramento contínuo)
- Serviço systemd (Linux)
- Agendamento automático (Windows)
