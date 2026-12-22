namespace Vip.PdfViewer.Demo
{
    partial class frmPrincipal
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.tspBarra = new System.Windows.Forms.ToolStrip();
            this.btnAbrir = new System.Windows.Forms.ToolStripButton();
            this.btnSalvar = new System.Windows.Forms.ToolStripButton();
            this.tspSeparador1 = new System.Windows.Forms.ToolStripSeparator();
            this.btnImprimir = new System.Windows.Forms.ToolStripButton();
            this.cboImpressao = new System.Windows.Forms.ToolStripComboBox();
            this.tspSeparador2 = new System.Windows.Forms.ToolStripSeparator();
            this.btnPrimeira = new System.Windows.Forms.ToolStripButton();
            this.btnAnterior = new System.Windows.Forms.ToolStripButton();
            this.txtPagina = new System.Windows.Forms.ToolStripTextBox();
            this.lblTotalPaginas = new System.Windows.Forms.ToolStripLabel();
            this.btnProxima = new System.Windows.Forms.ToolStripButton();
            this.btnUltima = new System.Windows.Forms.ToolStripButton();
            this.tspSeparador3 = new System.Windows.Forms.ToolStripSeparator();
            this.btnZoomMenos = new System.Windows.Forms.ToolStripButton();
            this.lblZoom = new System.Windows.Forms.ToolStripLabel();
            this.btnZoomMais = new System.Windows.Forms.ToolStripButton();
            this.tspSeparador4 = new System.Windows.Forms.ToolStripSeparator();
            this.btnAjustarLargura = new System.Windows.Forms.ToolStripButton();
            this.btnAjustarPagina = new System.Windows.Forms.ToolStripButton();
            this.pdfRenderer = new PdfiumViewer.PdfRenderer();
            this.lblVazio = new System.Windows.Forms.Label();
            this.stsRodape = new System.Windows.Forms.StatusStrip();
            this.lblArquivo = new System.Windows.Forms.ToolStripStatusLabel();
            this.tspBarra.SuspendLayout();
            this.stsRodape.SuspendLayout();
            this.SuspendLayout();
            // 
            // tspBarra
            // 
            this.tspBarra.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.tspBarra.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.tspBarra.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(41)))), ((int)(((byte)(55)))));
            this.tspBarra.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.tspBarra.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnAbrir,
            this.btnSalvar,
            this.tspSeparador1,
            this.btnImprimir,
            this.cboImpressao,
            this.tspSeparador2,
            this.btnPrimeira,
            this.btnAnterior,
            this.txtPagina,
            this.lblTotalPaginas,
            this.btnProxima,
            this.btnUltima,
            this.tspSeparador3,
            this.btnZoomMenos,
            this.lblZoom,
            this.btnZoomMais,
            this.tspSeparador4,
            this.btnAjustarLargura,
            this.btnAjustarPagina});
            this.tspBarra.Location = new System.Drawing.Point(0, 0);
            this.tspBarra.Name = "tspBarra";
            this.tspBarra.Padding = new System.Windows.Forms.Padding(6, 5, 6, 5);
            this.tspBarra.Size = new System.Drawing.Size(1064, 42);
            this.tspBarra.TabIndex = 0;
            // 
            // btnAbrir
            // 
            this.btnAbrir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAbrir.Font = new System.Drawing.Font("Segoe UI Semibold", 9F);
            this.btnAbrir.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(29)))), ((int)(((byte)(78)))), ((int)(((byte)(216)))));
            this.btnAbrir.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnAbrir.Name = "btnAbrir";
            this.btnAbrir.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnAbrir.Size = new System.Drawing.Size(52, 32);
            this.btnAbrir.Text = "Abrir";
            this.btnAbrir.ToolTipText = "Abrir um documento PDF (Ctrl+O)";
            this.btnAbrir.Click += new System.EventHandler(this.btnAbrir_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnSalvar.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnSalvar.Size = new System.Drawing.Size(54, 32);
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.ToolTipText = "Salvar uma cópia do documento (Ctrl+S)";
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // tspSeparador1
            // 
            this.tspSeparador1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tspSeparador1.Name = "tspSeparador1";
            this.tspSeparador1.Size = new System.Drawing.Size(6, 32);
            // 
            // btnImprimir
            // 
            this.btnImprimir.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnImprimir.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnImprimir.Name = "btnImprimir";
            this.btnImprimir.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnImprimir.Size = new System.Drawing.Size(69, 32);
            this.btnImprimir.Text = "Imprimir";
            this.btnImprimir.ToolTipText = "Imprimir o documento (Ctrl+P)";
            this.btnImprimir.Click += new System.EventHandler(this.btnImprimir_Click);
            // 
            // cboImpressao
            // 
            this.cboImpressao.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboImpressao.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.cboImpressao.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboImpressao.Items.AddRange(new object[] {
            "Tamanho real",
            "Ajustar às margens"});
            this.cboImpressao.Margin = new System.Windows.Forms.Padding(2, 0, 1, 0);
            this.cboImpressao.Name = "cboImpressao";
            this.cboImpressao.Size = new System.Drawing.Size(130, 32);
            this.cboImpressao.ToolTipText = "Escala usada na impressão";
            // 
            // tspSeparador2
            // 
            this.tspSeparador2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tspSeparador2.Name = "tspSeparador2";
            this.tspSeparador2.Size = new System.Drawing.Size(6, 32);
            // 
            // btnPrimeira
            // 
            this.btnPrimeira.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnPrimeira.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnPrimeira.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnPrimeira.Name = "btnPrimeira";
            this.btnPrimeira.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnPrimeira.Size = new System.Drawing.Size(27, 32);
            this.btnPrimeira.Text = "«";
            this.btnPrimeira.ToolTipText = "Ir para a primeira página";
            this.btnPrimeira.Click += new System.EventHandler(this.btnPrimeira_Click);
            // 
            // btnAnterior
            // 
            this.btnAnterior.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAnterior.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAnterior.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnAnterior.Name = "btnAnterior";
            this.btnAnterior.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnAnterior.Size = new System.Drawing.Size(27, 32);
            this.btnAnterior.Text = "‹";
            this.btnAnterior.ToolTipText = "Ir para a página anterior";
            this.btnAnterior.Click += new System.EventHandler(this.btnAnterior_Click);
            // 
            // txtPagina
            // 
            this.txtPagina.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPagina.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtPagina.Margin = new System.Windows.Forms.Padding(3, 0, 1, 0);
            this.txtPagina.MaxLength = 5;
            this.txtPagina.Name = "txtPagina";
            this.txtPagina.Size = new System.Drawing.Size(42, 32);
            this.txtPagina.TextBoxTextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPagina.ToolTipText = "Digite o número da página e pressione Enter";
            this.txtPagina.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtPagina_KeyDown);
            // 
            // lblTotalPaginas
            // 
            this.lblTotalPaginas.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(114)))), ((int)(((byte)(128)))));
            this.lblTotalPaginas.Margin = new System.Windows.Forms.Padding(1, 0, 3, 0);
            this.lblTotalPaginas.Name = "lblTotalPaginas";
            this.lblTotalPaginas.Size = new System.Drawing.Size(21, 32);
            this.lblTotalPaginas.Text = "/ 0";
            this.lblTotalPaginas.ToolTipText = "Total de páginas";
            // 
            // btnProxima
            // 
            this.btnProxima.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnProxima.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnProxima.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnProxima.Name = "btnProxima";
            this.btnProxima.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnProxima.Size = new System.Drawing.Size(27, 32);
            this.btnProxima.Text = "›";
            this.btnProxima.ToolTipText = "Ir para a próxima página";
            this.btnProxima.Click += new System.EventHandler(this.btnProxima_Click);
            // 
            // btnUltima
            // 
            this.btnUltima.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnUltima.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnUltima.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnUltima.Name = "btnUltima";
            this.btnUltima.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnUltima.Size = new System.Drawing.Size(27, 32);
            this.btnUltima.Text = "»";
            this.btnUltima.ToolTipText = "Ir para a última página";
            this.btnUltima.Click += new System.EventHandler(this.btnUltima_Click);
            // 
            // tspSeparador3
            // 
            this.tspSeparador3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tspSeparador3.Name = "tspSeparador3";
            this.tspSeparador3.Size = new System.Drawing.Size(6, 32);
            // 
            // btnZoomMenos
            // 
            this.btnZoomMenos.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnZoomMenos.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnZoomMenos.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnZoomMenos.Name = "btnZoomMenos";
            this.btnZoomMenos.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnZoomMenos.Size = new System.Drawing.Size(27, 32);
            this.btnZoomMenos.Text = "−";
            this.btnZoomMenos.ToolTipText = "Diminuir o zoom (Ctrl+-)";
            this.btnZoomMenos.Click += new System.EventHandler(this.btnZoomMenos_Click);
            // 
            // lblZoom
            // 
            this.lblZoom.AutoSize = false;
            this.lblZoom.Margin = new System.Windows.Forms.Padding(0, 0, 0, 0);
            this.lblZoom.Name = "lblZoom";
            this.lblZoom.Size = new System.Drawing.Size(48, 32);
            this.lblZoom.Text = "100%";
            this.lblZoom.ToolTipText = "Zoom atual";
            // 
            // btnZoomMais
            // 
            this.btnZoomMais.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnZoomMais.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnZoomMais.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnZoomMais.Name = "btnZoomMais";
            this.btnZoomMais.Padding = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.btnZoomMais.Size = new System.Drawing.Size(27, 32);
            this.btnZoomMais.Text = "+";
            this.btnZoomMais.ToolTipText = "Aumentar o zoom (Ctrl++)";
            this.btnZoomMais.Click += new System.EventHandler(this.btnZoomMais_Click);
            // 
            // tspSeparador4
            // 
            this.tspSeparador4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.tspSeparador4.Name = "tspSeparador4";
            this.tspSeparador4.Size = new System.Drawing.Size(6, 32);
            // 
            // btnAjustarLargura
            // 
            this.btnAjustarLargura.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAjustarLargura.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnAjustarLargura.Name = "btnAjustarLargura";
            this.btnAjustarLargura.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnAjustarLargura.Size = new System.Drawing.Size(62, 32);
            this.btnAjustarLargura.Text = "Largura";
            this.btnAjustarLargura.ToolTipText = "Ajustar o zoom à largura da janela";
            this.btnAjustarLargura.Click += new System.EventHandler(this.btnAjustarLargura_Click);
            // 
            // btnAjustarPagina
            // 
            this.btnAjustarPagina.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.btnAjustarPagina.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.btnAjustarPagina.Name = "btnAjustarPagina";
            this.btnAjustarPagina.Padding = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.btnAjustarPagina.Size = new System.Drawing.Size(94, 32);
            this.btnAjustarPagina.Text = "Página inteira";
            this.btnAjustarPagina.ToolTipText = "Ajustar o zoom para mostrar a página inteira";
            this.btnAjustarPagina.Click += new System.EventHandler(this.btnAjustarPagina_Click);
            // 
            // pdfRenderer
            // 
            this.pdfRenderer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.pdfRenderer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pdfRenderer.Location = new System.Drawing.Point(0, 42);
            this.pdfRenderer.Name = "pdfRenderer";
            this.pdfRenderer.Size = new System.Drawing.Size(1064, 593);
            this.pdfRenderer.TabIndex = 1;
            this.pdfRenderer.DisplayRectangleChanged += new System.EventHandler(this.pdfRenderer_Alterado);
            this.pdfRenderer.ZoomChanged += new System.EventHandler(this.pdfRenderer_Alterado);
            // 
            // lblVazio
            // 
            this.lblVazio.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.lblVazio.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVazio.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblVazio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.lblVazio.Location = new System.Drawing.Point(0, 42);
            this.lblVazio.Name = "lblVazio";
            this.lblVazio.Size = new System.Drawing.Size(1064, 593);
            this.lblVazio.TabIndex = 2;
            this.lblVazio.Text = "Abra um PDF ou arraste o arquivo para esta janela";
            this.lblVazio.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // stsRodape
            // 
            this.stsRodape.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(250)))), ((int)(((byte)(251)))));
            this.stsRodape.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.stsRodape.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(85)))), ((int)(((byte)(99)))));
            this.stsRodape.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblArquivo});
            this.stsRodape.Location = new System.Drawing.Point(0, 635);
            this.stsRodape.Name = "stsRodape";
            this.stsRodape.Padding = new System.Windows.Forms.Padding(8, 0, 14, 0);
            this.stsRodape.Size = new System.Drawing.Size(1064, 26);
            this.stsRodape.TabIndex = 3;
            // 
            // lblArquivo
            // 
            this.lblArquivo.Margin = new System.Windows.Forms.Padding(0, 4, 0, 4);
            this.lblArquivo.Name = "lblArquivo";
            this.lblArquivo.Size = new System.Drawing.Size(1042, 18);
            this.lblArquivo.Spring = true;
            this.lblArquivo.Text = "Nenhum documento aberto";
            this.lblArquivo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // frmPrincipal
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(231)))), ((int)(((byte)(235)))));
            this.ClientSize = new System.Drawing.Size(1064, 661);
            this.Controls.Add(this.lblVazio);
            this.Controls.Add(this.pdfRenderer);
            this.Controls.Add(this.tspBarra);
            this.Controls.Add(this.stsRodape);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.KeyPreview = true;
            this.MinimumSize = new System.Drawing.Size(860, 500);
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vip.PdfViewer - Demonstração";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.frmPrincipal_FormClosed);
            this.DragDrop += new System.Windows.Forms.DragEventHandler(this.frmPrincipal_DragDrop);
            this.DragEnter += new System.Windows.Forms.DragEventHandler(this.frmPrincipal_DragEnter);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.frmPrincipal_KeyDown);
            this.tspBarra.ResumeLayout(false);
            this.tspBarra.PerformLayout();
            this.stsRodape.ResumeLayout(false);
            this.stsRodape.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolStrip tspBarra;
        private System.Windows.Forms.ToolStripButton btnAbrir;
        private System.Windows.Forms.ToolStripButton btnSalvar;
        private System.Windows.Forms.ToolStripSeparator tspSeparador1;
        private System.Windows.Forms.ToolStripButton btnImprimir;
        private System.Windows.Forms.ToolStripComboBox cboImpressao;
        private System.Windows.Forms.ToolStripSeparator tspSeparador2;
        private System.Windows.Forms.ToolStripButton btnPrimeira;
        private System.Windows.Forms.ToolStripButton btnAnterior;
        private System.Windows.Forms.ToolStripTextBox txtPagina;
        private System.Windows.Forms.ToolStripLabel lblTotalPaginas;
        private System.Windows.Forms.ToolStripButton btnProxima;
        private System.Windows.Forms.ToolStripButton btnUltima;
        private System.Windows.Forms.ToolStripSeparator tspSeparador3;
        private System.Windows.Forms.ToolStripButton btnZoomMenos;
        private System.Windows.Forms.ToolStripLabel lblZoom;
        private System.Windows.Forms.ToolStripButton btnZoomMais;
        private System.Windows.Forms.ToolStripSeparator tspSeparador4;
        private System.Windows.Forms.ToolStripButton btnAjustarLargura;
        private System.Windows.Forms.ToolStripButton btnAjustarPagina;
        private PdfiumViewer.PdfRenderer pdfRenderer;
        private System.Windows.Forms.Label lblVazio;
        private System.Windows.Forms.StatusStrip stsRodape;
        private System.Windows.Forms.ToolStripStatusLabel lblArquivo;
    }
}
