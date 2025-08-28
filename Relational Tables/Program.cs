using Relational_Tables.Context;
using Relational_Tables.Entities;

StoreDbContext context = new StoreDbContext();


//Category category = new Category()
//{
//    Name = "Un memulatlari"
//};
//Category category2 = new Category()
//{
//    Name = "Temizlik vasiteleri"
//};
//Category category3 = new Category()
//{
//    Name = "Icki"
//};
//Category category4 = new Category()
//{
//    Name = "Et mehsullari"
//};

//context.Categories.Add(category);
//context.Categories.Add(category2);
//context.Categories.Add(category3);
//context.Categories.Add(category4);
Product product = new Product()
{
    Name = "Corek",
    Price = 0.55M,
    Description = "Bugda Corek",
    CategoryId = 1
};
Product product2 = new Product()
{
    Name = "Coca-Cola",
    Price = 1,
    Description = "Coca-Cola 0.5l",
    CategoryId = 3
};
Product product3 = new Product()
{
    Name = "Clear",
    Price = 6,
    Description = "Sac sampunu",
    CategoryId = 2
};
Product product4 = new Product()
{
    Name = "Farel",
    Price = 16,
    Description = "Baliq iylenmis",
    CategoryId = 4
};

//context.Products.Add(product);
//context.Products.Add(product2);
//context.Products.Add(product3);
//context.Products.Add(product4);


ProductDetail productDetail = new ProductDetail()
{
    ProductId = 1,
    Manufacturer = "Bine Zavod",
    Quantity = 100,
};
ProductDetail productDetail2 = new ProductDetail()
{
    ProductId = 2,
    Manufacturer = "Coco-Cola",
    Quantity = 73,
};
ProductDetail productDetail3 = new ProductDetail()
{
    ProductId = 3,
    Manufacturer = "Ronaldo zavod",
    Quantity = 7,
};
ProductDetail productDetail4 = new ProductDetail()
{
    ProductId = 4,
    Manufacturer = "Cay",
    Quantity = 5,
};
//context.ProductDetails.Add(productDetail);
//context.ProductDetails.Add(productDetail2);
//context.ProductDetails.Add(productDetail3);
//context.ProductDetails.Add(productDetail4);

Order order = new Order()
{
    Products = new List<Product>() { product, product2 }
};
Order order2 = new Order()
{
    Products = new List<Product>() { product3, product4 }
};


context.Orders.Add(order);
context.Orders.Add(order2);
context.SaveChanges();

