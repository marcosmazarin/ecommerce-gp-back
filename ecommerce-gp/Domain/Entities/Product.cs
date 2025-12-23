using System;
using System.Collections.Generic;
using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace EcommerceGP.Domain.Entities
{
    [Table("product")]
    public class Product : BaseModel
    {
        [Column("id")]
        public Guid Id { get; set; }

        [Column("name")]
        public string Name { get; set; } = string.Empty;

        [Column("price")]
        public decimal Price { get; set; }

        [Column("image")]
        public string Image { get; set; } = string.Empty;

        [Column("images")]
        public List<string> Images { get; set; } = new List<string>();

        [Column("category")]
        public string Category { get; set; } = string.Empty;

        [Column("rating")]
        public double Rating { get; set; }

        [Column("reviews")]
        public int Reviews { get; set; }

        [Column("in_stock")]
        public bool InStock { get; set; }

        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [Column("brand")]
        public string Brand { get; set; } = string.Empty;

        [Column("sku")]
        public string Sku { get; set; } = string.Empty;

        [Column("specifications")]
        public List<ProductSpecification> Specifications { get; set; } = new List<ProductSpecification>();

        [Column("compatibility")]
        public List<string> Compatibility { get; set; } = new List<string>();
    }

    public class ProductSpecification
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }
}
