using System;

namespace Calculadora.Models
{
    public class Operacion
    {
        public DateTime FechaHora { get; set; }
        public double Numero1 { get; set; }
        public double Numero2 { get; set; }
        public string OperacionRealizada { get; set; }
        public double Resultado { get; set; }

        public override string ToString()
        {
            return $"{FechaHora:HH:mm:ss} -> {Numero1} {OperacionRealizada} {Numero2} = {Resultado}";
        }
    }
}
