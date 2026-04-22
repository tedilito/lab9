using System;

namespace zad4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Time time = new Time();
            try
            {
                time.SetTime(12, 30, 45);
                Console.WriteLine("Time set successfully");
                time.SetTime(25, 30, 45);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}