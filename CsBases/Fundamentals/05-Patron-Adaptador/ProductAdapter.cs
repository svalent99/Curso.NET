using System;
using CsBases.Fundamentals;

namespace CsBases.Fundamentals._05_Patron_Adaptador;

public class ProductAdapter
{
    public static ProductDTO ToDto(Product product)
    {
        return new ProductDTO
        {
            Name = product.Name ?? "sin nombre",
            Price = product.Price,
            Code = $"P-{product.Id}-{product.UniqueCode.ToString().Substring(0, 8)}"
        };
    }
}
