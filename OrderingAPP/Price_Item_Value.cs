using System;

namespace OrderingAPP
{
    public class Price_Item_Value
    {
        private string itemname;
        private double price;
        private double discount_amount;

        public void SetPriceItem(string item_name, string item_price)
        {
            itemname = item_name;
            price = Convert.ToDouble(item_price);
        }

        public string GetItemName()
        {
            return itemname;
        }

        public double GetPrice()
        {
            return price;
        }

        public void SetDiscount(string discount_amt)
        {
            discount_amount = Convert.ToDouble(discount_amt);
        }

        public double GetDiscount()
        {
            return discount_amount;
        }
    }
}