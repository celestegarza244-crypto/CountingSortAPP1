using System.Globalization;
using CountingSortAPP1.Benchmarking;

namespace CountingSortAPP1
{
    public partial class BenchmarkForm : Form
    {

        // Same separators as the main window: comma, space, semicolon and line breaks.
        private static readonly char[] Separators = { ',', ' ', ';', '\n', '\r', '\t' };

        private readonly IReadOnlyList<ISortAlgorithm> algorithms;
        private CancellationTokenSource? cancellation;
        private bool closeRequested;
        private List<BenchmarkEntry> lastResults = new();


        public BenchmarkForm()
        {
            InitializeComponent();

            algorithms = SortAlgorithmCatalog.Discover();
            ApplyDefaults();
            ApplyInitialWindowSize();
        }

        // Control values and limits come from BenchmarkDefaults and the algorithm catalog.
        private void ApplyDefaults()
        {
            txtSizes.Text = string.Join(", ", BenchmarkDefaults.Sizes);

            numRepetitions.Minimum = 1;
            numRepetitions.Maximum = BenchmarkDefaults.MaxRepetitions;
            numRepetitions.Value = BenchmarkDefaults.Repetitions;

            foreach (NumericUpDown valueBox in new[] { numMinValue, numMaxValue })
            {
                valueBox.Minimum = -BenchmarkDefaults.ValueLimit;
                valueBox.Maximum = BenchmarkDefaults.ValueLimit;
            }
            numMinValue.Value = BenchmarkDefaults.MinValue;
            numMaxValue.Value = BenchmarkDefaults.MaxValue;

            clbAlgorithms.DisplayMember = nameof(ISortAlgorithm.Name);
            foreach (ISortAlgorithm algorithm in algorithms)
                clbAlgorithms.Items.Add(algorithm, true);

            benchmarkChart.YAxisTitle = BenchmarkText.ChartYAxis;
            benchmarkChart.EmptyText = BenchmarkText.ChartEmpty;
            benchmarkChart.LogScale = chkLogScale.Checked;

            lblStatus.Text = BenchmarkText.Ready;
            lblBuildWarning.Text = BenchmarkText.DebugWarning;
#if DEBUG
            lblBuildWarning.Visible = true;
#else
            lblBuildWarning.Visible = false;
#endif
            btnCancel.Enabled = false;
            btnExport.Enabled = false;
        }

        // The window takes a share of the screen instead of using a fixed size in pixels.
        private void ApplyInitialWindowSize()
        {
            Rectangle area = Screen.FromControl(this).WorkingArea;
            Size = new Size(area.Width * 4 / 5, area.Height * 4 / 5);
        }

        private void BenchmarkForm_Shown(object? sender, EventArgs e)
        {
            splitResults.SplitterDistance = splitResults.Height / 2;
        }

        private async void btnRun_Click(object? sender, EventArgs e)
        {
            if (!TryBuildOptions(out BenchmarkOptions? options) || options is null) return;

            SetRunning(true);
            cancellation = new CancellationTokenSource();
            CancellationToken token = cancellation.Token;

            progressBar.Maximum = Math.Max(1, options.Sizes.Count * options.Algorithms.Count);
            progressBar.Value = 0;
            var progress = new Progress<BenchmarkProgress>(ReportProgress);

            try
            {
                List<BenchmarkEntry> results = await Task.Run(() => BenchmarkRunner.Run(options, progress, token));

                lastResults = results;
                ShowResults(options, results);
                progressBar.Value = progressBar.Maximum;
                lblStatus.Text = token.IsCancellationRequested ? BenchmarkText.Cancelled : BenchmarkText.Finished;
            }
            catch (Exception ex)
            {
                ShowError(string.Format(BenchmarkText.RunError, ex.Message));
                lblStatus.Text = BenchmarkText.Ready;
            }
            finally
            {
                cancellation?.Dispose();
                cancellation = null;
                SetRunning(false);
                if (closeRequested) Close();
            }
        }

        private void btnCancel_Click(object? sender, EventArgs e)
        {
            cancellation?.Cancel();
            btnCancel.Enabled = false;
            lblStatus.Text = BenchmarkText.Cancelling;
        }

        private void ReportProgress(BenchmarkProgress progress)
        {
            if (cancellation is null || cancellation.IsCancellationRequested) return;

            progressBar.Value = Math.Min(progress.CompletedSteps, progressBar.Maximum);
            lblStatus.Text = string.Format(BenchmarkText.Running, progress.Algorithm, progress.Size);
        }

        private void SetRunning(bool running)
        {
            foreach (Control input in new Control[] { txtSizes, numRepetitions, numMinValue, numMaxValue, clbAlgorithms })
                input.Enabled = !running;

            btnRun.Enabled = !running;
            btnCancel.Enabled = running;
            btnExport.Enabled = !running && lastResults.Count > 0;
        }

