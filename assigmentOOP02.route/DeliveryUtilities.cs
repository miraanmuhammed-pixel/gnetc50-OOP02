namespace assigmentOOP02.route;


    public static class DeliveryUtilities
    {
        public static void PrintSeparator()
        {
            Console.WriteLine("=========================================");
        }

        public static void PrintSystemTitle(string title = "Delivery Center")
        {
            PrintSeparator();
            Console.WriteLine(title);
            PrintSeparator();
        }
    }
