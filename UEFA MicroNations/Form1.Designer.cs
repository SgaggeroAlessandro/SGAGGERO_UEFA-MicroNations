namespace UEFA_MicroNations
{
    partial class Form1
    {
        /// <summary>
        /// Variabile di progettazione necessaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Pulire le risorse in uso.
        /// </summary>
        /// <param name="disposing">ha valore true se le risorse gestite devono essere eliminate, false in caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Codice generato da Progettazione Windows Form

        /// <summary>
        /// Metodo necessario per il supporto della finestra di progettazione. Non modificare
        /// il contenuto del metodo con l'editor di codice.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtNomeCasa = new System.Windows.Forms.TextBox();
            this.txtGoalCasa = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtNomeOspite = new System.Windows.Forms.TextBox();
            this.txtGoalOspite = new System.Windows.Forms.TextBox();
            this.btnSalva = new System.Windows.Forms.Button();
            this.btnModifica1 = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCerca = new System.Windows.Forms.TextBox();
            this.btnCerca = new System.Windows.Forms.Button();
            this.lBPartite = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtNomeCasa
            // 
            this.txtNomeCasa.Location = new System.Drawing.Point(12, 49);
            this.txtNomeCasa.Name = "txtNomeCasa";
            this.txtNomeCasa.Size = new System.Drawing.Size(100, 22);
            this.txtNomeCasa.TabIndex = 0;
            this.txtNomeCasa.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNomeCasa_KeyPress);
            // 
            // txtGoalCasa
            // 
            this.txtGoalCasa.Location = new System.Drawing.Point(224, 49);
            this.txtGoalCasa.Name = "txtGoalCasa";
            this.txtGoalCasa.Size = new System.Drawing.Size(100, 22);
            this.txtGoalCasa.TabIndex = 1;
            this.txtGoalCasa.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGoalCasa_KeyPress);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(12, 30);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(172, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "NOME SQUADRA DI CASA";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(221, 103);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(228, 16);
            this.label3.TabIndex = 4;
            this.label3.Text = "NUMERO GOAL SQUADRA OSPITE";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(12, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(169, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "NOME SQUADRA OSPITE";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(221, 30);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(231, 16);
            this.label5.TabIndex = 6;
            this.label5.Text = "NUMERO GOAL SQUADRA DI CASA";
            // 
            // txtNomeOspite
            // 
            this.txtNomeOspite.Location = new System.Drawing.Point(12, 122);
            this.txtNomeOspite.Name = "txtNomeOspite";
            this.txtNomeOspite.Size = new System.Drawing.Size(100, 22);
            this.txtNomeOspite.TabIndex = 7;
            this.txtNomeOspite.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtNomeOspite_KeyPress);
            // 
            // txtGoalOspite
            // 
            this.txtGoalOspite.Location = new System.Drawing.Point(224, 122);
            this.txtGoalOspite.Name = "txtGoalOspite";
            this.txtGoalOspite.Size = new System.Drawing.Size(83, 22);
            this.txtGoalOspite.TabIndex = 8;
            this.txtGoalOspite.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtGoalOspite_KeyPress);
            // 
            // btnSalva
            // 
            this.btnSalva.Location = new System.Drawing.Point(547, 48);
            this.btnSalva.Name = "btnSalva";
            this.btnSalva.Size = new System.Drawing.Size(111, 23);
            this.btnSalva.TabIndex = 9;
            this.btnSalva.Text = "Salva Dati";
            this.btnSalva.UseVisualStyleBackColor = true;
            this.btnSalva.Click += new System.EventHandler(this.btnSalva_Click);
            // 
            // btnModifica1
            // 
            this.btnModifica1.Location = new System.Drawing.Point(547, 115);
            this.btnModifica1.Name = "btnModifica1";
            this.btnModifica1.Size = new System.Drawing.Size(175, 29);
            this.btnModifica1.TabIndex = 11;
            this.btnModifica1.Text = "Calcola Dati Campionato";
            this.btnModifica1.UseVisualStyleBackColor = true;
            this.btnModifica1.Click += new System.EventHandler(this.btnModifica1_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(910, 75);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 16);
            this.label6.TabIndex = 18;
            this.label6.Text = "Cerca Squadra";
            // 
            // txtCerca
            // 
            this.txtCerca.Location = new System.Drawing.Point(913, 103);
            this.txtCerca.Name = "txtCerca";
            this.txtCerca.Size = new System.Drawing.Size(89, 22);
            this.txtCerca.TabIndex = 17;
            // 
            // btnCerca
            // 
            this.btnCerca.Location = new System.Drawing.Point(913, 136);
            this.btnCerca.Name = "btnCerca";
            this.btnCerca.Size = new System.Drawing.Size(113, 23);
            this.btnCerca.TabIndex = 16;
            this.btnCerca.Text = "Cerca Squadra";
            this.btnCerca.UseVisualStyleBackColor = true;
            this.btnCerca.Click += new System.EventHandler(this.btnCerca_Click);
            // 
            // lBPartite
            // 
            this.lBPartite.FormattingEnabled = true;
            this.lBPartite.ItemHeight = 16;
            this.lBPartite.Location = new System.Drawing.Point(15, 174);
            this.lBPartite.Name = "lBPartite";
            this.lBPartite.Size = new System.Drawing.Size(773, 244);
            this.lBPartite.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1069, 479);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtCerca);
            this.Controls.Add(this.btnCerca);
            this.Controls.Add(this.btnModifica1);
            this.Controls.Add(this.lBPartite);
            this.Controls.Add(this.btnSalva);
            this.Controls.Add(this.txtGoalOspite);
            this.Controls.Add(this.txtNomeOspite);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtGoalCasa);
            this.Controls.Add(this.txtNomeCasa);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNomeCasa;
        private System.Windows.Forms.TextBox txtGoalCasa;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtNomeOspite;
        private System.Windows.Forms.TextBox txtGoalOspite;
        private System.Windows.Forms.Button btnSalva;
        private System.Windows.Forms.Button btnModifica1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtCerca;
        private System.Windows.Forms.Button btnCerca;
        private System.Windows.Forms.ListBox lBPartite;
    }
}

