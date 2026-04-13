using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PointUpdate.Services
{
    public class ContactEncryptor
    {
        private static readonly int XOR_KEY = 37; // You can choose any key between 0-255

        public static string Encrypt(string contactNumber)
        {
            byte[] digits = Encoding.UTF8.GetBytes(contactNumber);
            byte[] encrypted = new byte[digits.Length];

            for (int i = 0; i < digits.Length; i++)
            {
                encrypted[i] = (byte)(digits[i] ^ XOR_KEY); // XOR each byte
            }

            // Base64 encode the result (includes symbols like +, /, and =)
            return Convert.ToBase64String(encrypted);
        }

        public static string Decrypt(string encoded)
        {
            byte[] decoded = Convert.FromBase64String(encoded);
            byte[] decrypted = new byte[decoded.Length];

            for (int i = 0; i < decoded.Length; i++)
            {
                decrypted[i] = (byte)(decoded[i] ^ XOR_KEY); // Reverse XOR
            }

            return Encoding.UTF8.GetString(decrypted);
        }
    }
}
