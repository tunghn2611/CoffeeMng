namespace QuanLiCoffeeShop.DTOs
{
    public class IngredientStatDTO
    {
        public int IngId { get; set; }
        public string IngName { get; set; }
        public string Unit { get; set; }
        public double TotalUsed { get; set; }  // Tổng lượng đã dùng trong kỳ
    }
}
