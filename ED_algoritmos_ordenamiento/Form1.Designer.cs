namespace ED_algoritmos_ordenamiento
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        // Controles
        private System.Windows.Forms.NumericUpDown nudSize;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.ListBox lbOriginal;
        private System.Windows.Forms.ListBox lbSorted;
        private System.Windows.Forms.Label lblOriginalTitle;
        private System.Windows.Forms.Label lblSortedTitle;
        private System.Windows.Forms.Label lblStats;
        private System.Windows.Forms.Label lblDivisiones;
        private System.Windows.Forms.Label lblMezclas;

        // Paneles y Contenedores
        private System.Windows.Forms.Panel topPanel;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.SplitContainer splitContainer;

        // Controles de Selección
        private System.Windows.Forms.ComboBox cbComparison;
        private System.Windows.Forms.ComboBox cbNonComparison;
        private System.Windows.Forms.Button btnRunComparison;
        private System.Windows.Forms.Button btnRunNonComparison;
        private System.Windows.Forms.Label lblComparisonTitle;
        private System.Windows.Forms.Label lblNonComparisonTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.topPanel = new System.Windows.Forms.Panel();
            this.lblSizeTitle = new System.Windows.Forms.Label();
            this.nudSize = new System.Windows.Forms.NumericUpDown();
            this.lblComparisonTitle = new System.Windows.Forms.Label();
            this.cbComparison = new System.Windows.Forms.ComboBox();
            this.btnRunComparison = new System.Windows.Forms.Button();
            this.lblNonComparisonTitle = new System.Windows.Forms.Label();
            this.cbNonComparison = new System.Windows.Forms.ComboBox();
            this.btnRunNonComparison = new System.Windows.Forms.Button();
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.lblStats = new System.Windows.Forms.Label();
            this.lblMezclas = new System.Windows.Forms.Label();
            this.lblDivisiones = new System.Windows.Forms.Label();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.lbOriginal = new System.Windows.Forms.ListBox();
            this.lblOriginalTitle = new System.Windows.Forms.Label();
            this.lbSorted = new System.Windows.Forms.ListBox();
            this.lblSortedTitle = new System.Windows.Forms.Label();
            this.topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSize)).BeginInit();
            this.bottomPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            this.SuspendLayout();
            // 
            // topPanel
            // 
            this.topPanel.BackColor = System.Drawing.Color.LavenderBlush;
            this.topPanel.Controls.Add(this.lblSizeTitle);
            this.topPanel.Controls.Add(this.nudSize);
            this.topPanel.Controls.Add(this.lblComparisonTitle);
            this.topPanel.Controls.Add(this.cbComparison);
            this.topPanel.Controls.Add(this.btnRunComparison);
            this.topPanel.Controls.Add(this.lblNonComparisonTitle);
            this.topPanel.Controls.Add(this.cbNonComparison);
            this.topPanel.Controls.Add(this.btnRunNonComparison);
            this.topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.topPanel.Location = new System.Drawing.Point(0, 0);
            this.topPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.topPanel.Name = "topPanel";
            this.topPanel.Padding = new System.Windows.Forms.Padding(20, 16, 20, 16);
            this.topPanel.Size = new System.Drawing.Size(1000, 88);
            this.topPanel.TabIndex = 2;
            // 
            // lblSizeTitle
            // 
            this.lblSizeTitle.AutoSize = true;
            this.lblSizeTitle.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold);
            this.lblSizeTitle.Location = new System.Drawing.Point(20, 12);
            this.lblSizeTitle.Name = "lblSizeTitle";
            this.lblSizeTitle.Size = new System.Drawing.Size(103, 23);
            this.lblSizeTitle.TabIndex = 1;
            this.lblSizeTitle.Text = "Tamaño (N)";
            // 
            // nudSize
            // 
            this.nudSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F);
            this.nudSize.Location = new System.Drawing.Point(23, 36);
            this.nudSize.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.nudSize.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.nudSize.Minimum = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.nudSize.Name = "nudSize";
            this.nudSize.Size = new System.Drawing.Size(100, 27);
            this.nudSize.TabIndex = 2;
            this.nudSize.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblComparisonTitle
            // 
            this.lblComparisonTitle.AutoSize = true;
            this.lblComparisonTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblComparisonTitle.Location = new System.Drawing.Point(180, 14);
            this.lblComparisonTitle.Name = "lblComparisonTitle";
            this.lblComparisonTitle.Size = new System.Drawing.Size(184, 20);
            this.lblComparisonTitle.TabIndex = 10;
            this.lblComparisonTitle.Text = "Algoritmos Comparación";
            // 
            // cbComparison
            // 
            this.cbComparison.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbComparison.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbComparison.FormattingEnabled = true;
            this.cbComparison.Location = new System.Drawing.Point(180, 35);
            this.cbComparison.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbComparison.Name = "cbComparison";
            this.cbComparison.Size = new System.Drawing.Size(200, 31);
            this.cbComparison.TabIndex = 11;
            // 
            // btnRunComparison
            // 
            this.btnRunComparison.BackColor = System.Drawing.Color.LightBlue;
            this.btnRunComparison.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunComparison.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunComparison.ForeColor = System.Drawing.Color.Black;
            this.btnRunComparison.Location = new System.Drawing.Point(390, 34);
            this.btnRunComparison.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRunComparison.Name = "btnRunComparison";
            this.btnRunComparison.Size = new System.Drawing.Size(90, 34);
            this.btnRunComparison.TabIndex = 12;
            this.btnRunComparison.Text = "Ordenar";
            this.btnRunComparison.UseVisualStyleBackColor = false;
            this.btnRunComparison.Click += new System.EventHandler(this.BtnRunComparison_Click);
            // 
            // lblNonComparisonTitle
            // 
            this.lblNonComparisonTitle.AutoSize = true;
            this.lblNonComparisonTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblNonComparisonTitle.Location = new System.Drawing.Point(530, 14);
            this.lblNonComparisonTitle.Name = "lblNonComparisonTitle";
            this.lblNonComparisonTitle.Size = new System.Drawing.Size(209, 20);
            this.lblNonComparisonTitle.TabIndex = 13;
            this.lblNonComparisonTitle.Text = "Algoritmos No Comparación";
            // 
            // cbNonComparison
            // 
            this.cbNonComparison.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbNonComparison.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cbNonComparison.FormattingEnabled = true;
            this.cbNonComparison.Location = new System.Drawing.Point(530, 35);
            this.cbNonComparison.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbNonComparison.Name = "cbNonComparison";
            this.cbNonComparison.Size = new System.Drawing.Size(200, 31);
            this.cbNonComparison.TabIndex = 14;
            // 
            // btnRunNonComparison
            // 
            this.btnRunNonComparison.BackColor = System.Drawing.Color.DarkSeaGreen;
            this.btnRunNonComparison.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunNonComparison.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRunNonComparison.ForeColor = System.Drawing.Color.Black;
            this.btnRunNonComparison.Location = new System.Drawing.Point(740, 34);
            this.btnRunNonComparison.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnRunNonComparison.Name = "btnRunNonComparison";
            this.btnRunNonComparison.Size = new System.Drawing.Size(90, 34);
            this.btnRunNonComparison.TabIndex = 15;
            this.btnRunNonComparison.Text = "Ordenar";
            this.btnRunNonComparison.UseVisualStyleBackColor = false;
            this.btnRunNonComparison.Click += new System.EventHandler(this.BtnRunNonComparison_Click);
            // 
            // bottomPanel
            // 
            this.bottomPanel.BackColor = System.Drawing.Color.LightYellow;
            this.bottomPanel.Controls.Add(this.lblStats);
            this.bottomPanel.Controls.Add(this.lblMezclas);
            this.bottomPanel.Controls.Add(this.lblDivisiones);
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Location = new System.Drawing.Point(0, 640);
            this.bottomPanel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.bottomPanel.Name = "bottomPanel";
            this.bottomPanel.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.bottomPanel.Size = new System.Drawing.Size(1000, 160);
            this.bottomPanel.TabIndex = 1;
            // 
            // lblStats
            // 
            this.lblStats.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStats.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold);
            this.lblStats.Location = new System.Drawing.Point(10, 72);
            this.lblStats.Name = "lblStats";
            this.lblStats.Size = new System.Drawing.Size(980, 80);
            this.lblStats.TabIndex = 0;
            this.lblStats.Text = "Seleccione un algoritmo y presione Ordenar...";
            this.lblStats.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // lblMezclas
            // 
            this.lblMezclas.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblMezclas.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblMezclas.Location = new System.Drawing.Point(10, 40);
            this.lblMezclas.Name = "lblMezclas";
            this.lblMezclas.Size = new System.Drawing.Size(980, 32);
            this.lblMezclas.TabIndex = 1;
            this.lblMezclas.Text = "Mezclas: -";
            this.lblMezclas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblDivisiones
            // 
            this.lblDivisiones.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblDivisiones.Font = new System.Drawing.Font("Consolas", 10F, System.Drawing.FontStyle.Bold);
            this.lblDivisiones.Location = new System.Drawing.Point(10, 8);
            this.lblDivisiones.Name = "lblDivisiones";
            this.lblDivisiones.Size = new System.Drawing.Size(980, 32);
            this.lblDivisiones.TabIndex = 2;
            this.lblDivisiones.Text = "Divisiones: -";
            this.lblDivisiones.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 88);
            this.splitContainer.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.splitContainer.Name = "splitContainer";
            // 
            // splitContainer.Panel1
            // 
            this.splitContainer.Panel1.Controls.Add(this.lbOriginal);
            this.splitContainer.Panel1.Controls.Add(this.lblOriginalTitle);
            this.splitContainer.Panel1.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            // 
            // splitContainer.Panel2
            // 
            this.splitContainer.Panel2.Controls.Add(this.lbSorted);
            this.splitContainer.Panel2.Controls.Add(this.lblSortedTitle);
            this.splitContainer.Panel2.Padding = new System.Windows.Forms.Padding(10, 8, 10, 8);
            this.splitContainer.Size = new System.Drawing.Size(1000, 552);
            this.splitContainer.SplitterDistance = 490;
            this.splitContainer.TabIndex = 0;
            // 
            // lbOriginal
            // 
            this.lbOriginal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbOriginal.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbOriginal.FormattingEnabled = true;
            this.lbOriginal.ItemHeight = 25;
            this.lbOriginal.Location = new System.Drawing.Point(10, 34);
            this.lbOriginal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbOriginal.Name = "lbOriginal";
            this.lbOriginal.Size = new System.Drawing.Size(470, 510);
            this.lbOriginal.TabIndex = 0;
            // 
            // lblOriginalTitle
            // 
            this.lblOriginalTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblOriginalTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblOriginalTitle.Location = new System.Drawing.Point(10, 8);
            this.lblOriginalTitle.Name = "lblOriginalTitle";
            this.lblOriginalTitle.Size = new System.Drawing.Size(470, 26);
            this.lblOriginalTitle.TabIndex = 1;
            this.lblOriginalTitle.Text = "Arreglo Original";
            this.lblOriginalTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbSorted
            // 
            this.lbSorted.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbSorted.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lbSorted.FormattingEnabled = true;
            this.lbSorted.ItemHeight = 25;
            this.lbSorted.Location = new System.Drawing.Point(10, 34);
            this.lbSorted.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.lbSorted.Name = "lbSorted";
            this.lbSorted.Size = new System.Drawing.Size(486, 510);
            this.lbSorted.TabIndex = 0;
            // 
            // lblSortedTitle
            // 
            this.lblSortedTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblSortedTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSortedTitle.Location = new System.Drawing.Point(10, 8);
            this.lblSortedTitle.Name = "lblSortedTitle";
            this.lblSortedTitle.Size = new System.Drawing.Size(486, 26);
            this.lblSortedTitle.TabIndex = 1;
            this.lblSortedTitle.Text = "Arreglo Ordenado";
            this.lblSortedTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 800);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.bottomPanel);
            this.Controls.Add(this.topPanel);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Form1";
            this.Text = "Proyecto: Algoritmos de Ordenamiento";
            this.topPanel.ResumeLayout(false);
            this.topPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudSize)).EndInit();
            this.bottomPanel.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}