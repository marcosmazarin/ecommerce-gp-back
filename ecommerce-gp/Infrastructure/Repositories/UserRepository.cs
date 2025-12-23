using EcommerceGP.Domain.Entities;
using System;
using System.Threading.Tasks;
using Supabase;

namespace EcommerceGP.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly Client _supabaseClient;

        public UserRepository(Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<User?> GetByIdAsync(Guid id)
        {
            var result = await _supabaseClient.From<User>().Where(u => u.Id == id).Get();
            return result.Models.Count > 0 ? result.Models[0] : null;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            var result = await _supabaseClient.From<User>().Where(u => u.Email == email).Get();
            return result.Models.Count > 0 ? result.Models[0] : null;
        }

        public async Task<User> CreateAsync(User user)
        {
            var response = await _supabaseClient.From<User>().Insert(user);
            return response.Models[0];
        }
    }
}