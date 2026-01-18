namespace ConsoleApp10
{
    public delegate void RateDelegate(double rate);

    class Exchange
    {
        private double rate;
        private double minRate;
        private double maxRate;

        private RateDelegate rateDelegate;

        public event RateDelegate RateChanged
        {
            add
            {
                rateDelegate += value;
                Console.WriteLine(value.Method.Name + " subscribed");
            }
            remove
            {
                rateDelegate -= value;
                Console.WriteLine(value.Method.Name + " unsubscribed");
            }
        }

        public Exchange(double start, double min, double max)
        {
            rate = start;
            minRate = min;
            maxRate = max;
        }

        public void GenerateRate()
        {
            Random rnd = new Random();
            rate += rnd.NextDouble() * 10 - 5;

            Console.WriteLine($"\nNew rate: {rate:F2}");

            if (rate <= minRate)
            {
                Console.WriteLine("!!! MIN RATE reached !!!");
            }

            if (rate >= maxRate)
            {
                Console.WriteLine("!!! MAX RATE reached !!!");
            }

            rateDelegate?.Invoke(rate);
        }
    }

    class Trader
    {
        public string Name { get; set; }
        public double Money { get; set; }
        public double TargetBuy { get; set; }
        public double TargetSell { get; set; }

        public void OnRateChanged(double rate)
        {
            if (rate <= TargetBuy && Money >= rate)
            {
                Money -= rate;
                Console.WriteLine($"{Name} BUY at {rate:F2}, money left: {Money:F2}");
            }
            else if (rate >= TargetSell)
            {
                Money += rate;
                Console.WriteLine($"{Name} SELL at {rate:F2}, money now: {Money:F2}");
            }
        }
    }
        internal class Program
    {
        static void Main(string[] args)
        {
            List<Trader> list = new List<Trader>()
    {
        new Trader
        {
            Name = "Sasha",
            Money = 500,
            TargetBuy = 95,
            TargetSell = 105
        },
        new Trader
        {
            Name = "Olga",
            Money = 300,
            TargetBuy = 92,
            TargetSell = 108
        },
        new Trader
        {
            Name = "Roma",
            Money = 400,
            TargetBuy = 97,
            TargetSell = 103
        },
        new Trader
        {
            Name = "Viktor",
            Money = 350,
            TargetBuy = 94,
            TargetSell = 106
        },
        new Trader
        {
            Name = "Valentyn",
            Money = 600,
            TargetBuy = 96,
            TargetSell = 104
        }
    };

            Exchange exchange = new Exchange(100, 90, 110);

            foreach (Trader trader in list)
            {
                exchange.RateChanged += new RateDelegate(trader.OnRateChanged);
            }

            exchange.RateChanged -= list[4].OnRateChanged;

            exchange.GenerateRate();
            exchange.GenerateRate();
            exchange.GenerateRate();

            Console.WriteLine("----------------------------");

            exchange.GenerateRate();
            exchange.GenerateRate();

            Console.ReadLine();
        }

    }
}
