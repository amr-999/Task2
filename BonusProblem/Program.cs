namespace BonusProblem
{
    internal class Program
    {
        static void Main(string[] args)
        {
			Console.WriteLine("Enter vehicle type (1-Car, 2-Motorcycle, 3-Truck):");
			int vehicleType = Convert.ToInt32(Console.ReadLine());
			Console.WriteLine("Enter parking hours:");
			int parkingHours = Convert.ToInt32(Console.ReadLine());
			Console.WriteLine("Enter membership type (0-None, 1-Silver, 2-Gold):");
			int membership = Convert.ToInt32(Console.ReadLine());
			int priceHour = 0;
			switch (vehicleType)
			{
				case 1:
					priceHour = 10;
					break;
				case 2:
					priceHour = 5;
					break;
				case 3:
					priceHour = 20;
					break;
				default:
					Console.WriteLine("Try again");
					break;
			}
			double priceParking = 0;
			if (parkingHours <= 2 && parkingHours > 0)
				priceParking = parkingHours * priceHour;
			else
				priceParking = ((parkingHours - 2) * priceHour * 1.5) + 2 * priceHour;
			double totalPrice = 0;
			switch (membership)
			{
				case 0:
					totalPrice = priceParking;
					break;
				case 1:
					totalPrice = priceParking * 0.9;
					break;
				case 2:
					totalPrice = priceParking * 0.8;
					break;
			}
			Console.WriteLine($"Total price: {totalPrice}");
		}
    }
}
