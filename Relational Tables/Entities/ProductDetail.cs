namespace Relational_Tables.Entities
{
    public class ProductDetail
    {
        public int Id { get; set; }
        public string Manufacturer { get; set; }
        public int Quantity { get; set; }
        public int ProductId { get; set; }  //Foreign key
        public Product Product { get; set; }  //Navigation property

    }
}
