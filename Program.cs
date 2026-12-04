namespace Assignment_4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question 1

            double[] prices = { 25.5, 40.0, 33.75 };

            Console.WriteLine(prices[1]);

            #endregion

            #region Question 2

            int[,] shelfCopies = { { 3, 5 }, { 1, 4 } };

            Console.WriteLine(shelfCopies[1, 0]);

            #endregion

            #region Question 3

            PrintWelcomeMessage();

            #endregion

            #region Question 4

            PrintBookTitle("Clean Code");

            #endregion


            #region Question 5

            int pages = 400;

            AddBonusPages(pages);

            // it print 400 instead of 450 ,because this is called Pass by Value and Original variable not modified.

            #endregion

            #region Question 6

            double[] Prices = { 25.5, 40.0 };

            ApplyDiscount(Prices);

            Console.WriteLine(Prices[0]);

            // it print 20.5 instead of 25.5 ,because this is called Pass by Reference.
            #endregion

            #region  Question 7

            int Pages = 400;

            AddBonusPagesByRef(ref Pages);

            Console.WriteLine(Pages);

            // it print 450 instead of 400 ,because this is called Pass by Reference and Original variable modified.
            #endregion

            #region  Question 8

            double[] prices_2 = { 25.5, 40.0 };

            ReplaceArray(ref prices_2);

            Console.WriteLine(prices_2.Length);

            #endregion

            #region  Question 9

            if (TryGetPrice("Clean Code", out double price))
            {
                Console.WriteLine(price);
            }

            #endregion

            #region Question 10

            // Call with only title
            PrintBookInfo_2("Clean Code");

            // Call with title and pages
            PrintBookInfo_2("C# in Depth", 450);

            #endregion

            #region Question 11

            PrintBookInfo_2(pages: 450, title: "Clean Code");

            #endregion

            #region Question 12

            PrintAllTitles("Clean Code", "C# in Depth", "The Pragmatic Programmer");

            #endregion
        }

        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }

        static void AddBonusPages(int pages)
        {
            pages += 50;
        }

        static void ApplyDiscount(double[] prices)
        {
            prices[0] -= 5;
        }

        static void AddBonusPagesByRef(ref int pages)
        {
            pages += 50;
        }

        static void ReplaceArray(ref double[] prices)
        {
            prices = new double[] { 10.0, 12.5, 15.0 };
        }

        static bool TryGetPrice(string title, out double price)
        {
            if (title == "Clean Code")
            {
                price = 25.5;
                return true;
            }
            else
            {
                price = 0;
                return false;
            }
        }


        static void PrintBookInfo(string title, int pages = 300)
        {
            Console.WriteLine($"Book Title: {title}, Pages: {pages}");
        }


        static void PrintBookInfo_2(string title, int pages = 300)
        {
            Console.WriteLine($"Book Title: {title}, Pages: {pages}");
        }


        static void PrintAllTitles(params string[] titles)
        {
            foreach (string title in titles)
            {
                Console.WriteLine(title);
            }
        }
    }
}
