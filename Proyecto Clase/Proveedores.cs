using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Proyecto_Clase
{
    public class Proveedores
    {
        public string nombre;
        public string direccion;
        public string telefono;
        public string correo;
        public string productoSuministrado;
        public Proveedores(string nombre, string direccion, string telefono, string correo, string productoSuministrado)
        {
            this.nombre = nombre;
            this.direccion = direccion;
            this.telefono = telefono;
            this.correo = correo;
            this.productoSuministrado = productoSuministrado;
        }
    }
}
