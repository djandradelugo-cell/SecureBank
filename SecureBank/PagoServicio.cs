using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecureBank
{
    public class PagoServicio : Transaccion
    {
        public int DiasVencido { get; set; }

        public decimal Monto { get; set; }

        public PagoServicio(string tokenSeguridad, decimal monto, int diasVencido)
            : base(tokenSeguridad)
        {
            Monto = monto;
            DiasVencido = diasVencido;
        }

        public override string Procesar()
        {
            if (TokenSeguridad == "INVALIDO")
            {
                return "Pago rechazado: token de seguridad inválido.";
            }

            decimal montoFinal = Monto;

            if (DiasVencido > 0)
            {
                decimal interesDiario = 0.01m;

                montoFinal = Monto *
                              (decimal)System.Math.Pow(
                                  (double)(1 + interesDiario),
                                  DiasVencido);

                return $"Pago vencido {DiasVencido} días. Monto original: ${Monto}. Total con interés: ${montoFinal:F2}.";
            }

            return $"Pago procesado correctamente. Total abonado: ${Monto}.";
        }
    }
}