        // Reads and validates the settings. Shows a message and returns false when something is wrong.
        private bool TryBuildOptions(out BenchmarkOptions? options)
        {
            options = null;

            string[] tokens = txtSizes.Text.Split(Separators, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0)
            {
                ShowError(BenchmarkText.NoSizes);
                return false;
            }

            var sizes = new SortedSet<int>();
            foreach (string token in tokens)
            {
                if (!int.TryParse(token, NumberStyles.None, CultureInfo.InvariantCulture, out int size)
                    || size < 1 || size > BenchmarkDefaults.MaxSize)
                {
                    ShowError(string.Format(BenchmarkText.InvalidSizes, BenchmarkDefaults.MaxSize));
                    return false;
                }
                sizes.Add(size);
            }

            List<ISortAlgorithm> selected = clbAlgorithms.CheckedItems.Cast<ISortAlgorithm>().ToList();
            if (selected.Count == 0)
            {
                ShowError(BenchmarkText.NoAlgorithms);
                return false;
            }

            int minValue = (int)numMinValue.Value;
            int maxValue = (int)numMaxValue.Value;
            if (minValue > maxValue)
            {
                ShowError(BenchmarkText.InvalidRange);
                return false;
            }

            options = new BenchmarkOptions(
                sizes.ToList(), selected, (int)numRepetitions.Value, minValue, maxValue, BenchmarkDefaults.Seed);
            return true;
        }

        private void ShowResults(BenchmarkOptions options, List<BenchmarkEntry> results)
        {
            FillGrid(options, results);
            FillChart(options, results);
        }

        private void FillGrid(BenchmarkOptions options, List<BenchmarkEntry> results)
        {
            dgvResults.Rows.Clear();
            dgvResults.Columns.Clear();

            dgvResults.Columns.Add("size", BenchmarkText.ColumnSize);
            foreach (ISortAlgorithm algorithm in options.Algorithms)
                dgvResults.Columns.Add(algorithm.Name, algorithm.Name);
            dgvResults.Columns.Add("fastest", BenchmarkText.ColumnFastest);

            foreach (DataGridViewColumn column in dgvResults.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
                column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }

            foreach (int size in options.Sizes)
            {
                List<BenchmarkEntry> rowEntries = results.Where(x => x.Size == size).ToList();
                BenchmarkEntry? fastest = rowEntries
                    .Where(x => x.Status == BenchmarkStatus.Completed)
                    .OrderBy(x => x.MedianMs)
                    .FirstOrDefault();

                var cells = new List<object> { size.ToString("N0") };
                foreach (ISortAlgorithm algorithm in options.Algorithms)
                {
                    BenchmarkEntry? entry = rowEntries.FirstOrDefault(x => x.Algorithm == algorithm.Name);
                    cells.Add(FormatEntry(entry, algorithm));
                }
                cells.Add(fastest?.Algorithm ?? BenchmarkText.NotMeasured);

                int rowIndex = dgvResults.Rows.Add(cells.ToArray());
                if (fastest is not null)
                {
                    int columnIndex = dgvResults.Columns[fastest.Algorithm].Index;
                    dgvResults.Rows[rowIndex].Cells[columnIndex].Style.BackColor = Color.Honeydew;
                }
            }
        }

        private static string FormatEntry(BenchmarkEntry? entry, ISortAlgorithm algorithm)
        {
            if (entry is null) return BenchmarkText.NotMeasured;

            return entry.Status switch
            {
                BenchmarkStatus.Completed => entry.MedianMs.ToString(BenchmarkText.TimeFormat),
                BenchmarkStatus.Skipped => string.Format(BenchmarkText.SkippedAbove, algorithm.MaxRecommendedSize),
                BenchmarkStatus.Incorrect => BenchmarkText.Incorrect,
                _ => BenchmarkText.Failed
            };
        }

        private void FillChart(BenchmarkOptions options, List<BenchmarkEntry> results)
        {
            List<string> categories = options.Sizes.Select(size => size.ToString("N0")).ToList();

            List<ChartSeries> series = options.Algorithms
                .Select(algorithm => new ChartSeries(
                    algorithm.Name,
                    options.Sizes.Select(size => (double?)GetMedian(results, algorithm, size)).ToList()))
                .ToList();

            benchmarkChart.SetData(categories, series);
        }

        private static double? GetMedian(List<BenchmarkEntry> results, ISortAlgorithm algorithm, int size)
        {
            BenchmarkEntry? entry = results.FirstOrDefault(x => x.Algorithm == algorithm.Name && x.Size == size);
            return entry is { Status: BenchmarkStatus.Completed } ? entry.MedianMs : null;
        }

        private void chkLogScale_CheckedChanged(object? sender, EventArgs e)
        {
            benchmarkChart.LogScale = chkLogScale.Checked;
        }

        private void btnExport_Click(object? sender, EventArgs e)
        {
            if (lastResults.Count == 0)
            {
                MessageBox.Show(BenchmarkText.NothingToExport, BenchmarkText.InfoTitle,
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = BenchmarkText.CsvFilter,
                FileName = $"benchmark_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };
            if (dialog.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                BenchmarkCsvExporter.Write(dialog.FileName, lastResults);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowError(string.Format(BenchmarkText.ExportError, ex.Message));
            }
        }

        private void btnClose_Click(object? sender, EventArgs e)
        {
            Close();
        }

        // If a benchmark is running, it is cancelled first and the window closes when it stops.
        private void BenchmarkForm_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (cancellation is null) return;

            e.Cancel = true;
            closeRequested = true;
            cancellation.Cancel();
            lblStatus.Text = BenchmarkText.Cancelling;
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, BenchmarkText.ErrorTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

    }
}
