namespace zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");


            try
            {
                int number = int.Parse(Console.ReadLine());
                Month(number);
            }
            catch (Exception ex)
            {

                Console.WriteLine(ex.Message);
            }



        }


        public static void Month(int month)
        {
            if (month < 1 || month > 12)
            {
                throw new Exception("Invalid month number");
            }
            string[] months = { "January", "February", "March", "April", "May", "June", "July", "August", "September", "October", "November", "December" };
            Console.WriteLine(months[month - 1]);


        }




    }
}
