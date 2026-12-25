using System;

namespace Csharp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // ---------- Q01 ----------
            {
                Console.WriteLine("--- Q01 ---");
                double[] prices = { 25.5, 40.0, 33.75 };
                Console.WriteLine(prices[1]); // 40
            }

            // ---------- Q02 ----------
            {
                Console.WriteLine("--- Q02 ---");
                int[,] shelfCopies =
                {
                    { 3, 5 },
                    { 1, 4 }
                };
                Console.WriteLine(shelfCopies[1, 0]); // 1
            }

            // ---------- Q03 ----------
            {
                Console.WriteLine("--- Q03 ---");
                PrintWelcomeMessage();
            }

            // ---------- Q04 ----------
            {
                Console.WriteLine("--- Q04 ---");
                PrintBookTitle("Clean Code");
            }

            // ---------- Q05 ----------
            {
                Console.WriteLine("--- Q05 ---");
                int pages = 400;
                AddBonusPages(pages);
                Console.WriteLine(pages);
                // Expected: 400. int is a value type, so the method receives a COPY.
                // Changing the copy does not affect the original variable.
            }

            // ---------- Q06 ----------
            {
                Console.WriteLine("--- Q06 ---");
                double[] prices = { 25.5, 40.0 };
                ApplyDiscount(prices);
                Console.WriteLine(prices[0]);
                // Expected: 20.5. Arrays are reference types, so the method receives a copy
                // of the REFERENCE, which still points to the same array in memory.
            }

            // ---------- Q07 ----------
            {
                Console.WriteLine("--- Q07 ---");
                int pages = 400;
                AddBonusPagesByRef(ref pages);
                Console.WriteLine(pages);
                // Expected: 450. With ref, the method works on the original variable itself,
                // not a copy (unlike Q05, which printed 400).
            }

            // ---------- Q08 ----------
            {
                Console.WriteLine("--- Q08 ---");
                double[] prices = { 25.5, 40.0 };
                ReplaceArray(ref prices);
                Console.WriteLine(prices.Length);
                // Expected: 3. ref lets the method make the caller's variable point to a new array.
            }

            // ---------- Q09 ----------
            {
                Console.WriteLine("--- Q09 ---");
                if (TryGetPrice("Clean Code", out double price))
                {
                    Console.WriteLine(price); // 25.5
                }

                if (!TryGetPrice("Unknown Book", out double missingPrice))
                {
                    Console.WriteLine($"Not found, price = {missingPrice}"); // 0
                }
            }

            // ---------- Q10 ----------
            {
                Console.WriteLine("--- Q10 ---");
                PrintBookInfo("Clean Code");        // uses the default pages = 300
                PrintBookInfo("Clean Code", 464);   // overrides the default
            }

            // ---------- Q11 ----------
            {
                Console.WriteLine("--- Q11 ---");
                PrintBookInfo(pages: 464, title: "Clean Code"); // named arguments, any order
            }

            // ---------- Q12 ----------
            {
                Console.WriteLine("--- Q12 ---");
                PrintAllTitles("Clean Code", "The Pragmatic Programmer", "Refactoring");
            }
        }

        // Q03
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        // Q04
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        // Q05
        static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        // Q06
        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        // Q07
        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        // Q08
        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        // Q09
        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }

            price = 0;
            return false;
        }

        // Q10
        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Title: {title}, Pages: {pages}");
        }

        // Q12
        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
    }
}