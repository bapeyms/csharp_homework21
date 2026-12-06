using System.Text.RegularExpressions;
namespace csharp_homework21;

class Program
{
    static readonly Regex EmailRegex = new Regex(
        @"(?<![A-Za-z0-9._-])[A-Za-z0-9._-]+@(?:[A-Za-z0-9-]+\.)+[A-Za-z]{2,6}(?![A-Za-z0-9-])",
        RegexOptions.Compiled);
    
    static void Main(string[] args)
    {
        string text = @"alex@gmail.com, john.doe@yahoo.com, maria_123@outlook.com,
                        test-user@company.ua, admin123@mail.co.uk,
                        alexgmail.com, john@, @gmail.com, alex@gmail, alex@gmail.c";
        MatchCollection matches = EmailRegex.Matches(text);
        Console.WriteLine($"Matches found: {matches.Count}");
        foreach (Match match in matches)
            Console.WriteLine(match.Value);
    }
}