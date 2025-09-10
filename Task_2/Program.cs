using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;
using static Task_2.ListGenerators;
namespace Task_2
{
    internal class Program
    {
        static void Main()
        {
            #region LINQ - Restriction Operators
            //Find all products that are out of stock.
            //var OutOfStock =ListGenerators.ProductList.Where(p=> p.UnitsInStock == 0);
            //foreach (var item in OutOfStock)
            //{
            //    Console.WriteLine(item);
            //}

            //var InStockMoreThan3 = ListGenerators.ProductList.Where(p=> (p.UnitsInStock >0 && p.UnitPrice > 3 ));

            //foreach (var item in InStockMoreThan3)
            //{
            //    Console.WriteLine(item);
            //}

            //string[] arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };


            //var nums = arr.Select((name, index) => new { Name = name, Value = index })
            //.Where(d => d.Name.Length < d.Value);
            //foreach (var item in nums)
            //{
            //    Console.WriteLine(item);

            //}
            #endregion

            #region LINQ - Element Operators
            //var firstProduct = ListGenerators.ProductList.First();
            //Console.WriteLine(firstProduct);

            //var firstOutOfStock = ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(firstOutOfStock?.ProductName??"NULL");

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var num = Arr.Where(n=>n>0).Skip(1).FirstOrDefault();
            //Console.WriteLine(num);
            #endregion


            #region LINQ - Aggregate Operators
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var num = Arr.Count(n => n % 2 != 0);

            //    Console.WriteLine(num);

            //var list = ListGenerators.CustomerList;

            //var res = list.Select(c=> new
            //{
            //   CustomerName = c.Name,
            //    Orders = c.Orders.Count()
            //});

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}



            //var cat = ListGenerators.ProductList;

            //var res = cat.GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Catogray = g.Key,
            //        CountOfProducts = g.Count(),
            //        Stock = g.Sum(p => p.UnitsInStock)
            //    });

            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var num = Arr.Sum();
            //Console.WriteLine(num);
            #endregion

            #region LINQ - Ordering Operators
            //var list = ProductList.OrderBy(p=>p.ProductName);
            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var res = Arr.OrderBy(S => S.ToUpper());
            //foreach (var item in res)
            //{
            //    Console.WriteLine(item);
            //}

            //var list = ProductList.OrderByDescending (p => p.UnitsInStock);
            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr
            //    .OrderBy(word => word.Length)     
            //    .ThenBy(word => word);            

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}

            //5.Sort first by word length and then by a case -insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(a => a.Length).ThenBy(a => a.ToLower());

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}
            //var list = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = Arr.OrderBy(a => a.Length).ThenBy(a => a.ToLower());

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}

            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight","nine" };

            //var result = Arr.Where(a => a[1] == 'i');
            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}

            #endregion

            #region LINQ – Transformation Operators
            //var list = ProductList.Select(p=>p.ProductName);
            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };

            //var upperLowerWords = words.Select(w => new
            //{
            //    Upper = w.ToUpper(),
            //    Lower = w.ToLower()
            //});

            //foreach (var item in upperLowerWords)
            //{
            //    Console.WriteLine(item);
            //}



            //var result = ProductList.Select(p => new{p.ProductID,p.ProductName,Price=p.UnitPrice});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"ID: {item.ProductID}, Name: {item.ProductName}, Price: {item.Price}");
            //}



            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((num, Index)=>new { Num = num, Inplace=(num == Index) });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var pairs = numbersA
            //    .SelectMany(a => numbersB,
            //                (a, b) => new { A = a, B = b })
            //    .Where(pair => pair.A < pair.B);

            //Console.WriteLine("Pairs where a < b:");
            //foreach (var pair in pairs)
            //{
            //    Console.WriteLine($"{pair.A} is less than {pair.B}");
            //}
            ////6.Select all orders where the order total is less than 500.00.

            //var list = CustomerList.SelectMany(c => c.Orders, (c, o) => new { CustomerName = c.Name, OrderID = o.Id, Total = o.Total })
            //    .Where(co => co.Total < 500.00);

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}


            //7.Select all orders where the order was made in 1998 or later.

            //var list = CustomerList.SelectMany(c => c.Orders, (c, o) => new { CustomerName = c.Name, OrderID = o.Id, Date = o.OrderDate })
            //    .Where(c => c.Date.Year == 1998);

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion


            #region LINQ – Transformation Operators
            //1.Uses Count to get the number of odd numbers in the array.
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count(n => n % 2 != 0);

            //Console.WriteLine(result);


            //var list = CustomerList.Select(c=>new
            //{
            //    CustomerName = c.Name,
            //    OrderCount = c.Orders.Count()
            //});


            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}


            //var result = ProductList.Select(p => new
            //{
            //    p.Category,
            //    Stock = p.UnitsInStock
            //})
            //    .GroupBy(p => p.Category)
            //    .Select(g => new
            //    {
            //        Category = g.Key,
            //        TotalUnitsInStock = g.Sum(p => p.Stock)
            //    });
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            //var result = Arr.Sum();

            //Console.WriteLine(result);



            //var list = ProductList.GroupBy(p => p.Category).Select(g => g.OrderByDescending(p => p.UnitPrice).Last());

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //var list = ProductList.GroupBy(p => p.Category).Select(g => new 
            //{
            //    Category = g.Key,
            //    Count = g.Count()
            //});

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}


            //var list = ProductList.GroupBy(p=>p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    MaxPrice = g.Max(p => p.UnitPrice)
            //});

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}

            //14.Get the average price of each category's products.

            //var list = ProductList.GroupBy(p => p.Category).Select(g => new
            //{
            //    Category = g.Key,
            //    AveragePrice = g.Average(p => p.UnitPrice)
            //});

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}


            //var list = ProductList.OrderBy(p=>p.ProductName);

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}



            //var first3Orders = CustomerList.Where(c => c.City == "Washington").SelectMany(c => c.Orders).Take(3);

            //foreach (var item in first3Orders)
            //{
            //    Console.WriteLine(item);
            //}


            //var skip2Orders = CustomerList.Where(c => c.City == "Washington").SelectMany(c => c.Orders).Skip(2);

            //foreach (var item in skip2Orders)
            //{
            //    Console.WriteLine(item);
            //}


            //        var categoriesWithOutOfStock = ProductList.GroupBy(p => p.Category).Where(g => g.Any(p => p.UnitsInStock == 0)) 
            //.Select(g => new
            //{
            //    Category = g.Key,
            //    Products = g.ToList()
            //});

            //        foreach (var cat in categoriesWithOutOfStock)
            //        {
            //            Console.WriteLine($"Category: {cat.Category}");
            //            foreach (var product in cat.Products)
            //            {
            //                Console.WriteLine($"   {product.ProductName} - {product.UnitsInStock} in stock");
            //            }
            //        }


    //        var categoriesAllInStock = ProductList
    //.GroupBy(p => p.Category)
    //.Where(g => g.All(p => p.UnitsInStock > 0)) 
    //.Select(g => new
    //{
    //    Category = g.Key,
    //    Products = g.ToList()
    //});

    //        foreach (var cat in categoriesAllInStock)
    //        {
    //            Console.WriteLine($"Category: {cat.Category}");
    //            foreach (var product in cat.Products)
    //            {
    //                Console.WriteLine($"   {product.ProductName} - {product.UnitsInStock} in stock");
    //            }
    //        }


            #endregion


        }
    }
}
