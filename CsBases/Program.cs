// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using CsBases.Fundamentals;
using CsBases.Fundamentals._05_Patron_Adaptador;

class Program
{

 static void Main()
{
  
var laptop= new Product ("Laptop",1200);
Console.WriteLine(laptop.GetDescription());
var soporte=new ServiceProduct("soporte tecnico",300,300);
Console.WriteLine(soporte.GetDescription());
var product= new Product ("Mouse Gamer RGB",300);
var productDTO=ProductAdapter.ToDto(product);
Console.WriteLine($"{productDTO.Name} - {productDTO.Price:C} - Codigo {productDTO.Code}");
}

}