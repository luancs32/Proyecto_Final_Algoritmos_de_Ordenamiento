using System;
using System.Collections.Generic;

namespace ED_algoritmos_ordenamiento
{
    internal class Algoritmos_Ordenamiento
    {
        // Contadores ESTÁNDAR (Para Bubble, Quick, etc.)
        public static long SwapCount = 0;
        public static long ComparisonCount = 0;
        public static long ShiftCount = 0;

        // NUEVOS CONTADORES (Para Counting, Bucket, Radix)
        public static long AccessCount = 0;      // Lecturas del arreglo
        public static long AssignmentCount = 0;  // Escrituras en el arreglo

        // Contadores para Merge Sort
        public int Divisiones { get; set; }
        public int Mezclas { get; set; }

        public Algoritmos_Ordenamiento()
        {
            Divisiones = 0;
            Mezclas = 0;
        }

        // 1. Bubble Sort 
        public static void BubbleSort(int[] array)
        {
            int n = array.Length;
            bool swapped;

            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    ComparisonCount++; // Comparación de elementos
                    if (array[j] > array[j + 1])
                    {
                        Exchange(array, j, j + 1);
                        swapped = true;
                    }
                }
                if (!swapped) break;
            }
        }

        // 2. Cocktail Sort
        public static void CocktailSort(int[] array)
        {
            bool swapped = true;
            int start = 0;
            int end = array.Length;

            while (swapped)
            {
                swapped = false;

                // --- IDA ---
                for (int i = start; i < end - 1; i++)
                {
                    ComparisonCount++;
                    if (array[i] > array[i + 1])
                    {
                        Exchange(array, i, i + 1);
                        swapped = true;
                    }
                }

                if (!swapped) break;

                swapped = false;
                end = end - 1;

                // --- VUELTA ---
                for (int i = end - 2; i >= start; i--)
                {
                    ComparisonCount++;
                    if (array[i] > array[i + 1])
                    {
                        Exchange(array, i, i + 1);
                        swapped = true;
                    }
                }
                start = start + 1;
            }
        }

        private static void Exchange(int[] array, int index1, int index2)
        {
            if (index1 == index2) return;
            int temp = array[index1];
            array[index1] = array[index2];
            array[index2] = temp;
            SwapCount++; // Conteo de intercambio
        }

        // 3. Insertion Sort
        public static void InsertSort(int[] array)
        {
            for (int i = 1; i < array.Length; i++)
            {
                int actual = array[i];
                int j = i - 1;

                while (j >= 0)
                {
                    ComparisonCount++;
                    if (array[j] > actual)
                    {
                        array[j + 1] = array[j];
                        SwapCount++; // Nota: Técnicamente es un desplazamiento, pero se mantiene como Swap por compatibilidad con UI
                        j--;
                    }
                    else
                    {
                        break;
                    }
                }
                array[j + 1] = actual;
            }
        }

        // 4. Selection Sort
        public static void SelectionSort(int[] arr)
        {
            int n = arr.Length;
            for (int i = 0; i < n - 1; i++)
            {
                int min_idx = i;
                for (int j = i + 1; j < n; j++)
                {
                    ComparisonCount++;
                    if (arr[j] < arr[min_idx])
                    {
                        min_idx = j;
                    }
                }
                if (min_idx != i)
                {
                    int temp = arr[min_idx];
                    arr[min_idx] = arr[i];
                    arr[i] = temp;
                    SwapCount++;
                }
            }
        }

        // 5. Merge Sort (INTACTO SEGÚN SOLICITUD)
        public void Merge(List<int> myList, List<int> left, List<int> right)
        {
            Mezclas++;
            int i = 0; int j = 0; int k = 0;
            while (i < left.Count && j < right.Count)
            {
                if (left[i] < right[j]) { myList[k] = left[i]; i++; }
                else { myList[k] = right[j]; j++; }
                k++;
            }
            while (i < left.Count) { myList[k] = left[i]; i++; k++; }
            while (j < right.Count) { myList[k] = right[j]; j++; k++; }
        }

        public void SortRecursivo(List<int> myList)
        {
            if (myList.Count <= 1) return;
            Divisiones++;
            int mid = myList.Count / 2;
            List<int> leftHalf = new List<int>(myList.GetRange(0, mid));
            List<int> rightHalf = new List<int>(myList.GetRange(mid, myList.Count - mid));
            SortRecursivo(leftHalf);
            SortRecursivo(rightHalf);
            Merge(myList, leftHalf, rightHalf);
        }

        public void SortNatural(List<int> myList)
        {
            bool ordenado = false;
            bool primeraVez = true;
            while (!ordenado)
            {
                var runs = GetNaturalRuns(myList);
                if (primeraVez) { Divisiones = runs.Count; primeraVez = false; }
                if (runs.Count <= 1) { ordenado = true; return; }
                List<List<int>> nuevasSecuencias = new List<List<int>>();
                while (runs.Count > 1)
                {
                    var seq1 = runs[0]; runs.RemoveAt(0);
                    var seq2 = runs[0]; runs.RemoveAt(0);
                    int tamanoTotal = seq1.Count + seq2.Count;
                    List<int> mezclar = new List<int>(new int[tamanoTotal]);
                    Merge(mezclar, seq1, seq2);
                    nuevasSecuencias.Add(mezclar);
                }
                if (runs.Count == 1) nuevasSecuencias.Add(runs[0]);
                myList.Clear();
                foreach (var seq in nuevasSecuencias) myList.AddRange(seq);
            }
        }

        public List<List<int>> GetNaturalRuns(List<int> myList)
        {
            List<List<int>> runs = new List<List<int>>();
            if (myList.Count == 0) return runs;
            List<int> actual = new List<int> { myList[0] };
            for (int i = 1; i < myList.Count; i++)
            {
                if (myList[i] >= myList[i - 1]) actual.Add(myList[i]);
                else { runs.Add(actual); actual = new List<int> { myList[i] }; }
            }
            runs.Add(actual);
            return runs;
        }

        // 6. Heap Sort (CORREGIDO: Uso directo de estáticas)
        private static void Heapify(int[] arr, int n, int i)
        {
            int largest = i;
            int l = 2 * i + 1;
            int r = 2 * i + 2;

            if (l < n)
            {
                ComparisonCount++;
                if (arr[l] > arr[largest])
                    largest = l;
            }

            if (r < n)
            {
                ComparisonCount++;
                if (arr[r] > arr[largest])
                    largest = r;
            }

            if (largest != i)
            {
                SwapCount++;
                int swap = arr[i];
                arr[i] = arr[largest];
                arr[largest] = swap;
                Heapify(arr, n, largest);
            }
        }

        public static void HeapSortWrapper(int[] arr)
        {
            // Este método ahora llama a la lógica corregida que usa las variables estáticas
            int n = arr.Length;

            // Construir Max-Heap
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(arr, n, i);

            // Extraer elementos
            for (int i = n - 1; i > 0; i--)
            {
                SwapCount++;
                int temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;

                Heapify(arr, i, 0);
            }
        }

        // 7. Shell Sort
        public static void ShellSort(int[] arr)
        {
            int n = arr.Length;
            for (int gap = n / 2; gap > 0; gap /= 2)
            {
                for (int i = gap; i < n; i++)
                {
                    int temp = arr[i];
                    int j = i;
                    while (j >= gap)
                    {
                        ComparisonCount++;
                        if (arr[j - gap] > temp)
                        {
                            arr[j] = arr[j - gap];
                            ShiftCount++;
                            j -= gap;
                        }
                        else { break; }
                    }
                    arr[j] = temp;
                }
            }
        }

        // 8. Gnome Sort (CORREGIDO: Eliminada comparación de índice)
        public static void GnomeSort(int[] array)
        {
            int index = 0;
            while (index < array.Length)
            {
                if (index == 0)
                {
                    index++;
                    continue;
                }

                ComparisonCount++; // Solo cuenta comparación entre elementos
                if (array[index] >= array[index - 1])
                {
                    index++;
                }
                else
                {
                    Exchange(array, index, index - 1);
                    index--;
                }
            }
        }

        // 9. Counting Sort (ACTUALIZADO con Accesos y Asignaciones)
        public static void CountingSort(int[] arr)
        {
            int n = arr.Length;

            int max = arr[0];
            for (int i = 1; i < n; i++)
            {
                AccessCount++; // Leemos arr[i]
                if (arr[i] > max)
                    max = arr[i];
            }

            int[] count = new int[max + 1];
            int[] output = new int[n];

            // Conteo de ocurrencias
            for (int i = 0; i < n; i++)
            {
                count[arr[i]]++;
                AccessCount++; // Leemos arr[i] para usarlo como índice
            }

            // En CountingSort
            // Conteo acumulado
            for (int i = 1; i <= max; i++)
            {
                count[i] += count[i - 1];
                AssignmentCount++; // <--- AGREGAR ESTO hará que varíe según qué tan grandes sean los números
            }

            // Construcción del arreglo ordenado
            for (int i = n - 1; i >= 0; i--)
            {
                output[count[arr[i]] - 1] = arr[i];
                count[arr[i]]--;
                AccessCount++;      // Leemos arr[i]
                AssignmentCount++;  // Escribimos en output
            }

            // Copiar al arreglo original
            for (int i = 0; i < n; i++)
            {
                arr[i] = output[i];
                AssignmentCount++; // Escribimos en arr[i]
            }
        }


        // 10. Bucket Sort (ACTUALIZADO)
        public static void BucketSort(int[] arr)
        {
            if (arr == null || arr.Length == 0) return;

            int n = arr.Length;
            int max = arr[0];
            for (int i = 1; i < n; i++)
            {
                AccessCount++;
                if (arr[i] > max) max = arr[i];
            }

            int bucketCount = (int)Math.Sqrt(n);
            List<int>[] buckets = new List<int>[bucketCount];

            for (int i = 0; i < bucketCount; i++)
                buckets[i] = new List<int>();

            // Distribuir elementos
            for (int i = 0; i < n; i++)
            {
                AccessCount++; // Leemos arr[i]
                int index = (arr[i] * bucketCount) / (max + 1);
                buckets[index].Add(arr[i]);
                AssignmentCount++; // Asignación a la lista (lógica)
            }

            // Ordenar buckets y reasignar
            int idx = 0;
            for (int i = 0; i < bucketCount; i++)
            {
                // Ordenamos cada bucket (usamos Sort de lista por simplicidad en demo, 
                // o tu InsertSort adaptado si prefieres)
                buckets[i].Sort();

                foreach (int num in buckets[i])
                {
                    arr[idx++] = num;
                    AssignmentCount++; // Escribimos en el arreglo final
                }
            }
        }


        // 11. Radix Sort (ACTUALIZADO)
        public static void RadixSort(int[] arr)
        {
            if (arr == null || arr.Length == 0) return;

            int max = arr[0];
            for (int i = 1; i < arr.Length; i++)
            {
                AccessCount++;
                if (arr[i] > max) max = arr[i];
            }

            for (int exp = 1; max / exp > 0; exp *= 10)
            {
                CountingSortByDigit(arr, exp);
            }
        }

        private static void CountingSortByDigit(int[] arr, int exp)
        {
            int n = arr.Length;
            int[] output = new int[n];
            int[] count = new int[10];

            for (int i = 0; i < n; i++)
            {
                AccessCount++; // Leemos arr[i]
                int digit = (arr[i] / exp) % 10;
                count[digit]++;
            }

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = n - 1; i >= 0; i--)
            {
                AccessCount++; // Leemos arr[i]
                int digit = (arr[i] / exp) % 10;
                output[count[digit] - 1] = arr[i];
                count[digit]--;
                AssignmentCount++; // Escribimos en output
            }

            for (int i = 0; i < n; i++)
            {
                arr[i] = output[i];
                AssignmentCount++; // Escribimos en arr
            }
        }
    }
}
