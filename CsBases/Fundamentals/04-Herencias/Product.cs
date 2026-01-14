using System;

namespace CsBases.Fundamentals;

public class Product:Iproduct
{
public int  Id { get; set; }
public string Name { get; set; }
public decimal Price { get; set; }
public bool IsAvaible { get; set; }
public DateTime CreatedAt { get; set; }
public Guid UniqueCode { get;set;}

public Product (String name,decimal price){
    Name=name;
    Price=price;
    CreatedAt=DateTime.Now;
    UniqueCode = Guid.NewGuid();
}
public void ApplyDiscount(decimal percentage)
    {
       var discountAmount = Price * (percentage / 100);
       Price -= discountAmount;
 
    }
    public virtual string GetDescription()
    {
        return $"{Name}-{Price:C}";
    }

}
class ServiceProduct:Product
{
    public int DurationInDays{get;set;}
public ServiceProduct (String name, decimal price, int duration): base (name,price)
{
    
}
    public override string GetDescription()
    {
        return $"{base.GetDescription()}-Duracion: {DurationInDays} dias";
    }
}
