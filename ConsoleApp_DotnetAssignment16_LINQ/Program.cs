using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqAggregationDemo
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    public class Order
    {
        public int OrderId { get; set; }
        public int PersonId { get; set; }
        public decimal Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Person> people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 1, 15) },
                new Order { OrderId = 2, PersonId = 1, Amount = 50, OrderDate = new DateTime(2025, 2, 20) },
                new Order { OrderId = 3, PersonId = 3, Amount = 75, OrderDate = new DateTime(2025, 3, 5) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 3, 15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 4, 10) }
            };

            Console.WriteLine("===== LINQ Aggregation & Querying =====\n");

            Console.WriteLine("1. Aggregation Operations:");
            var personOrders = people.GroupJoin(
                orders,
                p => p.Id,
                o => o.PersonId,
                (person, ords) => new
                {
                    PersonName = person.Name,
                    TotalOrders = ords.Count(),
                    TotalAmount = ords.Sum(o => o.Amount),
                    MinOrder = ords.Any() ? ords.Min(o => o.Amount) : 0,
                    MaxOrder = ords.Any() ? ords.Max(o => o.Amount) : 0,
                    AvgOrder = ords.Any() ? ords.Average(o => o.Amount) : 0
                });

            foreach (var po in personOrders)
            {
                Console.WriteLine($"{po.PersonName,-10} | Orders: {po.TotalOrders,-2} | Sum: {po.TotalAmount,-4} | Min: {po.MinOrder,-3} | Max: {po.MaxOrder,-3} | Avg: {po.AvgOrder:F2}");
            }

            var avgOlderThan30 = orders
                .Join(people, o => o.PersonId, p => p.Id, (o, p) => new { o.Amount, p.Age })
                .Where(x => x.Age > 30)
                .Average(x => x.Amount);

            Console.WriteLine($"\nAverage order amount for people older than 30: {avgOlderThan30:F2}");

            Console.WriteLine("\n2. Element Operators:");
            var specificDate = new DateTime(2025, 3, 5);
            var orderOnDate = orders.SingleOrDefault(o => o.OrderDate == specificDate);
            Console.WriteLine(orderOnDate != null
                ? $"Order found on {specificDate.ToShortDateString()} → ID: {orderOnDate.OrderId}, Amount: {orderOnDate.Amount}"
                : $"No order found on {specificDate.ToShortDateString()}");

            var firstOrderAbove150 = orders.FirstOrDefault(o => o.Amount > 150);
            Console.WriteLine(firstOrderAbove150 != null
                ? $"First order >150: ID {firstOrderAbove150.OrderId}, Amount {firstOrderAbove150.Amount}"
                : "No order found with amount >150");

            Console.WriteLine("\n3. Quantifier Operators:");
            bool allPlacedOrders = people.All(p => orders.Any(o => o.PersonId == p.Id));
            bool anyAbove250 = orders.Any(o => o.Amount > 250);
            Console.WriteLine($"All people placed at least one order: {allPlacedOrders}");
            Console.WriteLine($"Any order >250 exists: {anyAbove250}");

            Console.WriteLine("\n4. Collection Conversion:");
            var orderDict = orders
                .Join(people, o => o.PersonId, p => p.Id, (o, p) => new { p.Name, o })
                .GroupBy(x => x.Name)
                .ToDictionary(g => g.Key, g => g.Select(x => x.o).ToList());

            foreach (var kv in orderDict)
            {
                Console.WriteLine($"{kv.Key} has {kv.Value.Count} orders");
            }

            Console.WriteLine("\n===== END =====");
            Console.ReadLine();
        }
    }
}