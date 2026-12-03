using ProductClientHub.API.Infraestructure;
using ProductClientHub.Exceptions.ExceptionsBase;

namespace ProductClientHub.API.UseCases.Products.Delete
{
    public class DeleteProductUseCase
    {
        public void Execute(Guid id)
        {
            using var dbContext = new ProductClientHubDbContext();

            var entity = dbContext.Products.FirstOrDefault(client => client.Id == id);
            if (entity is null)
                throw new NotFoundException("Produto não encontrado.");

            dbContext.Products.Remove(entity);

            dbContext.SaveChanges();
        }
    }
}
