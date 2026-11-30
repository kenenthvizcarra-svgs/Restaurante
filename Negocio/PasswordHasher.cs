using System.Security.Cryptography;

namespace Restaurante.Negocio
{

    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iteraciones = 100_000;

        public static string Hash(string clave)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(clave, salt, Iteraciones, HashAlgorithmName.SHA256, KeySize);
            return $"{Iteraciones}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }

        public static bool Verificar(string clave, string almacenado)
        {
            var partes = almacenado.Split('.');
            if (partes.Length != 3 || !int.TryParse(partes[0], out int iter)) return false;

            byte[] salt = Convert.FromBase64String(partes[1]);
            byte[] esperado = Convert.FromBase64String(partes[2]);
            byte[] calculado = Rfc2898DeriveBytes.Pbkdf2(clave, salt, iter, HashAlgorithmName.SHA256, esperado.Length);

            // Comparación en tiempo constante
            return CryptographicOperations.FixedTimeEquals(calculado, esperado);
        }
    }
}
