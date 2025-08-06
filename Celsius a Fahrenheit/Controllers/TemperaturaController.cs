using Microsoft.AspNetCore.Mvc;
using Celsius_a_Fahrenheit.Models;  

namespace Celsius_a_Fahrenheit.Controllers
{
    public class TemperaturaController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Convertir(double celsius)
        {
            double fahrenheit = (celsius * 9 / 5) + 32;
            var modelo = new Temperatura
            {
                Celsius = celsius,
                Fahrenheit = fahrenheit
            };

            return View("Resultado", modelo);
        }
    }
}
