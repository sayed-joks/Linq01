using Linq_1.Data;
using System.Xml.Linq;

namespace Linq_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var products = ListGenerator.ProductList;
            #region LINQ - Restriction Operators
            #region Q1
            //var outOfStockProducts = from p in ListGenerator.ProductList
            //                         where p.UnitsInStock == 0
            //                         select p;

            //Console.WriteLine("Products that are out of stock:");
            //foreach (var product in outOfStockProducts)
            //{
            //    Console.WriteLine($"{product.ProductName} (ID: {product.ProductID})");
            //} 
            #endregion
            #region Q2
            //var filteredProducts = from p in products
            //                       where p.UnitsInStock > 0 && p.UnitPrice > 3.00M
            //                       select p;

            //Console.WriteLine("Products in stock and cost more than 3.00 per unit:");
            //foreach (var product in filteredProducts)
            //{
            //    Console.WriteLine($"{product.ProductName} - Price: {product.UnitPrice} - Stock: {product.UnitsInStock}");
            //}
            #endregion
            #region Q3
            //string[] Arr = { "zero", "one", "two", "three", "four",
            //             "five", "six", "seven", "eight", "nine" };

            //var result = from num in Arr.Select((name, index) => new { Name = name, Value = index })
            //             where num.Name.Length < num.Value
            //             select num;

            //Console.WriteLine("Digits whose name is shorter than their value:");
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Value} -> {item.Name} (length {item.Name.Length})");
            //}
            #endregion
            #endregion
            #region LINQ - Ordering Operators
            #region Q1
            //var sortedProducts = from p in products
            //                     orderby p.ProductName
            //                     select p;

            //Console.WriteLine("Products sorted by name:");
            //foreach (var product in sortedProducts)
            //{
            //    Console.WriteLine($"{product.ProductName}");
            //}
            #endregion
            #region Q2
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = from word in Arr
            //                  orderby word.ToLower() 
            //                  select word;

            //Console.WriteLine("Case-insensitive sorted words:");
            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            #region Q3
            //var sortedProducts = from p in products
            //                     orderby p.UnitsInStock descending
            //                     select p;

            //Console.WriteLine("Products sorted by units in stock (highest to lowest):");
            //foreach (var product in sortedProducts)
            //{
            //    Console.WriteLine($"{product.ProductName} - Stock: {product.UnitsInStock}");
            //}
            #endregion
            #region Q4
            //string[] Arr = { "zero", "one", "two", "three", "four",
            //             "five", "six", "seven", "eight", "nine" };

            //var sortedDigits = from d in Arr
            //                   orderby d.Length, d
            //                   select d;

            //Console.WriteLine("Digits sorted by length then alphabetically:");
            //foreach (var digit in sortedDigits)
            //{
            //    Console.WriteLine(digit);
            //}
            #endregion
            #region Q5
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = from w in Arr
            //                  orderby w.Length, w.ToLower()
            //                  select w;

            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            #region Q6
            //var sortedProducts = from p in products
            //                     orderby p.Category, p.UnitPrice descending
            //                     select p;

            //foreach (var item in sortedProducts)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
            #region Q7
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var sortedWords = from w in Arr
            //                  orderby w.Length, w.ToLower() descending
            //                  select w;

            //foreach (var word in sortedWords)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            #region Q8
            //string[] Arr = { "zero", "one", "two", "three", "four",
            //             "five", "six", "seven", "eight", "nine" };

            //var result = (from d in Arr
            //              where d.Length > 1 && d[1] == 'i'
            //              select d).Reverse();

            //foreach (var digit in result)
            //{
            //    Console.WriteLine(digit);
            //}
            #endregion
            #endregion
            #region LINQ – Transformation Operators
            #region q1
            //var productNames = from p in products
            //                               select p.ProductName;
            //foreach (var name in productNames)
            //{
            //    Console.WriteLine(name);
            //}
            #endregion
            #region q2
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var result = from w in words
            //             select new
            //             {
            //                 Upper = w.ToUpper(),
            //                 Lower = w.ToLower()
            //             };

            //Console.WriteLine("Uppercase and Lowercase versions:");
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Upper: {item.Upper}, Lower: {item.Lower}");
            //}
            #endregion
            #region q3
            //var result = from p in products
            //             select new
            //             {
            //                 p.ProductID,
            //                 p.ProductName,
            //                 Price = p.UnitPrice, 
            //                 p.Category
            //             };

            //Console.WriteLine("Projection of products with renamed UnitPrice -> Price:");
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"ID: {item.ProductID}, Name: {item.ProductName}, Category: {item.Category}, Price: {item.Price}");
            //}
            #endregion
            #region q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((value, index) => new
            //{
            //    Number = value,
            //    InPlace = (value == index)
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.Number}: {item.InPlace}");
            //}
            #endregion
            #region q5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs =
            //    from a in numbersA
            //    from b in numbersB
            //    where a < b
            //    select new { A = a, B = b };

            //foreach (var pair in pairs)
            //{
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");
            //}
            #endregion
            #region q6
            //XDocument doc = XDocument.Load("Customers.xml");

            //var smallOrders =
            //    from cust in doc.Descendants("Customer")
            //    from order in cust.Descendants("Order")
            //    let total = (decimal)order.Element("Total")
            //    where total < 500.00m
            //    select new
            //    {
            //        CustomerID = (string)cust.Attribute("CustomerID"),
            //        OrderID = (string)order.Attribute("OrderID"),
            //        Total = total
            //    };

            //foreach (var order in smallOrders)
            //{
            //    Console.WriteLine(order);
            //}
            #endregion
            #region q7
            //XDocument doc = XDocument.Load("Customers.xml");

            //var recentOrders =
            //    from cust in doc.Descendants("Customer")
            //    from order in cust.Descendants("Order")
            //    let orderDate = (DateTime)order.Element("OrderDate")
            //    where orderDate.Year >= 1998
            //    select new
            //    {
            //        CustomerID = (string)cust.Attribute("CustomerID"),
            //        OrderID = (string)order.Attribute("OrderID"),
            //        OrderDate = orderDate
            //    };

            //foreach (var order in recentOrders)
            //{
            //    Console.WriteLine($"Customer: {order.CustomerID}, Order: {order.OrderID}, Date: {order.OrderDate:d}");
            //}
            #endregion
            #endregion
        }
    }
}
