using Issues.Easy;

namespace Issues;

class Program
{
    static void Main(string[] args)
    {
        // 20. valid-parentheses
        Solution solution = new Solution();
        
        string s1 = "({}{}[[]])";
        string s2 = "({{}[[]])";

        Console.WriteLine($"Результат:");
        Console.WriteLine($"{s1} - {solution.IsValid(s1)}");
        Console.WriteLine($"{s2} - {solution.IsValid(s2)}");
    }
}