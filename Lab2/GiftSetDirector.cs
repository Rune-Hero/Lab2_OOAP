using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public class GiftSetDirector
    {
        public void ConstructEconomyGiftSet(IGiftSetBuilder builder,
                                   double candiesPrice, double chocolatePrice,
                                   double wafflesPrice, double drageePrice)
        {
            builder.Reset();
            builder.SetPrices(candiesPrice, chocolatePrice, wafflesPrice, drageePrice);

            builder.AddCandies(0.3);
            builder.AddChocolate(0.1);
            builder.AddWaffles(0.4);
            builder.AddDragee(0.2);
        }

        public void ConstructStandardGiftSet(IGiftSetBuilder builder,
                                   double candiesPrice, double chocolatePrice,
                                   double wafflesPrice, double drageePrice)
        {
            builder.Reset();
            builder.SetPrices(candiesPrice, chocolatePrice, wafflesPrice, drageePrice);

            builder.AddCandies(0.25);
            builder.AddChocolate(0.3);
            builder.AddWaffles(0.25);
            builder.AddDragee(0.25);
        }

        public void ConstructExtraGiftSet(IGiftSetBuilder builder,
                                   double candiesPrice, double chocolatePrice,
                                   double wafflesPrice, double drageePrice)
        {
            builder.Reset();
            builder.SetPrices(candiesPrice, chocolatePrice, wafflesPrice, drageePrice);

            builder.AddCandies(0.15);
            builder.AddChocolate(0.5);
            builder.AddWaffles(0.1);
            builder.AddDragee(0.25);
        }
    }
}
