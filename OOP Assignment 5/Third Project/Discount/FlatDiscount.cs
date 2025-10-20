using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP_Assignment_5.Third_Project
{
    internal class FlatDiscount : Discount
    {
        public decimal FlatAmount { get; set; }

        public FlatDiscount(decimal amount) : base($"Flat Discount : ({amount})")
        {
            FlatAmount = amount;
        }

        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return FlatAmount * Math.Min(quantity, 1);
        }
    }
}
