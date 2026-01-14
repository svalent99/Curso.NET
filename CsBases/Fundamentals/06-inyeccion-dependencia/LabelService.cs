using System;

namespace CsBases.Fundamentals._06_inyeccion_dependencia;

public class LabelService:ILabelService
{
public string GenerateLabel(Product product)
    {
        return $"{product.Name} - Precio: {product.Price} - Codigo {product.GetType().Name}-{product.GetHashCode()}";
    }
}
 