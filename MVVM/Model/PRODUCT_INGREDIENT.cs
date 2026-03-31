namespace QuanLiCoffeeShop.MVVM.Model
{
    public partial class PRODUCT_INGREDIENT
    {
        public int PRO_ID { get; set; }
        public int ING_ID { get; set; }
        public double QUANTITY { get; set; }

        public virtual PRODUCT PRODUCT { get; set; }
        public virtual INGREDIENT INGREDIENT { get; set; }
    }
}
