namespace RetailBilling
{
    using System;
    enum CustomerType { Regular, Premium }

    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("Enter Customer Type and Purchase Amount (e.g., Regular 10000):");
                var line = Console.ReadLine();

                if (line == null || line.Trim().Equals("exit", StringComparison.CurrentCultureIgnoreCase))
                    break;

                var input = line.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (input.Length != 2)
                {
                    Console.WriteLine("Invalid input format. Please enter in the format: <CustomerType> <Amount>");
                    return;
                }

                if (!Enum.TryParse(input[0], true, out CustomerType customerType))
                {
                    Console.WriteLine("Invalid Customer Type.");
                    return;
                }

                if (!decimal.TryParse(input[1], out decimal purchaseAmount))
                {
                    Console.WriteLine("Invalid Purchase Amount.");
                    return;
                }

                Console.WriteLine($"Bill Amount: {GetDiscountRate(customerType, purchaseAmount)}");
            }
        }

        static decimal GetDiscountRate(CustomerType type, decimal amount)
        {
            decimal bill = 0;
            if (type == CustomerType.Regular)
            {
                if (amount > 10000)
                {
                    bill += (amount - 10000) * 0.80m;
                    amount = 10000;
                }
                if (amount > 5000)
                {
                    bill += (amount - 5000) * 0.90m;
                    amount = 5000;
                }
                bill += amount;
            }
            else if (type == CustomerType.Premium)
            {
                if (amount > 12000)
                {
                    bill += (amount - 12000) * 0.70m;
                    amount = 12000;
                }
                if (amount > 8000)
                {
                    bill += (amount - 8000) * 0.80m;
                    amount = 8000;
                }
                if (amount > 4000)
                {
                    bill += (amount - 4000) * 0.85m;
                    amount = 4000;
                }
                bill += amount * 0.90m;
            }

            return bill;
        }
    }
}
