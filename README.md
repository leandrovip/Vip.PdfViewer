# Vip.PdfViewer

Pacote com as dlls utilizadas para visualizar e imprimir PDF nos projetos WinForms da VIP, compatível com Windows 7 ou superior.

| Arquivo | Origem | Licença |
| --- | --- | --- |
| `PdfiumViewer.dll` | [PdfiumViewer 2.13.0](https://github.com/pvginkel/PdfiumViewer) | Apache 2.0 |
| `pdfium.dll` (x86) | [PdfiumViewer.Native.x86.no_v8-no_xfa 2018.4.8.256](https://www.nuget.org/packages/PdfiumViewer.Native.x86.no_v8-no_xfa) | BSD 3-Clause |

Todos os direitos são dos respectivos autores. As licenças estão na pasta `files` e acompanham o pacote.

## Requisitos

- .NET Framework 4.8
- Aplicação executando em **32 bits**: `PlatformTarget` `x86`, ou `AnyCPU` com `Prefer32Bit`

## Instalação

```powershell
Install-Package Vip.PdfViewer
```

O pacote referencia a `PdfiumViewer.dll` e copia a `pdfium.dll` para a pasta de saída do projeto. Na distribuição, mantenha as duas na mesma pasta.

## Como usar

Adicione um `PdfiumViewer.PdfRenderer` ao formulário:

```csharp
var documento = PdfDocument.Load(stream); // ou PdfDocument.Load(@"C:\pasta\arquivo.pdf")
pdfRenderer.Load(documento);

pdfRenderer.Page = 0;                              // página, a partir de zero
pdfRenderer.ZoomIn();                              // zoom
pdfRenderer.ZoomMode = PdfViewerZoomMode.FitWidth; // ajuste à largura

using (var impressao = documento.CreatePrintDocument(PdfPrintMode.CutMargin)) // tamanho real
    impressao.Print();
```

- **Stream:** deve ficar aberto enquanto o documento estiver em uso.
- **Arquivo:** fica bloqueado enquanto o documento estiver em uso. Para evitar o bloqueio, leia o arquivo para um `MemoryStream`.
- Ao descartar o documento (`Dispose`), o stream é fechado e o arquivo é liberado.

O exemplo completo está em `src/Vip.PdfViewer.Demo`.

## Atenção

- A `pdfium.dll` original não tem número de versão. Incluímos nela o recurso de versão `2018.4.8.256`, sem alterar o código, porque o atualizador do VipERP baixaria de novo, a cada verificação, uma dll sem versão. Mantenha isso se trocar o arquivo.
- Não substitua a `pdfium.dll` por outra versão: o PdfiumViewer 2.13 usa funções que existem somente nesta compilação, e as versões recentes não funcionam no Windows 7.
- Os dois projetos de origem não recebem mais atualizações. Prefira usar com PDFs gerados pelo próprio sistema.

## Gerar o pacote

```powershell
cd nuget
nuget pack Vip.PdfViewer.nuspec
```

O demo restaura o pacote da pasta `nuget`, então gere o pacote antes de compilar a solução `src/Vip.PdfViewer.Demo.sln`.

## Publicação

O repositório de origem é o Gitea, com mirror no GitHub. A publicação no nuget.org é manual, pelo workflow **Publish NuGet.org** (`.github/workflows/nuget.yml`) no GitHub, usando Trusted Publishing. A versão publicada é `1.0.<número da execução>`; a `1.0.0` do nuspec é usada somente no demo local.
