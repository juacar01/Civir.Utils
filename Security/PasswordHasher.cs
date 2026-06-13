using System.Security.Cryptography;
using System.Text;
using Konscious.Security.Cryptography;

namespace Civir.Utils.Security;

public class PasswordHasher: IPasswordHasher
{
// Configuraciones recomendadas por OWASP
    private const int DegreeOfParallelism = 4;
    //private const int MemorySize = 65536; // 64 MB
    private const int MemorySize = 19456; // 19 MB
    
    //private const int Iterations = 3;
    private const int Iterations = 4;
    
    private const int SaltSize = 16; // 128 bits
    private const int HashSize = 32; // 256 bits

    public string HashPassword(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            throw new ArgumentException("La contraseña no puede estar vacía.");

        // 1. Generar un Salt aleatorio criptográficamente seguro
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

        // 2. Configurar el core de Argon2id
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = DegreeOfParallelism,
            MemorySize = MemorySize,
            Iterations = Iterations
        };

        // 3. Obtener los bytes del Hash
        byte[] hash = argon2.GetBytes(HashSize);

        // 4. Formatear el resultado para guardarlo en UN SOLO campo de la BD:
        // Formato: iteraciones:memoria:paralelismo:saltBase64:hashBase64
        return $"{Iterations}:{MemorySize}:{DegreeOfParallelism}:{Convert.ToBase64String(salt)}:{Convert.ToBase64String(hash)}";
    }

    public bool VerifyPassword(string password, string hashedPassword)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(hashedPassword))
            return false;

        // 1. Descomponer el string almacenado
        var parts = hashedPassword.Split(':');
        if (parts.Length != 5) return false;

        int iterations = int.Parse(parts[0]);
        int memorySize = int.Parse(parts[1]);
        int degreeOfParallelism = int.Parse(parts[2]);
        byte[] salt = Convert.FromBase64String(parts[3]);
        byte[] expectedHash = Convert.FromBase64String(parts[4]);

        // 2. Calcular el hash de la contraseña ingresada usando los MISMOS parámetros y el MISMO salt
        using var argon2 = new Argon2id(Encoding.UTF8.GetBytes(password))
        {
            Salt = salt,
            DegreeOfParallelism = degreeOfParallelism,
            MemorySize = memorySize,
            Iterations = iterations
        };

        byte[] actualHash = argon2.GetBytes(expectedHash.Length);

        // 3. Comparación en tiempo constante para evitar ataques de temporización (Timing Attacks)
        return CryptographicOperations.FixedTimeEquals(actualHash, expectedHash);
    }
}