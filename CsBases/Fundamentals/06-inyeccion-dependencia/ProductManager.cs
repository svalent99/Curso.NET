using System;

namespace CsBases.Fundamentals._06_inyeccion_dependencia;

public class ProductManager
{
    private readonly ILabelService labelService;
     public ProductManager(ILabelService labelService)
    {
        this.labelService = labelService;
    }
}

