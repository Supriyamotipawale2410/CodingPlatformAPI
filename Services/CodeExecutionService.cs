using System.Diagnostics;

namespace CodingPlatformAPI.Services;

public class CodeExecutionService
{
    public string ExecuteCode(string code, string language, string input)
    {
        switch (language.ToLower())
        {
            case "csharp":
                return ExecuteCSharp(code, input);

            case "java":
                return ExecuteJava(code, input);

            case "cpp":
                return ExecuteCpp(code, input);

            default:
                return "Unsupported language";
        }
    }

    private string ExecuteCSharp(string code, string input)
    {
        // your csharp execution logic here
        return "output";
    }

    private string ExecuteJava(string code, string input)
    {
        return "output";
    }

    private string ExecuteCpp(string code, string input)
    {
        return "output";
    }
}