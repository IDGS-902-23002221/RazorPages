using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Collections;
using System.Runtime.CompilerServices;

namespace EjerciciosRazorPages.Pages
{
    public class ArraysModel : PageModel
    {
        public int[] arreglo { get; set; }
        public int[] arregloOrdenado { get; set; }
        public double suma { get; set; }
        public double prom { get; set; }
        public string moda { get; set; }
        public double mediana { get; set; }

        private int[] arregloNumeros()
        {
            Random rdm = new Random();
            int[] arreglo = new int[20];

            for(int i = 0; i < 20; i++)
            {
                arreglo[i] = rdm.Next(0, 101); 
            }
            return arreglo;
        }
        
        private double sumaArreglo(int[] arreglo)
        {
            double suma = 0;

            foreach(int n in arreglo)
            {
                suma = suma + n;
            }
            return suma;
        }
        
        private double promedio(int[] arreglo)
        {
            double sum = sumaArreglo(arreglo);

            int cantNumeros = arreglo.Length;

            double prom = sum / cantNumeros;

            return prom;

        }

        private int[] ordenarArreglo(int[] arreglo)
        {
            int[] arregloOrdenado = (int[])arreglo.Clone();
            Array.Sort(arregloOrdenado);

            return arregloOrdenado;
        }

        private double calcularMediana(int[] arreglo)
        {
            int[] ordenado = ordenarArreglo(arreglo);
            int mid = ordenado.Length / 2;
            return (ordenado[mid - 1] + ordenado[mid]) / 2.0;
        }

        private string calcularModa(int[] arreglo)
        {
            Dictionary<int, int> conteo = new Dictionary<int, int>();

            foreach (int n in arreglo)
            {
                if (conteo.ContainsKey(n))
                    conteo[n]++;
                else
                    conteo[n] = 1;
            }

            int maxReps = conteo.Values.Max();
            string moda = "";

            if (maxReps == 1)
            {
                moda = "No hay moda, ningun numero se repite";
            }
            else
            {
                foreach (var par in conteo)
                {
                    if (par.Value == maxReps)
                        moda += par.Key + " ";

                }
            }
            return moda;
        }


        public void OnGet()
        {
            arreglo = arregloNumeros();
            arregloOrdenado = ordenarArreglo(arreglo);
            suma = sumaArreglo(arreglo);
            prom = promedio(arreglo);
            moda = calcularModa(arreglo);
            mediana = calcularMediana(arreglo);

        }
    }
}
