namespace CountingSortAPP1
{
    public partial class Form1 : Form
    {
        #region Constantes y campos

        private const int MaxElements = 1000;   // máximo de elementos (aleatorios y escritos a mano)
        private static readonly Random Rng = new();
        private static readonly string[] Words =
            { "manzana", "pera", "uva", "sandía", "naranja", "fresa", "kiwi", "mango", "cereza", "piña" };

        // Separadores aceptados al escribir los elementos. La coma separa elementos (3,5 se lee como 3 y 5).
        private static readonly char[] Separators = { ',', ' ', ';', '\n', '\r', '\t' };

        #endregion

        public Form1()
        {
            InitializeComponent();
        }

        #region Elementos aleatorios

        private void btnRandomElements_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(numElements.Text, out int quantity) || quantity <= 0 || quantity > MaxElements)
            {
                ShowError($"Por favor, ingrese una cantidad válida de elementos (1 a {MaxElements}).");
                return;
            }

            if (!IsDataTypeSelected())
            {
                ShowError("Seleccione un tipo de dato.");
                return;
            }

            int min = (int)numMin.Value;
            int max = (int)numMax.Value;
            if ((rbInteger.Checked || rbMixed.Checked) && min > max)
            {
                ShowError("El rango no es válido: \"Desde\" debe ser menor o igual que \"Hasta\".");
                return;
            }

            ClearElementsAndResults();

