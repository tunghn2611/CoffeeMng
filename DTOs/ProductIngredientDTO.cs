namespace QuanLiCoffeeShop.DTOs
{
    public class ProductIngredientDTO
    {
        public int ProId { get; set; }
        public string ProductName { get; set; }
        public int IngId { get; set; }
        public string IngName { get; set; }
        public string Unit { get; set; }
        public double Quantity { get; set; }  // Lượng dùng cho 1 ly
    }
}
