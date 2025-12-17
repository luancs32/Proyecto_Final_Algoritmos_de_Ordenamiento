using ED_algoritmos_ordenamiento;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Forms;

namespace ED_algoritmos_ordenamiento
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            InicializarCombos();
        }

        private void InicializarCombos()
        {
            // Llenar ComboBox de Algoritmos de Comparación
            cbComparison.Items.AddRange(new object[] {
                "Bubble Sort",
                "Cocktail Sort",
                "Insertion Sort",
                "Selection Sort",
                "Merge Sort Directo",
                "Merge Sort Natural",
                "Heap Sort",
                "Shell Sort",
                "Gnome Sort"
            });
            cbComparison.SelectedIndex = 0;

            // Llenar ComboBox de Algoritmos No Comparativos
            cbNonComparison.Items.AddRange(new object[] {
                "Counting Sort",
                "Bucket Sort",
                "Radix Sort"
            });
            cbNonComparison.SelectedIndex = 0;
        }

        // GENERAR ARREGLO ALEATORIO
        private int[] GenerarArreglo(int n)
        {
            Random r = new Random();
            int[] arr = new int[n];
            for (int i = 0; i < n; i++)
                arr[i] = r.Next(1, 100);
            return arr;
        }

        private void EjecutarOrdenamiento(Action<int[]> metodo, string nombre)
{
    int n = (int)nudSize.Value;
    int[] data = GenerarArreglo(n);

    lbOriginal.Items.Clear();
    foreach (int x in data) lbOriginal.Items.Add(x);

    // 1. REINICIAR TODOS LOS CONTADORES (Viejos y Nuevos)
    Algoritmos_Ordenamiento.ComparisonCount = 0;
    Algoritmos_Ordenamiento.SwapCount = 0;
    Algoritmos_Ordenamiento.ShiftCount = 0;
    Algoritmos_Ordenamiento.AccessCount = 0;      // <--- 
    Algoritmos_Ordenamiento.AssignmentCount = 0;  // <--- 

    int[] copia = (int[])data.Clone();
    Stopwatch sw = Stopwatch.StartNew();
    
    // Ejecutar el algoritmo
    metodo(copia);
    
    sw.Stop();

    lbSorted.Items.Clear();
    foreach (int x in copia) lbSorted.Items.Add(x);

    // 2. MOSTRAR ESTADÍSTICAS SEGÚN EL TIPO
    if (nombre.Contains("Shell"))
    {
        lblStats.Text = $"{nombre}\n" +
            $"Tiempo: {sw.Elapsed.TotalMilliseconds:F4} ms\n" +
            $"Comparaciones: {Algoritmos_Ordenamiento.ComparisonCount}\n" +
            $"Desplazamientos: {Algoritmos_Ordenamiento.ShiftCount}";
    }
    // AQUÍ ESTÁ EL CAMBIO PARA LOS NO COMPARATIVOS
    else if (nombre.Contains("Counting") || nombre.Contains("Bucket") || nombre.Contains("Radix"))
    {
        lblStats.Text = $"{nombre}\n" +
            $"Tiempo: {sw.Elapsed.TotalMilliseconds:F4} ms\n" +
            $"Accesos a Memoria: {Algoritmos_Ordenamiento.AccessCount}\n" +
            $"Asignaciones: {Algoritmos_Ordenamiento.AssignmentCount}";
    }
    else
    {
        // Para los normales (Bubble, Quick, etc.)
        lblStats.Text = $"{nombre}\n" +
            $"Tiempo: {sw.Elapsed.TotalMilliseconds:F4} ms\n" +
            $"Comparaciones: {Algoritmos_Ordenamiento.ComparisonCount}\n" +
            $"Intercambios: {Algoritmos_Ordenamiento.SwapCount}";
    }
    
    // Limpiar etiquetas de Merge Sort
    lblDivisiones.Text = "Divisiones: -";
    lblMezclas.Text = "Mezclas: -";
}

        // MÉTODO ESPECIAL PARA MERGE SORT (Usa Listas e Instancias)
        private void RunMergeSort(bool directo)
        {
            int n = (int)nudSize.Value;
            int[] data = GenerarArreglo(n);

            lbOriginal.Items.Clear();
            foreach (int x in data) lbOriginal.Items.Add(x);

            List<int> copia = new List<int>(data);
            Algoritmos_Ordenamiento alg = new Algoritmos_Ordenamiento();

            Stopwatch sw = Stopwatch.StartNew();
            if (directo)
                alg.SortRecursivo(copia);
            else
                alg.SortNatural(copia);
            sw.Stop();

            lbSorted.Items.Clear();
            foreach (int x in copia) lbSorted.Items.Add(x);

            string nombre = directo ? "Merge Sort Directo" : "Merge Sort Natural";
            lblDivisiones.Text = $"Divisiones: {alg.Divisiones}";
            lblMezclas.Text = $"Mezclas: {alg.Mezclas}";
            lblStats.Text = $"{nombre}\nTiempo: {sw.Elapsed.TotalMilliseconds:F4} ms";
        }

        // EVENTO BOTÓN: ORDENAR COMPARACIÓN
        private void BtnRunComparison_Click(object sender, EventArgs e)
        {
            if (cbComparison.SelectedItem == null) return;
            string seleccion = cbComparison.SelectedItem.ToString();

            switch (seleccion)
            {
                case "Bubble Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.BubbleSort, seleccion);
                    break;
                case "Cocktail Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.CocktailSort, seleccion);
                    break;
                case "Insertion Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.InsertSort, seleccion);
                    break;
                case "Selection Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.SelectionSort, seleccion);
                    break;
                case "Merge Sort Directo":
                    RunMergeSort(true);
                    break;
                case "Merge Sort Natural":
                    RunMergeSort(false);
                    break;
                case "Heap Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.HeapSortWrapper, seleccion);
                    break;
                case "Shell Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.ShellSort, seleccion);
                    break;
                case "Gnome Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.GnomeSort, seleccion);
                    break;
            }
        }

        // EVENTO BOTÓN: ORDENAR NO-COMPARACIÓN
        private void BtnRunNonComparison_Click(object sender, EventArgs e)
        {
            if (cbNonComparison.SelectedItem == null) return;
            string seleccion = cbNonComparison.SelectedItem.ToString();

            switch (seleccion)
            {
                case "Counting Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.CountingSort, seleccion);
                    break;
                case "Bucket Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.BucketSort, seleccion);
                    break;
                case "Radix Sort":
                    EjecutarOrdenamiento(Algoritmos_Ordenamiento.RadixSort, seleccion);
                    break;
            }
        }

        
    }
}
