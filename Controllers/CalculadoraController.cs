using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;
using Calculadora.Models;

namespace Calculadora.Controllers
{
    public class CalculadoraController : Controller
    {
        private static List<Operacion> historial = new List<Operacion>();

        public IActionResult Index()
        {
            return View(historial);
        }

        [HttpPost]
        public IActionResult Calcular(double numero1, double numero2, string operacion)
        {
            double resultado = 0;
            string simbolo = "";

            switch (operacion)
            {
                case "Suma":
                    resultado = numero1 + numero2;
                    simbolo = "+";
                    break;
                case "Resta":
                    resultado = numero1 - numero2;
                    simbolo = "-";
                    break;
                case "Multiplicacion":
                    resultado = numero1 * numero2;
                    simbolo = "x";
                    break;
                case "Division":
                    if (numero2 == 0)
                    {
                        ViewBag.MensajeError = "⚠️ No se puede dividir entre cero.";
                        return View("Index", historial);
                    }
                    resultado = numero1 / numero2;
                    simbolo = "/";
                    break;
            }

            historial.Add(new Operacion
            {
                FechaHora = DateTime.Now,
                Numero1 = numero1,
                Numero2 = numero2,
                OperacionRealizada = simbolo,
                Resultado = resultado
            });

            ViewBag.Resultado = resultado;
            return View("Index", historial);
        }

        [HttpPost]
        public IActionResult Limpiar()
        {
            historial.Clear();
            return RedirectToAction("Index");
        }

        public IActionResult ExportarCSV()
        {
            var contenido = "FechaHora,Numero1,Operacion,Numero2,Resultado\n";
            foreach (var op in historial)
            {
                contenido += $"{op.FechaHora:yyyy-MM-dd HH:mm:ss},{op.Numero1},{op.OperacionRealizada},{op.Numero2},{op.Resultado}\n";
            }
            var bytes = System.Text.Encoding.UTF8.GetBytes(contenido);
            return File(bytes, "text/csv", $"Historial_{DateTime.Now:yyyyMMdd_HHmmss}.csv");
        }
    }
}
