using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class StandardGiftSetBuilder : IGiftSetBuilder
    {
        private GiftSet giftSet;

        public void Reset()
        {
            giftSet = new GiftSet();
            giftSet.Name = "Наминайко";
        }

        public void AddCandies(double weight)
        {
            giftSet.CandiesWeight = weight;
        }

        public void AddChocolate(double weight)
        {
            giftSet.ChocolateWeight = weight;
        }

        public void AddWaffles(double weight)
        {
            giftSet.WafflesWeight = weight;
        }

        public void AddDragee(double weight)
        {
            giftSet.DrageeWeight = weight;
        }

        public void SetPrices(double CandiesPrice, 
            double ChocolatePrice, 
            double WafflesPrice, 
            double DrageePrice)
        {
            giftSet.CandiesPrice = CandiesPrice;
            giftSet.ChocolatePrice = ChocolatePrice;
            giftSet.WafflesPrice = WafflesPrice;
            giftSet.DrageePrice = DrageePrice;
        }

        public GiftSet GetResult()
        {
            return giftSet;
        }
    }
}
