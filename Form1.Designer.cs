namespace GESTIONEINVESTI88
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.gbCreaConto = new System.Windows.Forms.GroupBox();
            this.lblNome = new System.Windows.Forms.Label();
            this.txtNome = new System.Windows.Forms.TextBox();
            this.lblCognome = new System.Windows.Forms.Label();
            this.txtCognome = new System.Windows.Forms.TextBox();
            this.lblIBAN = new System.Windows.Forms.Label();
            this.txtIBAN = new System.Windows.Forms.TextBox();
            this.lblSaldo = new System.Windows.Forms.Label();
            this.txtSaldo = new System.Windows.Forms.TextBox();
            this.lblTipoConto = new System.Windows.Forms.Label();
            this.cmbTipoConto = new System.Windows.Forms.ComboBox();
            this.btnCreaConto = new System.Windows.Forms.Button();
            this.gbOperazioni = new System.Windows.Forms.GroupBox();
            this.lblImportoOp = new System.Windows.Forms.Label();
            this.txtImportoOp = new System.Windows.Forms.TextBox();
            this.btnDeposita = new System.Windows.Forms.Button();
            this.btnPreleva = new System.Windows.Forms.Button();
            this.btnCalcolaValore = new System.Windows.Forms.Button();
            this.gbInvestimenti = new System.Windows.Forms.GroupBox();
            this.lblAsset = new System.Windows.Forms.Label();
            this.cmbAsset = new System.Windows.Forms.ComboBox();
            this.lblImportoInv = new System.Windows.Forms.Label();
            this.txtImportoInv = new System.Windows.Forms.TextBox();
            this.btnInvesti = new System.Windows.Forms.Button();
            this.dgvConti = new System.Windows.Forms.DataGridView();
            this.btnSalva = new System.Windows.Forms.Button();
            this.btnCarica = new System.Windows.Forms.Button();
            this.btnRimuovi = new System.Windows.Forms.Button();
            this.gbCreaConto.SuspendLayout();
            this.gbOperazioni.SuspendLayout();
            this.gbInvestimenti.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConti)).BeginInit();
            this.SuspendLayout();
            // 
            // gbCreaConto
            // 
            this.gbCreaConto.Controls.Add(this.lblNome);
            this.gbCreaConto.Controls.Add(this.txtNome);
            this.gbCreaConto.Controls.Add(this.lblCognome);
            this.gbCreaConto.Controls.Add(this.txtCognome);
            this.gbCreaConto.Controls.Add(this.lblIBAN);
            this.gbCreaConto.Controls.Add(this.txtIBAN);
            this.gbCreaConto.Controls.Add(this.lblSaldo);
            this.gbCreaConto.Controls.Add(this.txtSaldo);
            this.gbCreaConto.Controls.Add(this.lblTipoConto);
            this.gbCreaConto.Controls.Add(this.cmbTipoConto);
            this.gbCreaConto.Controls.Add(this.btnCreaConto);
            this.gbCreaConto.Location = new System.Drawing.Point(84, 12);
            this.gbCreaConto.Name = "gbCreaConto";
            this.gbCreaConto.Size = new System.Drawing.Size(450, 130);
            this.gbCreaConto.TabIndex = 0;
            this.gbCreaConto.TabStop = false;
            this.gbCreaConto.Text = "Crea Nuovo Conto";
            // 
            // lblNome
            // 
            this.lblNome.AutoSize = true;
            this.lblNome.Location = new System.Drawing.Point(10, 25);
            this.lblNome.Name = "lblNome";
            this.lblNome.Size = new System.Drawing.Size(38, 13);
            this.lblNome.TabIndex = 0;
            this.lblNome.Text = "Nome:";
            // 
            // txtNome
            // 
            this.txtNome.Location = new System.Drawing.Point(60, 25);
            this.txtNome.Name = "txtNome";
            this.txtNome.Size = new System.Drawing.Size(140, 20);
            this.txtNome.TabIndex = 0;
            // 
            // lblCognome
            // 
            this.lblCognome.AutoSize = true;
            this.lblCognome.Location = new System.Drawing.Point(220, 25);
            this.lblCognome.Name = "lblCognome";
            this.lblCognome.Size = new System.Drawing.Size(55, 13);
            this.lblCognome.TabIndex = 1;
            this.lblCognome.Text = "Cognome:";
            // 
            // txtCognome
            // 
            this.txtCognome.Location = new System.Drawing.Point(280, 25);
            this.txtCognome.Name = "txtCognome";
            this.txtCognome.Size = new System.Drawing.Size(140, 20);
            this.txtCognome.TabIndex = 1;
            // 
            // lblIBAN
            // 
            this.lblIBAN.AutoSize = true;
            this.lblIBAN.Location = new System.Drawing.Point(10, 55);
            this.lblIBAN.Name = "lblIBAN";
            this.lblIBAN.Size = new System.Drawing.Size(56, 13);
            this.lblIBAN.TabIndex = 2;
            this.lblIBAN.Text = "IBAN (27):";
            // 
            // txtIBAN
            // 
            this.txtIBAN.Location = new System.Drawing.Point(60, 55);
            this.txtIBAN.Name = "txtIBAN";
            this.txtIBAN.Size = new System.Drawing.Size(140, 20);
            this.txtIBAN.TabIndex = 2;
            // 
            // lblSaldo
            // 
            this.lblSaldo.AutoSize = true;
            this.lblSaldo.Location = new System.Drawing.Point(220, 55);
            this.lblSaldo.Name = "lblSaldo";
            this.lblSaldo.Size = new System.Drawing.Size(37, 13);
            this.lblSaldo.TabIndex = 3;
            this.lblSaldo.Text = "Saldo:";
            // 
            // txtSaldo
            // 
            this.txtSaldo.Location = new System.Drawing.Point(280, 55);
            this.txtSaldo.Name = "txtSaldo";
            this.txtSaldo.Size = new System.Drawing.Size(140, 20);
            this.txtSaldo.TabIndex = 3;
            // 
            // lblTipoConto
            // 
            this.lblTipoConto.AutoSize = true;
            this.lblTipoConto.Location = new System.Drawing.Point(10, 85);
            this.lblTipoConto.Name = "lblTipoConto";
            this.lblTipoConto.Size = new System.Drawing.Size(62, 13);
            this.lblTipoConto.TabIndex = 4;
            this.lblTipoConto.Text = "Tipo Conto:";
            // 
            // cmbTipoConto
            // 
            this.cmbTipoConto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTipoConto.Items.AddRange(new object[] {
            "Conto Bancario",
            "Conto Investimenti"});
            this.cmbTipoConto.Location = new System.Drawing.Point(80, 85);
            this.cmbTipoConto.Name = "cmbTipoConto";
            this.cmbTipoConto.Size = new System.Drawing.Size(140, 21);
            this.cmbTipoConto.TabIndex = 4;
            // 
            // btnCreaConto
            // 
            this.btnCreaConto.Location = new System.Drawing.Point(280, 85);
            this.btnCreaConto.Name = "btnCreaConto";
            this.btnCreaConto.Size = new System.Drawing.Size(140, 25);
            this.btnCreaConto.TabIndex = 5;
            this.btnCreaConto.Text = "Crea Conto";
            this.btnCreaConto.UseVisualStyleBackColor = true;
            this.btnCreaConto.Click += new System.EventHandler(this.btnCreaConto_Click);
            // 
            // gbOperazioni
            // 
            this.gbOperazioni.Controls.Add(this.lblImportoOp);
            this.gbOperazioni.Controls.Add(this.txtImportoOp);
            this.gbOperazioni.Controls.Add(this.btnDeposita);
            this.gbOperazioni.Controls.Add(this.btnPreleva);
            this.gbOperazioni.Controls.Add(this.btnCalcolaValore);
            this.gbOperazioni.Location = new System.Drawing.Point(34, 160);
            this.gbOperazioni.Name = "gbOperazioni";
            this.gbOperazioni.Size = new System.Drawing.Size(268, 120);
            this.gbOperazioni.TabIndex = 1;
            this.gbOperazioni.TabStop = false;
            this.gbOperazioni.Text = "Operazioni Bancarie";
            // 
            // lblImportoOp
            // 
            this.lblImportoOp.AutoSize = true;
            this.lblImportoOp.Location = new System.Drawing.Point(10, 25);
            this.lblImportoOp.Name = "lblImportoOp";
            this.lblImportoOp.Size = new System.Drawing.Size(45, 13);
            this.lblImportoOp.TabIndex = 0;
            this.lblImportoOp.Text = "Importo:";
            // 
            // txtImportoOp
            // 
            this.txtImportoOp.Location = new System.Drawing.Point(70, 25);
            this.txtImportoOp.Name = "txtImportoOp";
            this.txtImportoOp.Size = new System.Drawing.Size(140, 20);
            this.txtImportoOp.TabIndex = 6;
            // 
            // btnDeposita
            // 
            this.btnDeposita.Location = new System.Drawing.Point(13, 54);
            this.btnDeposita.Name = "btnDeposita";
            this.btnDeposita.Size = new System.Drawing.Size(95, 25);
            this.btnDeposita.TabIndex = 7;
            this.btnDeposita.Text = "Deposita";
            this.btnDeposita.UseVisualStyleBackColor = true;
            this.btnDeposita.Click += new System.EventHandler(this.btnDeposita_Click);
            // 
            // btnPreleva
            // 
            this.btnPreleva.Location = new System.Drawing.Point(140, 52);
            this.btnPreleva.Name = "btnPreleva";
            this.btnPreleva.Size = new System.Drawing.Size(95, 25);
            this.btnPreleva.TabIndex = 8;
            this.btnPreleva.Text = "Preleva";
            this.btnPreleva.UseVisualStyleBackColor = true;
            this.btnPreleva.Click += new System.EventHandler(this.btnPreleva_Click);
            // 
            // btnCalcolaValore
            // 
            this.btnCalcolaValore.Location = new System.Drawing.Point(35, 85);
            this.btnCalcolaValore.Name = "btnCalcolaValore";
            this.btnCalcolaValore.Size = new System.Drawing.Size(200, 25);
            this.btnCalcolaValore.TabIndex = 9;
            this.btnCalcolaValore.Text = "Calcola Valore Totale";
            this.btnCalcolaValore.UseVisualStyleBackColor = true;
            this.btnCalcolaValore.Click += new System.EventHandler(this.btnCalcolaValore_Click);
            // 
            // gbInvestimenti
            // 
            this.gbInvestimenti.Controls.Add(this.lblAsset);
            this.gbInvestimenti.Controls.Add(this.cmbAsset);
            this.gbInvestimenti.Controls.Add(this.lblImportoInv);
            this.gbInvestimenti.Controls.Add(this.txtImportoInv);
            this.gbInvestimenti.Controls.Add(this.btnInvesti);
            this.gbInvestimenti.Location = new System.Drawing.Point(341, 160);
            this.gbInvestimenti.Name = "gbInvestimenti";
            this.gbInvestimenti.Size = new System.Drawing.Size(290, 120);
            this.gbInvestimenti.TabIndex = 2;
            this.gbInvestimenti.TabStop = false;
            this.gbInvestimenti.Text = "Investimenti";
            // 
            // lblAsset
            // 
            this.lblAsset.AutoSize = true;
            this.lblAsset.Location = new System.Drawing.Point(24, 28);
            this.lblAsset.Name = "lblAsset";
            this.lblAsset.Size = new System.Drawing.Size(36, 13);
            this.lblAsset.TabIndex = 0;
            this.lblAsset.Text = "Asset:";
            // 
            // cmbAsset
            // 
            this.cmbAsset.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAsset.Items.AddRange(new object[] {
            "NASDAQ",
            "S&P 500",
            "FTSE 100",
            "DAX 40",
            "Oro",
            "Argento",
            "Petrolio",
            "CryptoCoin",
            "GlobalTech ETF",
            "Bond Governativo"});
            this.cmbAsset.Location = new System.Drawing.Point(80, 25);
            this.cmbAsset.Name = "cmbAsset";
            this.cmbAsset.Size = new System.Drawing.Size(140, 21);
            this.cmbAsset.TabIndex = 10;
            // 
            // lblImportoInv
            // 
            this.lblImportoInv.AutoSize = true;
            this.lblImportoInv.Location = new System.Drawing.Point(15, 58);
            this.lblImportoInv.Name = "lblImportoInv";
            this.lblImportoInv.Size = new System.Drawing.Size(45, 13);
            this.lblImportoInv.TabIndex = 11;
            this.lblImportoInv.Text = "Importo:";
            // 
            // txtImportoInv
            // 
            this.txtImportoInv.Location = new System.Drawing.Point(80, 55);
            this.txtImportoInv.Name = "txtImportoInv";
            this.txtImportoInv.Size = new System.Drawing.Size(140, 20);
            this.txtImportoInv.TabIndex = 11;
            // 
            // btnInvesti
            // 
            this.btnInvesti.Location = new System.Drawing.Point(10, 85);
            this.btnInvesti.Name = "btnInvesti";
            this.btnInvesti.Size = new System.Drawing.Size(246, 25);
            this.btnInvesti.TabIndex = 12;
            this.btnInvesti.Text = "Investi Ora";
            this.btnInvesti.UseVisualStyleBackColor = true;
            this.btnInvesti.Click += new System.EventHandler(this.btnInvesti_Click);
            // 
            // dgvConti
            // 
            this.dgvConti.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvConti.Location = new System.Drawing.Point(12, 300);
            this.dgvConti.Name = "dgvConti";
            this.dgvConti.ReadOnly = true;
            this.dgvConti.Size = new System.Drawing.Size(642, 204);
            this.dgvConti.TabIndex = 13;
            // 
            // btnSalva
            // 
            this.btnSalva.Location = new System.Drawing.Point(12, 510);
            this.btnSalva.Name = "btnSalva";
            this.btnSalva.Size = new System.Drawing.Size(90, 25);
            this.btnSalva.TabIndex = 14;
            this.btnSalva.Text = "Salva (JSON)";
            this.btnSalva.UseVisualStyleBackColor = true;
            this.btnSalva.Click += new System.EventHandler(this.btnSalva_Click);
            // 
            // btnCarica
            // 
            this.btnCarica.Location = new System.Drawing.Point(112, 510);
            this.btnCarica.Name = "btnCarica";
            this.btnCarica.Size = new System.Drawing.Size(90, 25);
            this.btnCarica.TabIndex = 15;
            this.btnCarica.Text = "Carica (JSON)";
            this.btnCarica.UseVisualStyleBackColor = true;
            this.btnCarica.Click += new System.EventHandler(this.btnCarica_Click);
            // 
            // btnRimuovi
            // 
            this.btnRimuovi.Location = new System.Drawing.Point(212, 510);
            this.btnRimuovi.Name = "btnRimuovi";
            this.btnRimuovi.Size = new System.Drawing.Size(90, 25);
            this.btnRimuovi.TabIndex = 16;
            this.btnRimuovi.Text = "Rimuovi Conto";
            this.btnRimuovi.UseVisualStyleBackColor = true;
            this.btnRimuovi.Click += new System.EventHandler(this.btnRimuovi_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(822, 679);
            this.Controls.Add(this.gbCreaConto);
            this.Controls.Add(this.gbOperazioni);
            this.Controls.Add(this.gbInvestimenti);
            this.Controls.Add(this.dgvConti);
            this.Controls.Add(this.btnSalva);
            this.Controls.Add(this.btnCarica);
            this.Controls.Add(this.btnRimuovi);
            this.Name = "Form1";
            this.Text = "Gestione Portafoglio Investimenti";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.gbCreaConto.ResumeLayout(false);
            this.gbCreaConto.PerformLayout();
            this.gbOperazioni.ResumeLayout(false);
            this.gbOperazioni.PerformLayout();
            this.gbInvestimenti.ResumeLayout(false);
            this.gbInvestimenti.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvConti)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox gbCreaConto;
        private System.Windows.Forms.Label lblNome;
        private System.Windows.Forms.TextBox txtNome;
        private System.Windows.Forms.Label lblCognome;
        private System.Windows.Forms.TextBox txtCognome;
        private System.Windows.Forms.Label lblIBAN;
        private System.Windows.Forms.TextBox txtIBAN;
        private System.Windows.Forms.Label lblSaldo;
        private System.Windows.Forms.TextBox txtSaldo;
        private System.Windows.Forms.Label lblTipoConto;
        private System.Windows.Forms.ComboBox cmbTipoConto;
        private System.Windows.Forms.Button btnCreaConto;

        private System.Windows.Forms.GroupBox gbOperazioni;
        private System.Windows.Forms.Label lblImportoOp;
        private System.Windows.Forms.TextBox txtImportoOp;
        private System.Windows.Forms.Button btnDeposita;
        private System.Windows.Forms.Button btnPreleva;
        private System.Windows.Forms.Button btnCalcolaValore;

        private System.Windows.Forms.GroupBox gbInvestimenti;
        private System.Windows.Forms.Label lblAsset;
        private System.Windows.Forms.ComboBox cmbAsset;
        private System.Windows.Forms.Label lblImportoInv;
        private System.Windows.Forms.TextBox txtImportoInv;
        private System.Windows.Forms.Button btnInvesti;

        private System.Windows.Forms.DataGridView dgvConti;
        private System.Windows.Forms.Button btnSalva;
        private System.Windows.Forms.Button btnCarica;
        private System.Windows.Forms.Button btnRimuovi;
    }
}
