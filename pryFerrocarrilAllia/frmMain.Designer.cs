namespace pryFerrocarrilAllia
{
    partial class frmMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmMain));
            this.pPrincipal = new System.Windows.Forms.Panel();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.numDias = new System.Windows.Forms.NumericUpDown();
            this.txtDistancia = new System.Windows.Forms.TextBox();
            this.lblEstadia = new System.Windows.Forms.Label();
            this.lblDistancia = new System.Windows.Forms.Label();
            this.lblBoletos = new System.Windows.Forms.Label();
            this.pSecundario = new System.Windows.Forms.Panel();
            this.dgvTabla = new System.Windows.Forms.DataGridView();
            this.distancia = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dias = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.precio = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pPrincipal.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDias)).BeginInit();
            this.pSecundario.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTabla)).BeginInit();
            this.SuspendLayout();
            // 
            // pPrincipal
            // 
            this.pPrincipal.BackColor = System.Drawing.Color.DarkGray;
            this.pPrincipal.Controls.Add(this.btnCalcular);
            this.pPrincipal.Controls.Add(this.numDias);
            this.pPrincipal.Controls.Add(this.txtDistancia);
            this.pPrincipal.Controls.Add(this.lblEstadia);
            this.pPrincipal.Controls.Add(this.lblDistancia);
            this.pPrincipal.Controls.Add(this.lblBoletos);
            this.pPrincipal.Location = new System.Drawing.Point(28, 28);
            this.pPrincipal.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pPrincipal.Name = "pPrincipal";
            this.pPrincipal.Size = new System.Drawing.Size(389, 235);
            this.pPrincipal.TabIndex = 0;
            // 
            // btnCalcular
            // 
            this.btnCalcular.Font = new System.Drawing.Font("Palatino Linotype", 12F);
            this.btnCalcular.Location = new System.Drawing.Point(180, 174);
            this.btnCalcular.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(183, 39);
            this.btnCalcular.TabIndex = 2;
            this.btnCalcular.Text = "Calcular";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            // 
            // numDias
            // 
            this.numDias.Font = new System.Drawing.Font("Palatino Linotype", 12F);
            this.numDias.Location = new System.Drawing.Point(180, 118);
            this.numDias.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numDias.Maximum = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numDias.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDias.Name = "numDias";
            this.numDias.Size = new System.Drawing.Size(183, 34);
            this.numDias.TabIndex = 1;
            this.numDias.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // txtDistancia
            // 
            this.txtDistancia.Font = new System.Drawing.Font("Palatino Linotype", 12F);
            this.txtDistancia.Location = new System.Drawing.Point(180, 57);
            this.txtDistancia.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDistancia.Name = "txtDistancia";
            this.txtDistancia.Size = new System.Drawing.Size(181, 34);
            this.txtDistancia.TabIndex = 0;
            this.txtDistancia.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtDistancia_KeyPress);
            // 
            // lblEstadia
            // 
            this.lblEstadia.AutoSize = true;
            this.lblEstadia.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEstadia.Location = new System.Drawing.Point(19, 121);
            this.lblEstadia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEstadia.Name = "lblEstadia";
            this.lblEstadia.Size = new System.Drawing.Size(154, 27);
            this.lblEstadia.TabIndex = 3;
            this.lblEstadia.Text = "Días de estadía ";
            // 
            // lblDistancia
            // 
            this.lblDistancia.AutoSize = true;
            this.lblDistancia.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDistancia.Location = new System.Drawing.Point(19, 65);
            this.lblDistancia.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDistancia.Name = "lblDistancia";
            this.lblDistancia.Size = new System.Drawing.Size(145, 27);
            this.lblDistancia.TabIndex = 2;
            this.lblDistancia.Text = "Distancia (km)";
            // 
            // lblBoletos
            // 
            this.lblBoletos.AutoSize = true;
            this.lblBoletos.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBoletos.Location = new System.Drawing.Point(147, 12);
            this.lblBoletos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblBoletos.Name = "lblBoletos";
            this.lblBoletos.Size = new System.Drawing.Size(78, 27);
            this.lblBoletos.TabIndex = 1;
            this.lblBoletos.Text = "Boletos";
            // 
            // pSecundario
            // 
            this.pSecundario.BackColor = System.Drawing.Color.DarkGray;
            this.pSecundario.Controls.Add(this.dgvTabla);
            this.pSecundario.Location = new System.Drawing.Point(425, 28);
            this.pSecundario.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pSecundario.Name = "pSecundario";
            this.pSecundario.Size = new System.Drawing.Size(512, 235);
            this.pSecundario.TabIndex = 1;
            // 
            // dgvTabla
            // 
            this.dgvTabla.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTabla.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.distancia,
            this.dias,
            this.precio});
            this.dgvTabla.Location = new System.Drawing.Point(4, 4);
            this.dgvTabla.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvTabla.Name = "dgvTabla";
            this.dgvTabla.RowHeadersWidth = 51;
            this.dgvTabla.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTabla.Size = new System.Drawing.Size(504, 228);
            this.dgvTabla.TabIndex = 5;
            // 
            // distancia
            // 
            this.distancia.HeaderText = "Distancia";
            this.distancia.MinimumWidth = 6;
            this.distancia.Name = "distancia";
            this.distancia.Width = 125;
            // 
            // dias
            // 
            this.dias.HeaderText = "Días de estadia";
            this.dias.MinimumWidth = 6;
            this.dias.Name = "dias";
            this.dias.Width = 125;
            // 
            // precio
            // 
            this.precio.HeaderText = "Precio";
            this.precio.MinimumWidth = 6;
            this.precio.Name = "precio";
            this.precio.Width = 125;
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.ClientSize = new System.Drawing.Size(962, 291);
            this.Controls.Add(this.pSecundario);
            this.Controls.Add(this.pPrincipal);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Organizacíon Ferrocarril";
            this.pPrincipal.ResumeLayout(false);
            this.pPrincipal.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDias)).EndInit();
            this.pSecundario.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTabla)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pPrincipal;
        private System.Windows.Forms.Label lblEstadia;
        private System.Windows.Forms.Label lblDistancia;
        private System.Windows.Forms.Label lblBoletos;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.NumericUpDown numDias;
        private System.Windows.Forms.TextBox txtDistancia;
        private System.Windows.Forms.Panel pSecundario;
        private System.Windows.Forms.DataGridView dgvTabla;
        private System.Windows.Forms.DataGridViewTextBoxColumn distancia;
        private System.Windows.Forms.DataGridViewTextBoxColumn dias;
        private System.Windows.Forms.DataGridViewTextBoxColumn precio;
    }
}