using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecureBank
{
    public class Transferencia : Transaccion
    {
        public decimal Monto { get; set; }

        public string CuentaDestino { get; set; }

        public Transferencia(string tokenSeguridad, decimal monto, string cuentaDestino)
            : base(tokenSeguridad)
        {
            Monto = monto;
            CuentaDestino = cuentaDestino;
        }

        public override string Procesar()
        {
            if (TokenSeguridad == "INVALIDO")
            {
                return "Transferencia rechazada: token de seguridad inválido.";
            }

            if (Monto > 500000)
            {
                return $"Transferencia a la cuenta {CuentaDestino}: requiere autorización presencial.";
            }

            return $"Transferencia procesada correctamente. Destino: {CuentaDestino}. Monto: ${Monto}.";
        }
    }
}