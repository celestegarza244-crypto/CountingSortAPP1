namespace CountingSortAPP1
{
    partial class BenchmarkForm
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

        #region Windows Form Designer generated code

        // Layout note: the whole window is built with TableLayoutPanel / FlowLayoutPanel / SplitContainer
        // and Dock, so no control has a fixed position or size: everything adapts to the window.
        private void InitializeComponent()
        {
            rootLayout = new TableLayoutPanel();
            lblBuildWarning = new Label();
            grpSettings = new GroupBox();
            settingsLayout = new TableLayoutPanel();
            lblSizes = new Label();
            txtSizes = new TextBox();
            lblRepetitions = new Label();
            numRepetitions = new NumericUpDown();
            lblMinValue = new Label();
            numMinValue = new NumericUpDown();
            lblMaxValue = new Label();
            numMaxValue = new NumericUpDown();
            lblAlgorithms = new Label();
            clbAlgorithms = new CheckedListBox();
            buttonsPanel = new FlowLayoutPanel();
            btnRun = new Button();
            btnCancel = new Button();
            btnExport = new Button();
            btnClose = new Button();
            splitResults = new SplitContainer();
            grpResults = new GroupBox();
            dgvResults = new DataGridView();
            grpChart = new GroupBox();
            chartLayout = new TableLayoutPanel();
            chkLogScale = new CheckBox();
            benchmarkChart = new BenchmarkChart();
            statusStrip = new StatusStrip();
            progressBar = new ToolStripProgressBar();
            lblStatus = new ToolStripStatusLabel();
            rootLayout.SuspendLayout();
            grpSettings.SuspendLayout();
            settingsLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numRepetitions).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinValue).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaxValue).BeginInit();
            buttonsPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitResults).BeginInit();
            splitResults.Panel1.SuspendLayout();
            splitResults.Panel2.SuspendLayout();
            splitResults.SuspendLayout();
            grpResults.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvResults).BeginInit();
            grpChart.SuspendLayout();
            chartLayout.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // rootLayout
            // 
            rootLayout.ColumnCount = 1;
            rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            rootLayout.Controls.Add(lblBuildWarning, 0, 0);
            rootLayout.Controls.Add(grpSettings, 0, 1);
            rootLayout.Controls.Add(splitResults, 0, 2);
            rootLayout.Dock = DockStyle.Fill;
            rootLayout.Location = new Point(0, 0);
            rootLayout.Name = "rootLayout";
            rootLayout.Padding = new Padding(8);
            rootLayout.RowCount = 3;
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle());
            rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            rootLayout.Size = new Size(1100, 677);
            rootLayout.TabIndex = 0;
            // 
            // lblBuildWarning
            // 
            lblBuildWarning.AutoSize = true;
            lblBuildWarning.Dock = DockStyle.Fill;
            lblBuildWarning.ForeColor = Color.DarkOrange;
            lblBuildWarning.Location = new Point(11, 8);
            lblBuildWarning.Name = "lblBuildWarning";
            lblBuildWarning.Size = new Size(1078, 20);
            lblBuildWarning.TabIndex = 0;
            lblBuildWarning.TextAlign = ContentAlignment.MiddleLeft;
            lblBuildWarning.Visible = false;
            // 
            // grpSettings
            // 
            grpSettings.AutoSize = true;
            grpSettings.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            grpSettings.Controls.Add(settingsLayout);
            grpSettings.Dock = DockStyle.Fill;
            grpSettings.Location = new Point(11, 31);
            grpSettings.Name = "grpSettings";
            grpSettings.Size = new Size(1078, 264);
            grpSettings.TabIndex = 1;
            grpSettings.TabStop = false;
            grpSettings.Text = "CONFIGURACIÓN:";
            // 
            // settingsLayout
            // 
            settingsLayout.AutoSize = true;
            settingsLayout.ColumnCount = 4;
            settingsLayout.ColumnStyles.Add(new ColumnStyle());
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            settingsLayout.ColumnStyles.Add(new ColumnStyle());
            settingsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            settingsLayout.Controls.Add(lblSizes, 0, 0);
            settingsLayout.Controls.Add(txtSizes, 1, 0);
            settingsLayout.Controls.Add(lblRepetitions, 0, 1);
            settingsLayout.Controls.Add(numRepetitions, 1, 1);
            settingsLayout.Controls.Add(lblMinValue, 0, 2);
            settingsLayout.Controls.Add(numMinValue, 1, 2);
            settingsLayout.Controls.Add(lblMaxValue, 0, 3);
            settingsLayout.Controls.Add(numMaxValue, 1, 3);
            settingsLayout.Controls.Add(lblAlgorithms, 2, 0);
            settingsLayout.Controls.Add(clbAlgorithms, 3, 0);
            settingsLayout.Controls.Add(buttonsPanel, 0, 4);
            settingsLayout.Dock = DockStyle.Top;
            settingsLayout.Location = new Point(3, 23);
            settingsLayout.Name = "settingsLayout";
            settingsLayout.Padding = new Padding(6);
            settingsLayout.RowCount = 5;
            settingsLayout.RowStyles.Add(new RowStyle());
            settingsLayout.RowStyles.Add(new RowStyle());
            settingsLayout.RowStyles.Add(new RowStyle());
            settingsLayout.RowStyles.Add(new RowStyle());
            settingsLayout.RowStyles.Add(new RowStyle());
            settingsLayout.Size = new Size(1072, 194);
            settingsLayout.TabIndex = 0;
            // 
            // lblSizes
            // 
            lblSizes.AutoSize = true;
            lblSizes.Dock = DockStyle.Fill;
            lblSizes.Location = new Point(9, 6);
            lblSizes.Name = "lblSizes";
            lblSizes.Size = new Size(104, 33);
            lblSizes.TabIndex = 0;
            lblSizes.Text = "Tamaños (n):";
            lblSizes.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSizes
            // 
            txtSizes.BackColor = Color.DarkGray;
            txtSizes.Dock = DockStyle.Fill;
            txtSizes.Location = new Point(119, 9);
            txtSizes.Name = "txtSizes";
            txtSizes.Size = new Size(412, 27);
            txtSizes.TabIndex = 1;
            // 
            // lblRepetitions
            // 
            lblRepetitions.AutoSize = true;
            lblRepetitions.Dock = DockStyle.Fill;
            lblRepetitions.Location = new Point(9, 39);
            lblRepetitions.Name = "lblRepetitions";
            lblRepetitions.Size = new Size(104, 33);
            lblRepetitions.TabIndex = 2;
            lblRepetitions.Text = "Repeticiones:";
            lblRepetitions.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numRepetitions
            // 
            numRepetitions.Dock = DockStyle.Fill;
            numRepetitions.Location = new Point(119, 42);
            numRepetitions.Name = "numRepetitions";
            numRepetitions.Size = new Size(412, 27);
            numRepetitions.TabIndex = 3;
            // 
            // lblMinValue
            // 
            lblMinValue.AutoSize = true;
            lblMinValue.Dock = DockStyle.Fill;
            lblMinValue.Location = new Point(9, 72);
            lblMinValue.Name = "lblMinValue";
            lblMinValue.Size = new Size(104, 33);
            lblMinValue.TabIndex = 4;
            lblMinValue.Text = "Valor mínimo:";
            lblMinValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numMinValue
            // 
            numMinValue.Dock = DockStyle.Fill;
            numMinValue.Location = new Point(119, 75);
            numMinValue.Name = "numMinValue";
            numMinValue.Size = new Size(412, 27);
            numMinValue.TabIndex = 5;
            // 
            // lblMaxValue
            // 
            lblMaxValue.AutoSize = true;
            lblMaxValue.Dock = DockStyle.Fill;
            lblMaxValue.Location = new Point(9, 105);
            lblMaxValue.Name = "lblMaxValue";
            lblMaxValue.Size = new Size(104, 33);
            lblMaxValue.TabIndex = 6;
            lblMaxValue.Text = "Valor máximo:";
            lblMaxValue.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // numMaxValue
            // 
            numMaxValue.Dock = DockStyle.Fill;
            numMaxValue.Location = new Point(119, 108);
            numMaxValue.Name = "numMaxValue";
            numMaxValue.Size = new Size(412, 27);
            numMaxValue.TabIndex = 7;
            // 
            // lblAlgorithms
            // 
            lblAlgorithms.AutoSize = true;
            lblAlgorithms.Location = new Point(558, 12);
            lblAlgorithms.Margin = new Padding(24, 6, 3, 0);
            lblAlgorithms.Name = "lblAlgorithms";
            lblAlgorithms.Size = new Size(86, 20);
            lblAlgorithms.TabIndex = 8;
            lblAlgorithms.Text = "Algoritmos:";
            // 
            // clbAlgorithms
            // 
            clbAlgorithms.CheckOnClick = true;
            clbAlgorithms.Dock = DockStyle.Fill;
            clbAlgorithms.FormattingEnabled = true;
            clbAlgorithms.IntegralHeight = false;
            clbAlgorithms.Location = new Point(650, 9);
            clbAlgorithms.Name = "clbAlgorithms";
            settingsLayout.SetRowSpan(clbAlgorithms, 4);
            clbAlgorithms.Size = new Size(413, 126);
            clbAlgorithms.TabIndex = 9;
            // 
            // buttonsPanel
            // 
            buttonsPanel.AutoSize = true;
            settingsLayout.SetColumnSpan(buttonsPanel, 4);
            buttonsPanel.Controls.Add(btnRun);
            buttonsPanel.Controls.Add(btnCancel);
            buttonsPanel.Controls.Add(btnExport);
            buttonsPanel.Controls.Add(btnClose);
            buttonsPanel.Dock = DockStyle.Fill;
            buttonsPanel.Location = new Point(9, 141);
            buttonsPanel.Name = "buttonsPanel";
            buttonsPanel.Size = new Size(1054, 44);
            buttonsPanel.TabIndex = 10;
            // 
            // btnRun
            // 
            btnRun.AutoSize = true;
            btnRun.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnRun.BackColor = Color.SteelBlue;
            btnRun.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRun.Location = new Point(3, 3);
            btnRun.Name = "btnRun";
            btnRun.Padding = new Padding(8, 4, 8, 4);
            btnRun.Size = new Size(224, 38);
            btnRun.TabIndex = 0;
            btnRun.Text = "▶️ EJECUTAR BENCHMARK";
            btnRun.UseVisualStyleBackColor = false;
            btnRun.Click += btnRun_Click;
            // 
            // btnCancel
            // 
            btnCancel.AutoSize = true;
            btnCancel.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCancel.BackColor = Color.DarkRed;
            btnCancel.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnCancel.Location = new Point(233, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Padding = new Padding(8, 4, 8, 4);
            btnCancel.Size = new Size(139, 38);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "⏹️ CANCELAR";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnExport
            // 
            btnExport.AutoSize = true;
            btnExport.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnExport.BackColor = Color.Green;
            btnExport.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExport.Location = new Point(378, 3);
            btnExport.Name = "btnExport";
            btnExport.Padding = new Padding(8, 4, 8, 4);
            btnExport.Size = new Size(169, 38);
            btnExport.TabIndex = 2;
            btnExport.Text = "💾 EXPORTAR CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnClose
            // 
            btnClose.AutoSize = true;
            btnClose.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnClose.BackColor = Color.Gray;
            btnClose.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClose.Location = new Point(553, 3);
            btnClose.Name = "btnClose";
            btnClose.Padding = new Padding(8, 4, 8, 4);
            btnClose.Size = new Size(119, 38);
            btnClose.TabIndex = 3;
            btnClose.Text = "✖ CERRAR";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // splitResults
            // 
            splitResults.Dock = DockStyle.Fill;
            splitResults.Location = new Point(11, 301);
            splitResults.Name = "splitResults";
            splitResults.Orientation = Orientation.Horizontal;
            // 
            // splitResults.Panel1
            // 
            splitResults.Panel1.Controls.Add(grpResults);
            // 
            // splitResults.Panel2
            // 
            splitResults.Panel2.Controls.Add(grpChart);
            splitResults.Size = new Size(1078, 365);
            splitResults.SplitterDistance = 182;
            splitResults.TabIndex = 2;
            // 
            // grpResults
            // 
            grpResults.Controls.Add(dgvResults);
            grpResults.Dock = DockStyle.Fill;
            grpResults.Location = new Point(0, 0);
            grpResults.Name = "grpResults";
            grpResults.Padding = new Padding(8);
            grpResults.Size = new Size(1078, 182);
            grpResults.TabIndex = 0;
            grpResults.TabStop = false;
            grpResults.Text = "RESULTADOS (mediana en ms):";
            // 
            // dgvResults
            // 
            dgvResults.AllowUserToAddRows = false;
            dgvResults.AllowUserToDeleteRows = false;
            dgvResults.AllowUserToResizeRows = false;
            dgvResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvResults.BackgroundColor = Color.White;
            dgvResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvResults.Dock = DockStyle.Fill;
            dgvResults.Location = new Point(8, 28);
            dgvResults.Name = "dgvResults";
            dgvResults.ReadOnly = true;
            dgvResults.RowHeadersVisible = false;
            dgvResults.RowHeadersWidth = 51;
            dgvResults.Size = new Size(1062, 146);
            dgvResults.TabIndex = 0;
            // 
            // grpChart
            // 
            grpChart.Controls.Add(chartLayout);
            grpChart.Dock = DockStyle.Fill;
            grpChart.Location = new Point(0, 0);
            grpChart.Name = "grpChart";
            grpChart.Padding = new Padding(8);
            grpChart.Size = new Size(1078, 179);
            grpChart.TabIndex = 0;
            grpChart.TabStop = false;
            grpChart.Text = "GRÁFICA:";
            // 
            // chartLayout
            // 
            chartLayout.ColumnCount = 1;
            chartLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            chartLayout.Controls.Add(chkLogScale, 0, 0);
            chartLayout.Controls.Add(benchmarkChart, 0, 1);
            chartLayout.Dock = DockStyle.Fill;
            chartLayout.Location = new Point(8, 28);
            chartLayout.Name = "chartLayout";
            chartLayout.RowCount = 2;
            chartLayout.RowStyles.Add(new RowStyle());
            chartLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            chartLayout.Size = new Size(1062, 143);
            chartLayout.TabIndex = 0;
            // 
            // chkLogScale
            // 
            chkLogScale.AutoSize = true;
            chkLogScale.Checked = true;
            chkLogScale.CheckState = CheckState.Checked;
            chkLogScale.Location = new Point(3, 3);
            chkLogScale.Name = "chkLogScale";
            chkLogScale.Size = new Size(152, 24);
            chkLogScale.TabIndex = 0;
            chkLogScale.Text = "Escala logarítmica";
            chkLogScale.UseVisualStyleBackColor = true;
            chkLogScale.CheckedChanged += chkLogScale_CheckedChanged;
            // 
            // benchmarkChart
            // 
            benchmarkChart.BackColor = Color.White;
            benchmarkChart.Dock = DockStyle.Fill;
            benchmarkChart.Location = new Point(3, 33);
            benchmarkChart.Name = "benchmarkChart";
            benchmarkChart.Size = new Size(1056, 107);
            benchmarkChart.TabIndex = 1;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { progressBar, lblStatus });
            statusStrip.Location = new Point(0, 677);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1100, 23);
            statusStrip.TabIndex = 1;
            // 
            // progressBar
            // 
            progressBar.Name = "progressBar";
            progressBar.Size = new Size(100, 15);
            progressBar.Style = ProgressBarStyle.Continuous;
            // 
            // lblStatus
            // 
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(983, 17);
            lblStatus.Spring = true;
            lblStatus.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // BenchmarkForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1100, 700);
            Controls.Add(rootLayout);
            Controls.Add(statusStrip);
            Name = "BenchmarkForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Benchmark - Counting Sort vs otros algoritmos";
            FormClosing += BenchmarkForm_FormClosing;
            Shown += BenchmarkForm_Shown;
            rootLayout.ResumeLayout(false);
            rootLayout.PerformLayout();
            grpSettings.ResumeLayout(false);
            grpSettings.PerformLayout();
            settingsLayout.ResumeLayout(false);
            settingsLayout.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numRepetitions).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinValue).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaxValue).EndInit();
            buttonsPanel.ResumeLayout(false);
            buttonsPanel.PerformLayout();
            splitResults.Panel1.ResumeLayout(false);
            splitResults.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitResults).EndInit();
            splitResults.ResumeLayout(false);
            grpResults.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvResults).EndInit();
            grpChart.ResumeLayout(false);
            chartLayout.ResumeLayout(false);
            chartLayout.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TableLayoutPanel rootLayout;
        private Label lblBuildWarning;
        private GroupBox grpSettings;
        private TableLayoutPanel settingsLayout;
        private Label lblSizes;
        private TextBox txtSizes;
        private Label lblRepetitions;
        private NumericUpDown numRepetitions;
        private Label lblMinValue;
        private NumericUpDown numMinValue;
        private Label lblMaxValue;
        private NumericUpDown numMaxValue;
        private Label lblAlgorithms;
        private CheckedListBox clbAlgorithms;
        private FlowLayoutPanel buttonsPanel;
        private Button btnRun;
        private Button btnCancel;
        private Button btnExport;
        private Button btnClose;
        private SplitContainer splitResults;
        private GroupBox grpResults;
        private DataGridView dgvResults;
        private GroupBox grpChart;
        private TableLayoutPanel chartLayout;
        private CheckBox chkLogScale;
        private BenchmarkChart benchmarkChart;
        private StatusStrip statusStrip;
        private ToolStripProgressBar progressBar;
        private ToolStripStatusLabel lblStatus;
    }
}
