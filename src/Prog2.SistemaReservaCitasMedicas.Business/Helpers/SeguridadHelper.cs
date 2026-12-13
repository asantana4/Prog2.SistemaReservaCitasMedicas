using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Prog2.SistemaReservaCitasMedicas.Business.Helpers
{
    internal static class SeguridadHelper
    {
        public static string ConvertirASha256(string textoPlano)
        {
            if (string.IsNullOrWhiteSpace(textoPlano))
            {
                return string.Empty;
            }

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytesEntrada = Encoding.UTF8.GetBytes(textoPlano);
                byte[] bytesHash = sha256.ComputeHash(bytesEntrada);

                var constructorHex = new StringBuilder(bytesHash.Length * 2);
                foreach (byte b in bytesHash)
                {
                    constructorHex.Append(b.ToString("x2"));
                }

                return constructorHex.ToString();
            }
        }
    }
}
