using Microsoft.EntityFrameworkCore;
using ProductClientHub.API.Infraestructure;
using ProductClientHub.Communication.Responses;

namespace ProductClientHub.API.UseCases.Clients.GetById
{
    public class GetClientByIdUseCase
    {
        public ResponseClientJson Execute(Guid id)
        {
            using var dbContext = new ProductClientHubDbContext();

            var entity = dbContext.Clients.Include(client => client.Products).FirstOrDefault(client => client.Id == id);
            if (entity is null)
                throw new DirectoryNotFoundException("Cliente não encontrado.");

            return new ResponseClientJson
            {
                Id = entity.Id,
                Name = entity.Name,
                Email = entity.Email,
                Products = entity.Products.Select(product => new ResponseShortProductJson
                {
                    Id = product.Id,
                    Name = product.Name,
                }).ToList()
            };
        }
    }
}
