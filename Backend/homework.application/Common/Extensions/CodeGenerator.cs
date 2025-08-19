using System.Security.Cryptography;

namespace homework.application.Common.Extensions;

public static class CodeGenerator
{
    private static readonly string Characters = "abcdefghijklmnopqrstuvwxyz0123456789";
    private static readonly RandomNumberGenerator Rng = RandomNumberGenerator.Create();

    /// <summary>
    /// Generates a random 5-character code using lowercase letters (a-z) and numbers (0-9)
    /// </summary>
    /// <returns>A random 5-character string</returns>
    public static string GenerateCode()
    {
        var bytes = new byte[5];
        Rng.GetBytes(bytes);
        
        var code = new char[5];
        for (int i = 0; i < 5; i++)
        {
            code[i] = Characters[bytes[i] % Characters.Length];
        }
        
        return new string(code);
    }

    /// <summary>
    /// Generates a unique code that doesn't exist in the provided existing codes
    /// </summary>
    /// <param name="existingCodes">List of existing codes to avoid duplicates</param>
    /// <param name="maxAttempts">Maximum attempts to generate a unique code (default: 100)</param>
    /// <returns>A unique 5-character code</returns>
    /// <exception cref="InvalidOperationException">Thrown when unable to generate unique code after max attempts</exception>
    public static string GenerateUniqueCode(IEnumerable<string> existingCodes, int maxAttempts = 100)
    {
        var existingCodesSet = existingCodes.ToHashSet(StringComparer.OrdinalIgnoreCase);
        
        for (int attempt = 0; attempt < maxAttempts; attempt++)
        {
            var code = GenerateCode();
            if (!existingCodesSet.Contains(code))
            {
                return code;
            }
        }
        
        throw new InvalidOperationException($"Unable to generate unique code after {maxAttempts} attempts");
    }
}
