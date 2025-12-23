using System;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace EcommerceGP.Domain.Entities
{
    [Table("user")]
    public class User : BaseModel
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("email")]
        public string Email { get; set; } = string.Empty;

        [Column("phone")]
        public string Phone { get; set; } = string.Empty;

        [Column("cpf")]
        public string Cpf { get; set; } = string.Empty;

        [Column("password_hash")]
        public string PasswordHash { get; set; } = string.Empty;
    }
}