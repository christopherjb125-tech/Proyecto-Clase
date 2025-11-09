using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Clase
{
    public class Inventario
    {
        public string producto;
        public double categoria;
        public double precio;
        public int cantidad;
        public double total;
        public Inventario(string producto, double categoria, double precio, int cantidad)
        {
            this.producto = producto;
            this.categoria = categoria;
            this.precio = precio;
            this.cantidad = cantidad;
        }
        public string Producto
        {
            get { return producto; }
            set { producto = value; }
        }
        public double Categoria
        {
            get { return categoria; }
            set { categoria = value; }
        }
        public double Precio
        {
            get { return precio; }
            set { precio = value; }
        }
        public int Cantidad
        {
            get { return cantidad; }
            set { cantidad = value; }
        }
        public double Total
        {
            get { return total; }
            set { total = value; }
        }
        public double CalcularTotal()
        {
            total = precio * cantidad;
            return total;
        }
        public double CalcularTotal2()
        {
            total = (precio * cantidad) * 1.16;
            return total;

        }
        public double CalcularTotal3()
        {
            total = (precio * cantidad) * 1.08;
            return total;
        }
        public override string ToString()
        {
            return "Producto: " + producto + "\n" +
                   "Categoria: " + categoria + "\n" +
                   "Precio: " + precio + "\n" +
                   "Cantidad: " + cantidad + "\n" +
                   "Total: " + total + "\n";
        }
        static void Main(string[] args)
        {
            Console.WriteLine("=== SISTEMA DE INVENTARIO - MINISÚPER ===\n");

            Inventario prod1 = new Inventario("Arroz San Pedro 5lb", 1, 120.00, 10);
            prod1.CalcularTotal();
            Console.WriteLine("Producto sin impuesto:\n" + prod1.ToString());

            Inventario prod2 = new Inventario("Leche Sula 1L", 2, 35.50, 20);
            prod2.CalcularTotal2();
            Console.WriteLine("\nProducto con IVA 16%:\n" + prod2.ToString());

            Inventario prod3 = new Inventario("Refresco Coca-Cola 2L", 3, 45.00, 15);
            prod3.CalcularTotal3();
            Console.WriteLine("\nProducto con IVA 8%:\n" + prod3.ToString());

            Inventario prod4 = new Inventario("Pan Bimbo Familiar", 4, 60.00, 8);
            prod4.CalcularTotal2();
            Console.WriteLine("\nProducto con IVA 16%:\n" + prod4.ToString());

            Inventario prod5 = new Inventario("Aceite Mazola 1L", 5, 75.25, 12);
            prod5.CalcularTotal2();
            Console.WriteLine("\nProducto con IVA 16%:\n" + prod5.ToString());

            Console.WriteLine("\n=== FIN DEL INVENTARIO ===");
            Console.WriteLine("Presiona cualquier tecla para salir...");
            Console.ReadKey();
        }
    }
}
