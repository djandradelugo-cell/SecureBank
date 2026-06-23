using System;
using System.Collections.Generic;

namespace SecureBank
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Transaccion> transacciones = new List<Transaccion>();

            transacciones.Add(
                new Transferencia(
                    "ABC12345",
                    250000m,
                    "CA-001"));

            transacciones.Add(
                new Transferencia(
                    "TOKEN123",
                    750000m,
                    "CA-002"));

            transacciones.Add(
                new PagoServicio(
                    "123",
                    50000m,
                    10));

            transacciones.Add(
                new PagoServicio(
                    "PAGO2025",
                    15000m,
                    0));

            Console.WriteLine("Sistema SecureBank");
            Console.WriteLine("");

            foreach (Transaccion transaccion in transacciones)
            {
                Console.WriteLine(transaccion.Procesar());
            }

            Console.WriteLine("");
            Console.WriteLine("Fin del procesamiento");

            Console.ReadKey();
        }
    }
}