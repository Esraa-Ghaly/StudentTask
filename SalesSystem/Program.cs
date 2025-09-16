using SalesSystem.Data;

namespace SalesSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new SalesSystemContext();

            PrintCustomersWithMultipleOrders(context);
            PrintOrderedProducts(context);
        }

        static void PrintCustomersWithMultipleOrders(SalesSystemContext context)
        {
            var customers = context.Customers
                .Where(c => c.Orders.Count > 1)
                .ToList();
        }

        static void PrintOrderedProducts(SalesSystemContext context)
        {
            var products = context.Orders
                .SelectMany(o => o.OrderItems)
                .Select(oi => oi.Product)
                .Distinct()
                .ToList();

        }
    }
}