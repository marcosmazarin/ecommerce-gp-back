using EcommerceGP.Domain.Entities;
using Supabase;

namespace EcommerceGP.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        private readonly Client _supabaseClient;

        public ProductRepository(Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            var result = await _supabaseClient.From<Product>().Where(p => p.Id == id).Get();
            return result.Models.Count > 0 ? result.Models[0] : null;
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            var result = await _supabaseClient.From<Product>().Get();
            return result.Models;
        }

        public async Task<Product> CreateAsync(Product product)
        {
            var response = await _supabaseClient.From<Product>().Insert(product);
            return response.Models[0];
        }

        public async Task<Product> UpdateAsync(Product product)
        {
            var response = await _supabaseClient.From<Product>().Update(product);
            return response.Models[0];
        }

        public async Task DeleteAsync(Guid id)
        {
            await _supabaseClient.From<Product>().Where(p => p.Id == id).Delete();
        }
    }
}