namespace CountingSortAPP1
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            grpInicio = new GroupBox();
            label2 = new Label();
            txtElements = new TextBox();
            label3 = new Label();
            numElements = new DomainUpDown();
            btnRandomElements = new Button();
            grpDataType = new GroupBox();
            rbMixed = new RadioButton();
            rbLetters = new RadioButton();
            rbWords = new RadioButton();
            rbInteger = new RadioButton();
            grpOrder = new GroupBox();
            rbDescending = new RadioButton();
            rbAscending = new RadioButton();
            btnOrder = new Button();
            btnClean = new Button();
            grpProcess = new GroupBox();
            txtProcess = new TextBox();
            txtResult = new TextBox();
            dgvCounts = new DataGridView();
            ELEMENTOS = new DataGridViewTextBoxColumn();
            CONTEO = new DataGridViewTextBoxColumn();
            grpCount = new GroupBox();
            lblCheck = new Label();
            label4 = new Label();
            grpRange = new GroupBox();
            lblMin = new Label();
            lblMax = new Label();
            numMin = new NumericUpDown();
            numMax = new NumericUpDown();
            btnBenchmark = new Button();
            grpInicio.SuspendLayout();
            grpDataType.SuspendLayout();
            grpOrder.SuspendLayout();
            grpProcess.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCounts).BeginInit();
            grpCount.SuspendLayout();
            grpRange.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMin).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMax).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI", 25.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.SteelBlue;
            label1.Location = new Point(407, 9);
            label1.Name = "label1";
            label1.Size = new Size(381, 60);
            label1.TabIndex = 0;
            label1.Text = "COUNTING SORT";
            // 
            // grpInicio
            // 
            grpInicio.Controls.Add(label2);
            grpInicio.Controls.Add(txtElements);
            grpInicio.Location = new Point(12, 112);
            grpInicio.Name = "grpInicio";
            grpInicio.Size = new Size(776, 154);
            grpInicio.TabIndex = 1;
            grpInicio.TabStop = false;
            grpInicio.Text = "INICIO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 23);
            label2.Name = "label2";
            label2.Size = new Size(155, 20);
            label2.TabIndex = 2;
            label2.Text = "Escribe los elementos:";
            // 
            // txtElements
            // 
            txtElements.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtElements.BackColor = Color.Gainsboro;
            txtElements.Location = new Point(12, 46);
            txtElements.Multiline = true;
            txtElements.Name = "txtElements";
            txtElements.Size = new Size(714, 85);
            txtElements.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.SkyBlue;
            label3.Location = new Point(845, 120);
            label3.Name = "label3";
            label3.Size = new Size(240, 28);
            label3.TabIndex = 2;
            label3.Text = "CANTIDAD A AGREGAR:";
            // 
            // numElements
            // 
            numElements.Items.Add("1");
            numElements.Items.Add("2");
            numElements.Items.Add("3");
            numElements.Items.Add("4");
            numElements.Items.Add("5");
            numElements.Items.Add("6");
            numElements.Items.Add("7");
            numElements.Items.Add("8");
            numElements.Items.Add("9");
            numElements.Items.Add("10");
            numElements.Location = new Point(891, 151);
            numElements.Name = "numElements";
            numElements.Size = new Size(150, 27);
            numElements.TabIndex = 3;
            numElements.Text = "10";
            // 
            // btnRandomElements
            // 
            btnRandomElements.BackColor = Color.LightSteelBlue;
            btnRandomElements.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRandomElements.Location = new Point(859, 184);
            btnRandomElements.Name = "btnRandomElements";
            btnRandomElements.Size = new Size(226, 54);
            btnRandomElements.TabIndex = 4;
            btnRandomElements.Text = "🔀 GENERA ELEMENTOS \r\nDE FORMA ALEATORIA\r\n\r\n";
            btnRandomElements.UseVisualStyleBackColor = false;
            btnRandomElements.Click += btnRandomElements_Click;
            // 
            // grpDataType
            // 
            grpDataType.Controls.Add(rbMixed);
            grpDataType.Controls.Add(rbLetters);
            grpDataType.Controls.Add(rbWords);
            grpDataType.Controls.Add(rbInteger);
            grpDataType.Location = new Point(12, 283);
            grpDataType.Name = "grpDataType";
            grpDataType.Size = new Size(250, 159);
            grpDataType.TabIndex = 5;
            grpDataType.TabStop = false;
            grpDataType.Text = "TIPO DE DATO:";
            // 
            // rbMixed
            // 
            rbMixed.AutoSize = true;
            rbMixed.Location = new Point(12, 125);
            rbMixed.Name = "rbMixed";
            rbMixed.Size = new Size(74, 24);
            rbMixed.TabIndex = 9;
            rbMixed.TabStop = true;
            rbMixed.Text = "MIXTO";
            rbMixed.UseVisualStyleBackColor = true;
            // 
            // rbLetters
            // 
            rbLetters.AutoSize = true;
            rbLetters.Location = new Point(12, 95);
            rbLetters.Name = "rbLetters";
            rbLetters.Size = new Size(80, 24);
            rbLetters.TabIndex = 9;
            rbLetters.TabStop = true;
            rbLetters.Text = "LETRAS";
            rbLetters.UseVisualStyleBackColor = true;
            // 
            // rbWords
            // 
            rbWords.AutoSize = true;
            rbWords.Location = new Point(12, 65);
            rbWords.Name = "rbWords";
            rbWords.Size = new Size(104, 24);
            rbWords.TabIndex = 7;
            rbWords.TabStop = true;
            rbWords.Text = "PALABRAS ";
            rbWords.UseVisualStyleBackColor = true;
            // 
            // rbInteger
            // 
            rbInteger.AutoSize = true;
            rbInteger.Location = new Point(12, 35);
            rbInteger.Name = "rbInteger";
            rbInteger.Size = new Size(97, 24);
            rbInteger.TabIndex = 6;
            rbInteger.TabStop = true;
            rbInteger.Text = "ENTEROS ";
            rbInteger.UseVisualStyleBackColor = true;
            // 
            // grpOrder
            // 
            grpOrder.Controls.Add(rbDescending);
            grpOrder.Controls.Add(rbAscending);
            grpOrder.Location = new Point(279, 283);
            grpOrder.Name = "grpOrder";
            grpOrder.Size = new Size(190, 108);
            grpOrder.TabIndex = 6;
            grpOrder.TabStop = false;
            grpOrder.Text = "ORDEN:";
            // 
            // rbDescending
            // 
            rbDescending.AutoSize = true;
            rbDescending.Location = new Point(6, 56);
            rbDescending.Name = "rbDescending";
            rbDescending.Size = new Size(131, 24);
            rbDescending.TabIndex = 7;
            rbDescending.TabStop = true;
            rbDescending.Text = "DESCENDENTE";
            rbDescending.UseVisualStyleBackColor = true;
            rbDescending.CheckedChanged += rbDescending_CheckedChanged;
            // 
            // rbAscending
            // 
            rbAscending.AutoSize = true;
            rbAscending.Location = new Point(6, 26);
            rbAscending.Name = "rbAscending";
            rbAscending.Size = new Size(126, 24);
            rbAscending.TabIndex = 7;
            rbAscending.TabStop = true;
            rbAscending.Text = "ASCENDENTE ";
            rbAscending.UseVisualStyleBackColor = true;
            rbAscending.CheckedChanged += rbAscending_CheckedChanged;
            // 
            // btnOrder
            // 
            btnOrder.BackColor = Color.LightSteelBlue;
            btnOrder.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnOrder.Location = new Point(526, 318);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(200, 45);
            btnOrder.TabIndex = 7;
            btnOrder.Text = "↕️ ORDENAR";
            btnOrder.UseVisualStyleBackColor = false;
            btnOrder.Click += btnOrder_Click;
            // 
            // btnClean
            // 
            btnClean.BackColor = Color.LightSeaGreen;
            btnClean.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClean.Location = new Point(748, 318);
            btnClean.Name = "btnClean";
            btnClean.Size = new Size(181, 45);
            btnClean.TabIndex = 8;
            btnClean.Text = "\U0001f9f9 LIMPIAR";
            btnClean.UseVisualStyleBackColor = false;
            btnClean.Click += btnClean_Click;
            // 
            // grpProcess
            // 
            grpProcess.Controls.Add(txtProcess);
            grpProcess.Location = new Point(13, 470);
            grpProcess.Name = "grpProcess";
            grpProcess.Size = new Size(639, 202);
            grpProcess.TabIndex = 9;
            grpProcess.TabStop = false;
            grpProcess.Text = "PROCESO:";
            // 
            // txtProcess
            // 
            txtProcess.BackColor = Color.Gainsboro;
            txtProcess.Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProcess.Location = new Point(10, 25);
            txtProcess.Multiline = true;
            txtProcess.Name = "txtProcess";
            txtProcess.ReadOnly = true;
            txtProcess.ScrollBars = ScrollBars.Vertical;
            txtProcess.Size = new Size(619, 168);
            txtProcess.TabIndex = 0;
            // 
            // txtResult
            // 
            txtResult.BackColor = Color.Gainsboro;
            txtResult.Location = new Point(12, 689);
            txtResult.Multiline = true;
            txtResult.Name = "txtResult";
            txtResult.Size = new Size(559, 85);
            txtResult.TabIndex = 10;
            // 
            // dgvCounts
            // 
            dgvCounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCounts.Columns.AddRange(new DataGridViewColumn[] { ELEMENTOS, CONTEO });
            dgvCounts.Location = new Point(39, 35);
            dgvCounts.Name = "dgvCounts";
            dgvCounts.RowHeadersWidth = 51;
            dgvCounts.Size = new Size(319, 218);
            dgvCounts.TabIndex = 10;
            // 
            // ELEMENTOS
            // 
            ELEMENTOS.HeaderText = "ELEMENTOS";
            ELEMENTOS.MinimumWidth = 6;
            ELEMENTOS.Name = "ELEMENTOS";
            ELEMENTOS.Width = 125;
            // 
            // CONTEO
            // 
            CONTEO.HeaderText = "CONTEO";
            CONTEO.MinimumWidth = 6;
            CONTEO.Name = "CONTEO";
            CONTEO.Width = 125;
            // 
            // grpCount
            // 
            grpCount.Controls.Add(dgvCounts);
            grpCount.Location = new Point(709, 470);
            grpCount.Name = "grpCount";
            grpCount.Size = new Size(401, 282);
            grpCount.TabIndex = 11;
            grpCount.TabStop = false;
            grpCount.Text = "CONTEO ELEMENTOS:";
            // 
            // lblCheck
            // 
            lblCheck.AutoSize = true;
            lblCheck.Location = new Point(12, 789);
            lblCheck.Name = "lblCheck";
            lblCheck.Size = new Size(55, 20);
            lblCheck.TabIndex = 12;
            lblCheck.Text = "LISTO...";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.MidnightBlue;
            label4.Location = new Point(362, 69);
            label4.Name = "label4";
            label4.Size = new Size(497, 31);
            label4.TabIndex = 13;
            label4.Text = "\"ORDENAR CONTANDO, NO COMPARANDO\"";
            // 
            // grpRange
            // 
            grpRange.Controls.Add(lblMin);
            grpRange.Controls.Add(lblMax);
            grpRange.Controls.Add(numMin);
            grpRange.Controls.Add(numMax);
            grpRange.Location = new Point(950, 283);
            grpRange.Name = "grpRange";
            grpRange.Size = new Size(220, 108);
            grpRange.TabIndex = 14;
            grpRange.TabStop = false;
            grpRange.Text = "RANGO (ENTEROS):";
            // 
            // lblMin
            // 
            lblMin.AutoSize = true;
            lblMin.Location = new Point(12, 31);
            lblMin.Name = "lblMin";
            lblMin.Size = new Size(54, 20);
            lblMin.TabIndex = 0;
            lblMin.Text = "Desde:";
            // 
            // lblMax
            // 
            lblMax.AutoSize = true;
            lblMax.Location = new Point(12, 68);
            lblMax.Name = "lblMax";
            lblMax.Size = new Size(50, 20);
            lblMax.TabIndex = 2;
            lblMax.Text = "Hasta:";
            // 
            // numMin
            // 
            numMin.Location = new Point(80, 28);
            numMin.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numMin.Minimum = new decimal(new int[] { 9999, 0, 0, int.MinValue });
            numMin.Name = "numMin";
            numMin.Size = new Size(120, 27);
            numMin.TabIndex = 1;
            numMin.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numMax
            // 
            numMax.Location = new Point(80, 65);
            numMax.Maximum = new decimal(new int[] { 9999, 0, 0, 0 });
            numMax.Minimum = new decimal(new int[] { 9999, 0, 0, int.MinValue });
            numMax.Name = "numMax";
            numMax.Size = new Size(120, 27);
            numMax.TabIndex = 3;
            numMax.Value = new decimal(new int[] { 100, 0, 0, 0 });
            // 
            // btnBenchmark
            // 
            btnBenchmark.BackColor = Color.SteelBlue;
            btnBenchmark.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnBenchmark.ForeColor = Color.Black;
            btnBenchmark.Location = new Point(526, 378);
            btnBenchmark.Name = "btnBenchmark";
            btnBenchmark.Size = new Size(403, 45);
            btnBenchmark.TabIndex = 15;
            btnBenchmark.Text = "⏱️ COMPARAR RENDIMIENTO (BENCHMARK)";
            btnBenchmark.UseVisualStyleBackColor = false;
            btnBenchmark.Click += btnBenchmark_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1190, 837);
            Controls.Add(txtResult);
            Controls.Add(label4);
            Controls.Add(lblCheck);
            Controls.Add(grpRange);
            Controls.Add(grpCount);
            Controls.Add(grpProcess);
            Controls.Add(btnBenchmark);
            Controls.Add(btnClean);
            Controls.Add(btnOrder);
            Controls.Add(grpOrder);
            Controls.Add(grpDataType);
            Controls.Add(btnRandomElements);
            Controls.Add(numElements);
            Controls.Add(label3);
            Controls.Add(grpInicio);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Counting Sort App";
            grpInicio.ResumeLayout(false);
            grpInicio.PerformLayout();
            grpDataType.ResumeLayout(false);
            grpDataType.PerformLayout();
            grpOrder.ResumeLayout(false);
            grpOrder.PerformLayout();
            grpProcess.ResumeLayout(false);
            grpProcess.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCounts).EndInit();
            grpCount.ResumeLayout(false);
            grpRange.ResumeLayout(false);
            grpRange.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMin).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMax).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox grpInicio;
        private TextBox txtElements;
        private Label label2;
        private Label label3;
        private DomainUpDown numElements;
        private Button btnRandomElements;
        private GroupBox grpDataType;
        private RadioButton rbInteger;
        private GroupBox grpOrder;
        private RadioButton rbDescending;
        private RadioButton rbAscending;
        private RadioButton rbWords;
        private Button btnOrder;
        private Button btnClean;
        private Button btnBenchmark;
        private RadioButton rbMixed;
        private RadioButton rbLetters;
        private GroupBox grpProcess;
        private TextBox txtResult;
        private DataGridView dgvCounts;
        private DataGridViewTextBoxColumn ELEMENTOS;
        private DataGridViewTextBoxColumn CONTEO;
        private GroupBox grpCount;
        private Label lblCheck;
        private Label label4;
        private TextBox txtProcess;
        private GroupBox grpRange;
        private Label lblMin;
        private Label lblMax;
        private NumericUpDown numMin;
        private NumericUpDown numMax;
    }
}
