using EcommerceGP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Supabase;

namespace EcommerceGP.Infrastructure.Repositories
{
    public class AddressRepository : IAddressRepository
    {
        private readonly Client _supabaseClient;

        public AddressRepository(Client supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        public async Task<Address?> GetByIdAsync(Guid id)
        {
            var result = await _supabaseClient.From<Address>().Where(a => a.Id == id).Get();
            return result.Models.Count > 0 ? result.Models[0] : null;
        }

        public async Task<IEnumerable<Address>> GetByUserIdAsync(Guid userId)
        {
            var result = await _supabaseClient.From<Address>().Where(a => a.UserId == userId).Get();
            return result.Models;
        }

        public async Task<Address> CreateAsync(Address address)
        {
            var response = await _supabaseClient.From<Address>().Insert(address);
            return response.Models[0];
        }

        public async Task<Address> UpdateAsync(Address address)
        {
            var response = await _supabaseClient.From<Address>().Update(address);
            return response.Models[0];
        }

        public async Task DeleteAsync(Guid id)
        {
            await _supabaseClient.From<Address>().Where(a => a.Id == id).Delete();
        }
    }
}