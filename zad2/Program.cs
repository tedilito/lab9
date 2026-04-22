namespace zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            double number = double.Parse(Console.ReadLine());
            Exception ex = new Exception("Invalid number");

            try
            {
               
                if (number <= 0)
                {
                    throw ex;
                }
                


                double squaredNum = Math.Sqrt(number);
                Console.WriteLine(squaredNum);
            }
            catch (Exception)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                Console.WriteLine("End of program!");
            }

        }
    }
}
