using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class ExpansionDeBinomioModel : PageModel
    {
        [BindProperty]
        public int n { get; set; }
        [BindProperty]
        public int a { get; set; }
        [BindProperty]
        public int b { get; set; }

        [BindProperty]
        public string x { get; set; }
        
        [BindProperty]
        public string y { get; set; }

        public string resultado { get; set; }

        public long factorial(int n)
        {
            long resultado = 1;
            for (int i = 1; i <= n; i++)
            {
                resultado = resultado * i;
            }
            return resultado;
        }

        private long coeficiente(int n, int k)
        {
            return factorial(n) / (factorial(k) * factorial(n - k));
        }

        private string construirTermino(long coeficiente, int a, int b,string x, string y, int expX, int expY)
        {
            string termino = "";

            long coefTotal = coeficiente * (long)Math.Pow(a, expX) * (long)Math.Pow(b, expY);
            termino += coefTotal;

            if (expX > 0) termino += "y";
            if (expX > 1) termino += "^" + expX;
            if (expY > 0) termino += "y";
            if (expY > 1) termino += "^" + expY;

            return termino;
        }

        private string expandir(int a, int b,string x, string y, int n)
        {
            string resultado = "";

            for (int k = 0; k <= n; k++)
            {
                long coef = coeficiente(n, k);
                string termino = construirTermino(coef, a, b,x,y, n-k,k);
                resultado += termino;
                if (k < n) resultado += " + ";
            }
            return resultado;
        }             
            
        public void OnGet()
        {
        }

        public void OnPostExpandir()
        {
            resultado = expandir(a, b,x,y, n);
        }
    }
}
