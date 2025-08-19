using System.Security.Cryptography;

namespace homework.application.Common.Extensions;

/// <summary>
/// Simple test class to verify code generation functionality
/// This can be used for manual testing or unit tests
/// </summary>
public static class CodeGeneratorTests
{
    public static void TestCodeGeneration()
    {
        Console.WriteLine("Testing Code Generation...");
        
        // Test basic code generation
        var code1 = CodeGenerator.GenerateCode();
        var code2 = CodeGenerator.GenerateCode();
        
        Console.WriteLine($"Generated Code 1: {code1}");
        Console.WriteLine($"Generated Code 2: {code2}");
        Console.WriteLine($"Codes are different: {code1 != code2}");
        Console.WriteLine($"Code 1 length: {code1.Length}");
        Console.WriteLine($"Code 2 length: {code2.Length}");
        
        // Test unique code generation
        var existingCodes = new List<string> { "abc12", "def34", "ghi56" };
        var uniqueCode = CodeGenerator.GenerateUniqueCode(existingCodes);
        
        Console.WriteLine($"Existing codes: {string.Join(", ", existingCodes)}");
        Console.WriteLine($"Generated unique code: {uniqueCode}");
        Console.WriteLine($"Is unique: {!existingCodes.Contains(uniqueCode)}");
        
        // Test code format validation
        var isValidFormat = IsValidCodeFormat(uniqueCode);
        Console.WriteLine($"Valid format: {isValidFormat}");
    }
    
    private static bool IsValidCodeFormat(string code)
    {
        if (string.IsNullOrEmpty(code) || code.Length != 5)
            return false;
            
        return code.All(c => char.IsLower(c) || char.IsDigit(c));
    }
}
