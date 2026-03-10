namespace InventorySystem.Models
{
    public class Product
    {
        public string ProductCode { get; set; }
        public string ProductName { get; set; }
        public int Quantity { get; set; }
        public int Price { get; set; }

        public string StockStatus
        {
            get
            {
                if (Quantity <= 10)
                    return "Low Stock";
                else
                    return "In Stock";
            }
        }
    }
}