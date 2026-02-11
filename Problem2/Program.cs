namespace Problem2
{
    internal class Program
    {
        static void Main(string[] args)
        {
			Console.WriteLine("Menu:");
			Console.WriteLine("1 → Add Item");
			Console.WriteLine("2 → Delete Item");
			Console.WriteLine("3 → Update Item");
			Console.WriteLine("4 → Exit");
			int Choice = Convert.ToInt32(Console.ReadLine());
			switch (Choice)
			{
				case 1:
					Console.WriteLine("Add Item");
					break;
				case 2:
					Console.WriteLine("Delete Item");
					break;
				case 3:
					Console.WriteLine("Update Item");
					break;
				case 4:
					Console.WriteLine("Exit");
					break;
				default:
					Console.WriteLine("Invalid Choice");
					break;
			}
		}
    }
}
