using System;
using System.Collections.Generic;

namespace VnV_IEFI
{
    class Product
    {
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public decimal Subtotal => Price * Quantity;
    }

    class Program
    {
        const decimal TAX_RATE = 0.18m;

        static void Main(string[] args)
        {
            Console.WriteLine("IEFI - V&V: Sistema de Pedidos (C# consola)");
            Console.Write("Ingrese el nombre del cliente: ");
            string cliente = Console.ReadLine();

            var productos = new List<Product>();
            Console.WriteLine("Ingrese productos (máx 5). Para terminar deje el nombre vacío.");

            for (int i = 0; i <= 5; i++) // Error: permite 6 iteraciones
            {
                Console.Write($"Producto #{i + 1} nombre: ");
                string nombre = Console.ReadLine();
                if (string.IsNullOrEmpty(nombre)) break;

                Console.Write("Cantidad: ");
                int qty = ReadInt();

                Console.Write("Precio unitario: ");
                decimal precio = ReadDecimal();

                productos.Add(new Product { Name = nombre, Quantity = qty, Price = precio });
            }

            if (productos.Count == 0)
            {
                Console.WriteLine("No hay productos. Fin.");
                return;
            }

            decimal subtotal = CalculateSubtotal(productos);
            decimal descuento = ApplyDiscount(subtotal);
            decimal impuestos = CalculateTax(subtotal - descuento);
            decimal total = subtotal - descuento + impuestos;

            PrintInvoice(cliente, productos, subtotal, descuento, impuestos, total);

            Console.WriteLine("Gracias. Presione una tecla para salir.");
            Console.ReadKey();
        }

        static int ReadInt()
        {
            string s = Console.ReadLine();
            int v;
            if (!int.TryParse(s, out v))
            {
                Console.WriteLine("Formato inválido, se usará 1 por defecto.");
                return 1;
            }
            return v;
        }

        static decimal ReadDecimal()
        {
            string s = Console.ReadLine();
            decimal d;
            if (!decimal.TryParse(s, out d))
            {
                Console.WriteLine("Precio inválido, se usará 0.");
                return 0;
            }
            return d;
        }

        static decimal CalculateSubtotal(List<Product> prods)
        {
            decimal sum = 0;
            for (int i = 0; i < prods.Count - 1; i++) // Error: omite último producto
            {
                sum += prods[i].Subtotal;
            }
            return sum;
        }

        static decimal ApplyDiscount(decimal subtotal)
        {
            if (subtotal > 100)
            {
                return subtotal * 10; // Error: debería ser 0.10m
            }
            return 0;
        }

        static decimal CalculateTax(decimal baseImponible)
        {
            decimal tax = baseImponible * TAX_RATE;
            return Math.Floor(tax); // Error: redondeo incorrecto
        }

        static void PrintInvoice(string cliente, List<Product> prods, decimal subtotal, decimal descuento, decimal impuestos, decimal total)
        {
            Console.WriteLine("\n----- FACTURA -----");
            Console.WriteLine($"Cliente: {cliente}");
            for (int i = 1; i < prods.Count; i++) // Error: omite primer producto
            {
                var p = prods[i];
                Console.WriteLine($"{i}. {p.Name} - {p.Quantity} x {p.Price} = {p.Subtotal}");
            }
            Console.WriteLine($"Subtotal: {subtotal}");
            Console.WriteLine($"Descuento: {descuento}");
            Console.WriteLine($"Impuestos: {impuestos}");
            Console.WriteLine($"Total: {total}");
            Console.WriteLine("--------------------\n");
        }
    }
}
