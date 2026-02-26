public class Program
{

    public interface IRideFareStrategy
    {
        decimal CalculateFare(double distance, double duration);
    }

    public class StandardRideStrategy : IRideFareStrategy
    {
        public decimal CalculateFare(double distance, double duration)
        {
            decimal perKmRate = 10;
            decimal perMinuteRate = 2;
            decimal TotalFare = (decimal)(distance * (double)perKmRate) + (decimal)(duration * (double)perMinuteRate);
            return TotalFare;
        }
    }

    public class PremiumRideStrategy : IRideFareStrategy
    {
        public decimal CalculateFare(double distance, double duration)
        {
            decimal perKmRate = 20;
            decimal perMinuteRate = 5;
            decimal tax = 10m;
            decimal TotalFare = (decimal)(distance * (double)perKmRate) + (decimal)(duration * (double)perMinuteRate) + tax;
            return TotalFare;
        }
    }

    public class BikeRideStrategy : IRideFareStrategy
    {
        public decimal CalculateFare(double distance, double duration)
        {
            decimal perKmRate = 8;
            decimal perMinuteRate = 1;
            decimal fxiedServiceCharges = 15;
            decimal TotalFare = (decimal)(distance * (double)perKmRate) + (decimal)(duration * (double)perMinuteRate) + fxiedServiceCharges;
            return TotalFare;
        }
    }


    public class Client
    {
        private IRideFareStrategy _rideFare;
        public Client(IRideFareStrategy rideFare)
        {
            _rideFare = rideFare;
        }

        public decimal FinalFare(double distance, double duration)
        {
            var fare = _rideFare.CalculateFare(distance, duration);
            return fare;
        }
    }



    public static void Main()
    {
        Console.WriteLine("Ride Fare Calculation");

        Console.WriteLine();
        Console.WriteLine("Choose Ride");
        Console.WriteLine("1. Standard Ride");
        Console.WriteLine("2. Premium Ride");
        Console.WriteLine("3. Bike Ride");
        Console.WriteLine();

        string rideType = Convert.ToString(Console.ReadLine());

        if (rideType == "1")
        {
            IRideFareStrategy rideFare = new StandardRideStrategy();
            Client client = new Client(rideFare);
            var Fare = client.FinalFare(10, 7);

            Console.WriteLine($"Yout total fare is {Fare}");
        }
        else if (rideType == "2")
        {
            IRideFareStrategy rideFare = new PremiumRideStrategy();
            Client client = new Client(rideFare);
            var Fare = client.FinalFare(10, 7);

            Console.WriteLine($"Yout total fare is {Fare}");

        }
        else if (rideType == "3")
        {
            IRideFareStrategy rideFare = new BikeRideStrategy();
            Client client = new Client(rideFare);
            var Fare = client.FinalFare(10, 7);

            Console.WriteLine($"Yout total fare is {Fare}");
        }

    }
}