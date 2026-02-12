using Lab2;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        Console.WriteLine("=== Система пакування подарункових наборів ===\n");
        Console.WriteLine("Введіть ціни за кілограм (грн):");

        Console.Write("Льодяники: ");
        double candiesPrice = double.Parse(Console.ReadLine());

        Console.Write("Шоколадні цукерки: ");
        double chocolatePrice = double.Parse(Console.ReadLine());

        Console.Write("Вафлі: ");
        double wafflesPrice = double.Parse(Console.ReadLine());

        Console.Write("Драже: ");
        double drageePrice = double.Parse(Console.ReadLine());

        GiftSetDirector director = new GiftSetDirector();

        while (true)
        {
            Console.WriteLine("\n=== Оберіть тип набору для пакування ===");
            Console.WriteLine("1 - Економічний 'Ласунка'");
            Console.WriteLine("2 - Стандартний 'Наминайко'");
            Console.WriteLine("3 - Екстра 'Пан Коцький'");
            Console.WriteLine("0 - Вихід");
            Console.Write("\nВаш вибір: ");

            string choice = Console.ReadLine();

            if (choice == "0")
            {
                Console.WriteLine("Завершення роботи системи.");
                break;
            }

            IGiftSetBuilder builder;
            GiftSet giftSet;

            switch (choice)
            {
                case "1":
                    builder = new EconomyGiftSetBuilder();
                    director.ConstructEconomyGiftSet(builder, candiesPrice,
                                                chocolatePrice, wafflesPrice, drageePrice);
                    giftSet = builder.GetResult();
                    DisplayInfo.ShowGiftSetInfo(giftSet);
                    break;

                case "2":
                    builder = new StandardGiftSetBuilder();
                    director.ConstructStandardGiftSet(builder, candiesPrice,
                                                 chocolatePrice, wafflesPrice, drageePrice);
                    giftSet = builder.GetResult();
                    DisplayInfo.ShowGiftSetInfo(giftSet);
                    break;

                case "3":
                    builder = new ExtraGiftSetBuilder();
                    director.ConstructExtraGiftSet(builder, candiesPrice,
                                                chocolatePrice, wafflesPrice, drageePrice);
                    giftSet = builder.GetResult();
                    DisplayInfo.ShowGiftSetInfo(giftSet);
                    break;

                default:
                    Console.WriteLine("Невірний вибір. Спробуйте ще раз.");
                    break;
            }
        }
    }
}