            List<string> elements = BuildRandomElements(quantity, min, max);
            txtElements.Text = string.Join(", ", elements);
            UpdateStatusLabel(elements.Count);
        }

        private bool IsDataTypeSelected() =>
            rbInteger.Checked || rbWords.Checked || rbLetters.Checked || rbMixed.Checked;

        // Toma un grupo pequeño de valores distintos y llena los elementos con ese grupo,
        // para que los valores se repitan varias veces (ideal para Counting Sort).
        private List<string> BuildRandomElements(int quantity, int min, int max)
        {
            List<string> pool = BuildPool(quantity, min, max);
            var elements = new List<string>(pool);
            while (elements.Count < quantity)
                elements.Add(pool[Rng.Next(pool.Count)]);

            return Shuffle(elements).ToList();
        }

        // Devuelve los valores distintos que se van a repetir. Siempre hay menos valores distintos
        // que elementos (cuando hay 2 o más), así que siempre habrá repetidos.
        private List<string> BuildPool(int quantity, int min, int max)
        {
            int poolSize = quantity <= 1 ? 1 : Math.Min(quantity - 1, (int)Math.Ceiling(quantity / 2.5));

            if (rbInteger.Checked) return RandomNumbers(min, max, poolSize);
            if (rbWords.Checked) return Shuffle(Words).Take(poolSize).ToList();
            if (rbLetters.Checked) return RandomLetters(poolSize);

            return BuildMixedPool(min, max, poolSize);
        }

        // MEZCLADO: números (del rango), palabras y letras se toman en turnos aleatorios.
        private static List<string> BuildMixedPool(int min, int max, int poolSize)
        {
            var sources = new List<List<string>>
            {
                RandomNumbers(min, max, poolSize),
                Shuffle(Words).Take(poolSize).ToList(),
                RandomLetters(poolSize)
            };

            var pool = new List<string>();
            while (pool.Count < poolSize)
            {
                List<List<string>> available = sources.Where(x => x.Count > 0).ToList();
                if (available.Count == 0) break;

                List<string> source = available[Rng.Next(available.Count)];
                pool.Add(source[0]);
                source.RemoveAt(0);
            }
            return pool;
        }

        // Números distintos al azar SIN construir la lista completa del rango.
        private static List<string> RandomNumbers(int min, int max, int count)
        {
            long size = (long)max - min + 1;
            if (size <= count)
                return Shuffle(Enumerable.Range(min, (int)size).Select(n => n.ToString())).ToList();

            var uniqueNumbers = new HashSet<int>();
            while (uniqueNumbers.Count < count)
                uniqueNumbers.Add((int)Rng.NextInt64(min, (long)max + 1));
            return Shuffle(uniqueNumbers.Select(n => n.ToString())).ToList();
        }

        private static List<string> RandomLetters(int count) =>
            Shuffle(Enumerable.Range('A', 26).Select(c => ((char)c).ToString())).Take(count).ToList();

        private static IEnumerable<string> Shuffle(IEnumerable<string> source) =>
            source.OrderBy(_ => Rng.Next());

        #endregion

        #region Ordenamiento

        private void btnOrder_Click(object sender, EventArgs e)
        {
            SortElements();
        }

        // Al cambiar entre Ascendente y Descendente se vuelve a ordenar automáticamente.
        private void rbAscending_CheckedChanged(object sender, EventArgs e)
        {
            SortAgainIfSelected(rbAscending);
        }

        private void rbDescending_CheckedChanged(object sender, EventArgs e)
        {
            SortAgainIfSelected(rbDescending);
        }

        private void SortAgainIfSelected(RadioButton orderOption)
        {
            if (orderOption.Checked && !string.IsNullOrWhiteSpace(txtElements.Text))
                SortElements();
        }

        private void SortElements()
        {
            if (string.IsNullOrWhiteSpace(txtElements.Text))
            {
                ShowError("Por favor, ingrese elementos para ordenar.");
                return;
            }
            if (!rbAscending.Checked && !rbDescending.Checked)
            {
                ShowError("Por favor, seleccione un orden (Ascendente o Descendente).");
                return;
            }

            List<string> elements = ReadElements();

            // Texto como ",,," o ";" pasa la validación anterior pero no contiene ningún elemento.
            if (elements.Count == 0)
            {
                ShowError("No se encontró ningún elemento. Escriba valores separados por coma, espacio o punto y coma.");
                return;
            }
            if (elements.Count > MaxElements)
            {
                ShowError($"Hay demasiados elementos ({elements.Count}). El máximo es {MaxElements}.");
                return;
            }
            if (CountingSortEngine.HasDecimals(elements))
            {
                ShowError("Este programa no acepta números decimales. Ingrese solo números enteros (sin punto decimal).");
                return;
            }

            try
            {
                // El resultado sale de nuestro propio Counting Sort (no del OrderBy de LINQ).
                SortResult result = CountingSortEngine.Sort(elements, rbAscending.Checked);
                ShowResult(result);
            }
            catch (ArgumentException ex)
            {
                ShowError(ex.Message);
            }
        }

        private List<string> ReadElements() =>
            txtElements.Text.Split(Separators, StringSplitOptions.RemoveEmptyEntries).ToList();

        private void ShowResult(SortResult result)
        {
            txtProcess.Text = result.Process;
            txtProcess.SelectionStart = 0;
            txtProcess.ScrollToCaret();

            txtResult.Text = string.Join(", ", result.Sorted);

            dgvCounts.Rows.Clear();
            foreach (var count in result.Counts)
                dgvCounts.Rows.Add(count.Key, count.Value);

            UpdateStatusLabel(result.Sorted.Count);
        }

        #endregion

        #region Limpiar

        private void btnClean_Click(object sender, EventArgs e)
        {
            ClearElementsAndResults();

            numElements.Text = "10";
            numMin.Value = 1;
            numMax.Value = 100;
            rbInteger.Checked = true;
            rbAscending.Checked = false;
            rbDescending.Checked = false;
            lblCheck.Text = "LISTO...";
        }

        #endregion

        #region Benchmark

        private void btnBenchmark_Click(object sender, EventArgs e)
        {
            using var benchmarkForm = new BenchmarkForm();
            benchmarkForm.ShowDialog(this);
        }

        #endregion

        #region Métodos auxiliares

        private void ClearElementsAndResults()
        {
            txtElements.Clear();
            txtResult.Clear();
            txtProcess.Clear();
            dgvCounts.Rows.Clear();
        }

        private void UpdateStatusLabel(int total)
        {
            lblCheck.Text = $"Total de elementos: {total} | Orden: {GetOrderText()}";
        }

        private string GetOrderText()
        {
            if (rbAscending.Checked) return "Ascendente";
            if (rbDescending.Checked) return "Descendente";
            return "Sin orden";
        }

        private static void ShowError(string message)
        {
            MessageBox.Show(message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        #endregion
    }
}
