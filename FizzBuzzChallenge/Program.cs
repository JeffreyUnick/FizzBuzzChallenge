namespace FizzBuzzChallenge;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine(FizzBuzzChallenge(15));
        Console.WriteLine(FizzBuzzChallenge(9));
        Console.WriteLine(FizzBuzzChallenge(5));
        Console.WriteLine(FizzBuzzChallenge(94));
    }

    public static string FizzBuzzChallenge(int number)
    {
        if (number % 3 == 0 && number % 5 == 0)
        {
            return "FizzBuzz";
        }
        else if (number % 5 == 0)
        {
            return "Buzz";
        }
        else if (number % 3 == 0)
        {
            return "Fizz";
        }
        else return number.ToString();
    }
}

