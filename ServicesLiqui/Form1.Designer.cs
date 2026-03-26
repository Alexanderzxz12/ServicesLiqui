namespace ServicesLiqui
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.panel1 = new System.Windows.Forms.Panel();
            this.label5 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.datalistadoLiqui8 = new System.Windows.Forms.DataGridView();
            this.timerOcultarSistema = new System.Windows.Forms.Timer(this.components);
            this.timerEjecutar = new System.Windows.Forms.Timer(this.components);
            this.datalistadoLiqui9 = new System.Windows.Forms.DataGridView();
            this.datalistadoLiqui10 = new System.Windows.Forms.DataGridView();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datalistadoLiqui8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datalistadoLiqui9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.datalistadoLiqui10)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(661, 25);
            this.panel1.TabIndex = 8;
            // 
            // label5
            // 
            this.label5.Dock = System.Windows.Forms.DockStyle.Left;
            this.label5.Font = new System.Drawing.Font("Calibri", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(24, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(169, 25);
            this.label5.TabIndex = 1;
            this.label5.Text = "Listado de Liquidaciones";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Dock = System.Windows.Forms.DockStyle.Left;
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(0, 0);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 3, 3, 10);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Padding = new System.Windows.Forms.Padding(10, 0, 0, 5);
            this.pictureBox1.Size = new System.Drawing.Size(24, 25);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // datalistadoLiqui8
            // 
            this.datalistadoLiqui8.AllowUserToAddRows = false;
            this.datalistadoLiqui8.AllowUserToDeleteRows = false;
            this.datalistadoLiqui8.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.datalistadoLiqui8.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datalistadoLiqui8.Location = new System.Drawing.Point(12, 41);
            this.datalistadoLiqui8.Name = "datalistadoLiqui8";
            this.datalistadoLiqui8.ReadOnly = true;
            this.datalistadoLiqui8.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.datalistadoLiqui8.Size = new System.Drawing.Size(637, 84);
            this.datalistadoLiqui8.TabIndex = 8;
            // 
            // timerOcultarSistema
            // 
            this.timerOcultarSistema.Enabled = true;
            this.timerOcultarSistema.Interval = 1;
            this.timerOcultarSistema.Tick += new System.EventHandler(this.timerOcultarSistema_Tick);
            // 
            // timerEjecutar
            // 
            this.timerEjecutar.Interval = 60000;
            this.timerEjecutar.Tick += new System.EventHandler(this.timerEjecutar_Tick);
            // 
            // datalistadoLiqui9
            // 
            this.datalistadoLiqui9.AllowUserToAddRows = false;
            this.datalistadoLiqui9.AllowUserToDeleteRows = false;
            this.datalistadoLiqui9.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.datalistadoLiqui9.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datalistadoLiqui9.Location = new System.Drawing.Point(12, 131);
            this.datalistadoLiqui9.Name = "datalistadoLiqui9";
            this.datalistadoLiqui9.ReadOnly = true;
            this.datalistadoLiqui9.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.datalistadoLiqui9.Size = new System.Drawing.Size(637, 84);
            this.datalistadoLiqui9.TabIndex = 9;
            // 
            // datalistadoLiqui10
            // 
            this.datalistadoLiqui10.AllowUserToAddRows = false;
            this.datalistadoLiqui10.AllowUserToDeleteRows = false;
            this.datalistadoLiqui10.BackgroundColor = System.Drawing.SystemColors.ControlDarkDark;
            this.datalistadoLiqui10.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.datalistadoLiqui10.Location = new System.Drawing.Point(12, 221);
            this.datalistadoLiqui10.Name = "datalistadoLiqui10";
            this.datalistadoLiqui10.ReadOnly = true;
            this.datalistadoLiqui10.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.datalistadoLiqui10.Size = new System.Drawing.Size(637, 84);
            this.datalistadoLiqui10.TabIndex = 10;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(661, 407);
            this.Controls.Add(this.datalistadoLiqui10);
            this.Controls.Add(this.datalistadoLiqui9);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.datalistadoLiqui8);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datalistadoLiqui8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datalistadoLiqui9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.datalistadoLiqui10)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.DataGridView datalistadoLiqui8;
        private System.Windows.Forms.PictureBox pictureBox1;
        public System.Windows.Forms.Timer timerOcultarSistema;
        public System.Windows.Forms.Timer timerEjecutar;
        private System.Windows.Forms.DataGridView datalistadoLiqui9;
        private System.Windows.Forms.DataGridView datalistadoLiqui10;
    }
}

