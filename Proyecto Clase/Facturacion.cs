using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Clase
{
    public class Facturacion
    {
        public string cliente;
        public string fecha;
        public double subtotal;
        public double iva;
        public double total;
        public Facturacion(string cliente, string fecha)
        {
            this.cliente = cliente;
            this.fecha = fecha;
        }
        public string Cliente
        {
            get { return cliente; }
            set { cliente = value; }
        }
        public string Fecha
        {
            get { return fecha; }
            set { fecha = value; }
        }
        public double Subtotal
        {
            get { return subtotal; }
            set { subtotal = value; }
        }
        public double Iva
        {
            get { return iva; }
            set { iva = value; }
        }
        public double Total
        {
            get { return total; }
            set { total = value; }
        }
    }
}
