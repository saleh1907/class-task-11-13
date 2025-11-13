namespace Sinif_task;


/*delegate bool NumberFilter(int num);

public  class Program
{
   static List<int> ApplyFilter(int[] numbers, NumberFilter filter)
{
    List<int> result = new List<int>();
    foreach (int num in numbers)
    {
        if (filter(num))
        result.Add(num);
    }
    return result;

}
static void Main(string[] args)
{
    int [] numbers = { 1, 2, 3,-8,0,4,6,9 };

    NumberFilter EvenFilter = n => n % 2 == 0;
    NumberFilter OddFilter =n => n % 2 != 0;
    NumberFilter PositiveFilter = n => n > 0;
    NumberFilter NegativeFilter = n => n < 0;
    Console.WriteLine("cut ededler " + string.Join(" " ,ApplyFilter(numbers,EvenFilter)));
   Console.WriteLine("tek ededler" + string.Join(" ", ApplyFilter(numbers,OddFilter)));
    Console.WriteLine("Musbet ededler"+string.Join(" ", ApplyFilter(numbers,PositiveFilter)));
    Console.WriteLine("menfi ededler"+string.Join(" ",ApplyFilter(numbers,NegativeFilter)));
}
}
*/

delegate void Logger(string text);
class LoggerSystem
{
    public static void LogMessage(string text,Logger logger)
    {
        logger(text);
    }
}
public class Program
{
  
    static void Main(string[] args)
    {
        Logger ConsoleLogger =msg =>Console.WriteLine(msg);
        Logger timeLogger=msg =>Console.WriteLine($"{DateTime.Now:T} {msg}");
        Logger filelLogger = msg => Console.WriteLine($"mesaj fayla yazildi{msg}");
        LoggerSystem.LogMessage("Yaxsilara Salam",ConsoleLogger);
        LoggerSystem.LogMessage("proses bitdi",timeLogger);
       
        LoggerSystem.LogMessage("fayla yazildi", filelLogger);    
        
    }
}