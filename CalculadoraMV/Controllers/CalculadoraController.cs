using CalculadoraMV.Models;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using System.Reflection;

namespace CalculadoraMV.Controllers
{
    public class CalculadoraController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(new Calculadora());
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Calcular(string operacion, double n1, double n2)
        {
            var modelo = new Calculadora { Numero1 = n1, Numero2 = n2 };
            double resultado;

            switch (operacion)
            {
                case "sumar": resultado = modelo.Sumar(); break;
                case "restar": resultado = modelo.Restar(); break;
              
                default:
                    ModelState.AddModelError(string.Empty, "Operación no válida.");
                    ViewBag.Resultado = null;
                    return View("Index", modelo);
            }

            ViewBag.Resultado = resultado;
            ViewBag.Operacion = operacion;
            return View("Index", modelo);
        }

    

      }
    
}
