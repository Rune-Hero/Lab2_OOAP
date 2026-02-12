using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Lab2
{
    public interface IGiftSetBuilder
    {
        void Reset();
        void AddCandies(double weight);
        void AddChocolate(double weight);
        void AddWaffles(double weight);
        void AddDragee(double weight);


        void SetPrices(double CandiesPrice, double ChocolatePrice, double WafflesPrice, double DrageePrice);

        GiftSet GetResult();

    }
}
