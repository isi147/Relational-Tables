namespace Relational_Tables.Entities
{
    public class Product
    {
        public int Id { get; set; } //Primary key,Principle Key
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }  //Foreign key



        public Category Category { get; set; }  //Navigation property
        public ProductDetail ProductDetail { get; set; }  //Navigation property
        public List<Order> Orders { get; set; } //Navigation property
    }
}
