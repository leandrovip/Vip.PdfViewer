using System;
using System.Drawing.Printing;
using System.IO;
using System.Windows.Forms;
using PdfiumViewer;

namespace Vip.PdfViewer.Demo
{
    public partial class frmPrincipal : Form
    {
        #region Propriedades

        private PdfDocument _documento;
        private string _nomeArquivo;

        #endregion

        #region Construtores

        public frmPrincipal()
        {
            InitializeComponent();
            cboImpressao.SelectedIndex = 0;
            AtualizarTela();
        }

        #endregion

        #region Métodos

        private void AbrirDocumento(string caminho)
        {
            PdfDocument documento;
            try
            {
                // Lê para a memória para não manter o arquivo bloqueado em disco
                documento = PdfDocument.Load(new MemoryStream(File.ReadAllBytes(caminho)));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"Não foi possível abrir o arquivo.\n\n{ex.Message}", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var anterior = _documento;
            pdfRenderer.Load(documento);
            _documento = documento;
            _nomeArquivo = Path.GetFileName(caminho);
            anterior?.Dispose();

            AtualizarTela();
        }

        private void AtualizarTela()
        {
            var aberto = _documento != null;

            foreach (ToolStripItem item in tspBarra.Items) item.Enabled = aberto || item == btnAbrir;
            lblVazio.Visible = !aberto;
            if (!aberto) return;

            lblArquivo.Text = _nomeArquivo;
            lblTotalPaginas.Text = $"/ {_documento.PageCount}";
            AtualizarPosicao();
        }

        private void AtualizarPosicao()
        {
            if (_documento == null) return;

            if (!txtPagina.Focused) txtPagina.Text = (pdfRenderer.Page + 1).ToString();
            lblZoom.Text = $"{pdfRenderer.Zoom * 100:N0}%";
        }

        private void IrParaPagina(int indice)
        {
            if (_documento == null) return;

            pdfRenderer.Page = Math.Max(0, Math.Min(_documento.PageCount - 1, indice));
            AtualizarPosicao();
        }

        private void Ajustar(PdfViewerZoomMode modo)
        {
            // Zoom 1 equivale ao ajuste exato do modo escolhido
            pdfRenderer.ZoomMode = modo;
            pdfRenderer.Zoom = 1;
            AtualizarPosicao();
        }

        #endregion

        #region Eventos

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            using (var dialogo = new OpenFileDialog {Filter = "Documento PDF (*.pdf)|*.pdf"})
                if (dialogo.ShowDialog(this) == DialogResult.OK)
                    AbrirDocumento(dialogo.FileName);
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (_documento == null) return;

            using (var dialogo = new SaveFileDialog {Filter = "Documento PDF (*.pdf)|*.pdf", FileName = _nomeArquivo})
            {
                if (dialogo.ShowDialog(this) != DialogResult.OK) return;
                using (var arquivo = File.Create(dialogo.FileName)) _documento.Save(arquivo);
            }
        }

        private void btnImprimir_Click(object sender, EventArgs e)
        {
            if (_documento == null) return;

            var modo = cboImpressao.SelectedIndex == 0 ? PdfPrintMode.CutMargin : PdfPrintMode.ShrinkToMargin;
            using (var impressao = _documento.CreatePrintDocument(modo))
            using (var dialogo = new PrintDialog {AllowSomePages = true, UseEXDialog = true, Document = impressao})
            {
                impressao.DocumentName = _nomeArquivo;
                impressao.PrinterSettings.MinimumPage = 1;
                impressao.PrinterSettings.MaximumPage = _documento.PageCount;
                impressao.PrinterSettings.FromPage = 1;
                impressao.PrinterSettings.ToPage = _documento.PageCount;

                if (dialogo.ShowDialog(this) != DialogResult.OK) return;

                try
                {
                    impressao.Print();
                }
                catch (InvalidPrinterException ex)
                {
                    MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btnPrimeira_Click(object sender, EventArgs e)
        {
            IrParaPagina(0);
        }

        private void btnAnterior_Click(object sender, EventArgs e)
        {
            IrParaPagina(pdfRenderer.Page - 1);
        }

        private void btnProxima_Click(object sender, EventArgs e)
        {
            IrParaPagina(pdfRenderer.Page + 1);
        }

        private void btnUltima_Click(object sender, EventArgs e)
        {
            IrParaPagina(int.MaxValue);
        }

        private void txtPagina_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;

            e.SuppressKeyPress = true;
            var numeroValido = int.TryParse(txtPagina.Text, out var pagina);
            pdfRenderer.Focus();
            IrParaPagina(numeroValido ? pagina - 1 : pdfRenderer.Page);
        }

        private void btnZoomMenos_Click(object sender, EventArgs e)
        {
            pdfRenderer.ZoomOut();
        }

        private void btnZoomMais_Click(object sender, EventArgs e)
        {
            pdfRenderer.ZoomIn();
        }

        private void btnAjustarLargura_Click(object sender, EventArgs e)
        {
            Ajustar(PdfViewerZoomMode.FitWidth);
        }

        private void btnAjustarPagina_Click(object sender, EventArgs e)
        {
            Ajustar(PdfViewerZoomMode.FitBest);
        }

        private void pdfRenderer_Alterado(object sender, EventArgs e)
        {
            AtualizarPosicao();
        }

        private void frmPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            if (!e.Control) return;

            switch (e.KeyCode)
            {
                case Keys.O:
                    btnAbrir.PerformClick();
                    break;
                case Keys.S:
                    btnSalvar.PerformClick();
                    break;
                case Keys.P:
                    btnImprimir.PerformClick();
                    break;
                case Keys.Add:
                case Keys.Oemplus:
                    btnZoomMais.PerformClick();
                    break;
                case Keys.Subtract:
                case Keys.OemMinus:
                    btnZoomMenos.PerformClick();
                    break;
                default:
                    return;
            }

            e.SuppressKeyPress = true;
        }

        private void frmPrincipal_DragEnter(object sender, DragEventArgs e)
        {
            e.Effect = e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
        }

        private void frmPrincipal_DragDrop(object sender, DragEventArgs e)
        {
            if (e.Data.GetData(DataFormats.FileDrop) is string[] arquivos && arquivos.Length > 0)
                AbrirDocumento(arquivos[0]);
        }

        private void frmPrincipal_FormClosed(object sender, FormClosedEventArgs e)
        {
            _documento?.Dispose();
        }

        #endregion
    }
}