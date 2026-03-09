using ProductMaintenance.Models.Datalayer;
namespace ProductMaintenance
{
    public class MMABooksDataAccess
    {
        public Product? GetProductByCode(string productCode)
        {
            using var context = new MMABooksContext();
            return context.Products.Find(productCode);
        }
        public void AddProduct(Product product)
        {
            using var context = new MMABooksContext();
            context.Products.Add(product);
            context.SaveChanges();
        }
        public void UpdateProduct(Product product)
        {
            using var context = new MMABooksContext();
            context.Products.Update(product);
            context.SaveChanges();
        }
        public void DeleteProduct(Product product)
        {
            using var context = new MMABooksContext();
            context.Products.Remove(product);
            context.SaveChanges();
        }
    }























}

