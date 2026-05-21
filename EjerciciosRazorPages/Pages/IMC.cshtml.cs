using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace EjerciciosRazorPages.Pages
{
    public class IMCModel : PageModel
    {
        [BindProperty]
        public double Peso { get; set; }

        [BindProperty]
        public double Altura { get; set; }

        public double Resultado { get; set; }
        public string Clasificacion { get; set; }

        public string ImagenUrl { get; set; }
        public void OnGet()
        {
        }

        public void OnPost()
        {
            Resultado = calcularICM(Peso, Altura);
            Clasificacion = obtenerClasificacion(Resultado);
            ImagenUrl = obtenerImagen(Resultado);
        }

        private double calcularICM(double peso, double altura)
        {
            return peso / (altura * altura);
        }
        private string obtenerClasificacion(double imc) {
            if (imc < 18) return "Peso bajo";
            else if (imc >= 18 && imc < 25) return "Peso normal";
            else if (imc >= 25 && imc < 27) return "Sobre peso";
            else if (imc >= 27 && imc < 30) return "Obesidad grado uno";
            else if (imc >= 30 && imc < 40) return "Obesidad grado dos";
            else return "Obesidad grado tres";
        }

        private string obtenerImagen(double imc)
        {
            if (imc < 18) return "/images/peso_bajo.png";
            else if (imc >= 18 && imc < 25) return "/images/peso_normal.png";
            else if (imc >= 25 && imc < 27) return "/images/sobre_peso.png";
            else if (imc >= 27 && imc < 30) return "/images/obesidad_1.png";
            else if (imc >= 30 && imc < 40) return "/images/obesidad_2.png";
            else return "/images/obesidad_3.png";
        }
    }
}
