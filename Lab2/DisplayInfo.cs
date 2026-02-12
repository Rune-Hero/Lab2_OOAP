using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class DisplayInfo
    {
        public static void ShowGiftSetInfo(GiftSet giftSet)
        {
            Console.WriteLine($"\n{'=',50}");
            Console.WriteLine($"Подарунковий набір: {giftSet.Name}");
            Console.WriteLine($"{'=',50}");

            double totalWeight = giftSet.CandiesWeight + giftSet.ChocolateWeight +
                               giftSet.WafflesWeight + giftSet.DrageeWeight;

            Console.WriteLine($"\nСклад набору (загальна вага: {totalWeight:F2} кг):");
            Console.WriteLine($" Льодяники:          {giftSet.CandiesWeight:F2} кг × {giftSet.CandiesPrice:F2} грн/кг = {giftSet.CandiesWeight * giftSet.CandiesPrice:F2} грн");
            Console.WriteLine($" Шоколадні цукерки:  {giftSet.ChocolateWeight:F2} кг × {giftSet.ChocolatePrice:F2} грн/кг = {giftSet.ChocolateWeight * giftSet.ChocolatePrice:F2} грн");
            Console.WriteLine($" Вафлі:              {giftSet.WafflesWeight:F2} кг × {giftSet.WafflesPrice:F2} грн/кг = {giftSet.WafflesWeight * giftSet.WafflesPrice:F2} грн");
            Console.WriteLine($" Драже:              {giftSet.DrageeWeight:F2} кг × {giftSet.DrageePrice:F2} грн/кг = {giftSet.DrageeWeight * giftSet.DrageePrice:F2} грн");

            double totalPrice = (giftSet.CandiesWeight * giftSet.CandiesPrice) +
                              (giftSet.ChocolateWeight * giftSet.ChocolatePrice) +
                              (giftSet.WafflesWeight * giftSet.WafflesPrice) +
                              (giftSet.DrageeWeight * giftSet.DrageePrice);

            Console.WriteLine($"\nЗагальна вартість набору: {totalPrice:F2} грн");
            Console.WriteLine($"{'=',50}\n");
        }
    }
}
