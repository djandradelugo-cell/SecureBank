using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SecureBank
{
    public class Transaccion
    {
        private string _tokenSeguridad;

        public string TokenSeguridad
        {
            get { return _tokenSeguridad; }
            set
            {
                if (value != null && value.Length == 8)
                {
                    _tokenSeguridad = value;
                }
                else
                {
                    _tokenSeguridad = "INVALIDO";
                }
            }
        }

        public Transaccion(string tokenSeguridad)
        {
            TokenSeguridad = tokenSeguridad;
        }

        public virtual string Procesar()
        {
            return $"Procesando transacción con token {TokenSeguridad}.";
        }
    }
}