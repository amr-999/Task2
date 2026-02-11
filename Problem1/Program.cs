namespace Problem1
{
    internal class Program
    {
        static void Main(string[] args)
        {
			Console.WriteLine("Enter your days attended: ");
			int daysAttended = Convert.ToInt32(Console.ReadLine());
			if (daysAttended >= 20)
				Console.WriteLine("Excellent Attendance");
			else if (daysAttended <= 19 && daysAttended >= 10)
				Console.WriteLine("Eligible");
			else
				Console.WriteLine("Not Eligible");
		}
    }
}
