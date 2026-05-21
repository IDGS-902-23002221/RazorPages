using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class CifradoCesarModel : PageModel
    {
        
        public string alfabeto = "ABCDEFGHIJKLMNOPQRSTUVXYZ";
        public string resultado = "";
        [BindProperty]
        public string mensaje { get; set; }
        [BindProperty]
        public int n { get; set; }

        private string cifrar(string mensaje, int n)
        {
            string resultado = "";
            foreach (char c in mensaje.ToUpper())
            {
                if (alfabeto.Contains(c))
                {
                    int posicion = alfabeto.IndexOf(c);
                    int Nuevaposicion = (posicion + n) % alfabeto.Length;
                    resultado += alfabeto[Nuevaposicion];
                }
                else
                {
                    resultado += c;
                }
            }
            string mensajeCifrado = resultado;
            return mensajeCifrado;

        }
        
        private string decifrar(string mensajeCifrado, int n)
        {
            string resultado = "";
            foreach(char c in mensajeCifrado.ToUpper())
            {
                if (alfabeto.Contains(c))
                {
                    int posicion = alfabeto.IndexOf(c);
                    int NuevaPosicion = ((posicion - n) % alfabeto.Length + alfabeto.Length) % alfabeto.Length;
                    Console.WriteLine($"letra: {c} | Pos: {posicion} | NuevaPos:{NuevaPosicion} | Resultado: {alfabeto[NuevaPosicion]}");
                    resultado += alfabeto[NuevaPosicion];
                }
                else
                {
                    resultado += c;
                }
            }
            string mensajeDecifrado = resultado;
            return mensajeDecifrado;
        }

        public void OnGet()
        {
        }

        public void OnPostCifrar()
        {
            resultado = cifrar(mensaje, n);
        }

        public void OnPostDecifrar()
        {
            resultado = decifrar(mensaje, n);
        }
    }
}
