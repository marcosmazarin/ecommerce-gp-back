using System;
using System.Collections.Generic;

namespace EcommerceGP.Application.DTOs
{
    public class ProductSpecificationDto
    {
        public string Label { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
    }

    public class ProductDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Image { get; set; } = string.Empty;
        public List<string> Images { get; set; } = new List<string>();
        public string Category { get; set; } = string.Empty;
        public double Rating { get; set; }
        public int Reviews { get; set; }
        public bool InStock { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Brand { get; set; } = string.Empty;
        public string Sku { get; set; } = string.Empty;
        public List<ProductSpecificationDto> Specifications { get; set; } = new List<ProductSpecificationDto>();
        public List<string> Compatibility { get; set; } = new List<string>();
    }
}