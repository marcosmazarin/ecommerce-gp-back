using System;
using System.Text.Json.Serialization;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace EcommerceGP.Domain.Entities
{
    [Table("address")]
    public class Address : BaseModel
    {
        [PrimaryKey("id")]                
        public Guid Id { get; set; }

        [Column("user_id")]
        public Guid UserId { get; set; }

        [Column("zip_code")]
        public string ZipCode { get; set; } = string.Empty;

        [Column("street")]
        public string Street { get; set; } = string.Empty;

        [Column("number")]
        public string Number { get; set; } = string.Empty;

        [Column("complement")]
        public string Complement { get; set; } = string.Empty;

        [Column("neighborhood")]
        public string Neighborhood { get; set; } = string.Empty;

        [Column("city")]
        public string City { get; set; } = string.Empty;

        [Column("state")]
        public string State { get; set; } = string.Empty;

        [Column("created_at")]
        public DateTime CreatedAt { get; set; }

        [Column("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}