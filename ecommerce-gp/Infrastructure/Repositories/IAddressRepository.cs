using EcommerceGP.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EcommerceGP.Infrastructure.Repositories
{
    public interface IAddressRepository
    {
        Task<Address?> GetByIdAsync(Guid id);
        Task<IEnumerable<Address>> GetByUserIdAsync(Guid userId);
        Task<Address> CreateAsync(Address address);
        Task<Address> UpdateAsync(Address address);
        Task DeleteAsync(Guid id);
    }
}