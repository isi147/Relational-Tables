namespace Relational_Tables.Entities
{
    public class Order
    {
        public int Id { get; set; }
        public decimal TotalPrice { get; set; }
        public int ProductId { get; set; }  //Foreign key

        public List<Product> Products { get; set; }


    }
}
