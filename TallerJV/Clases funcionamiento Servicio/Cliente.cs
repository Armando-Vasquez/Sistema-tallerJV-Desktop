using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerJV
{
    public class Cliente
    {
        //metodos accesores get y set
        public int IdCliente { get; set; }
        public string NombreCliente { get; set; }
        public string DireccionCliente {  get; set; }
        public string TelefonoCliente { get; set; }
        public string PlacaVehiculo { get; set; }

        //creamos un constructos para poder acceder a las varibles de clase
        public Cliente(int idcliente, string nombre, string direccion, string telefono, string placa)
        {
            IdCliente = idcliente;
            NombreCliente = nombre;
            DireccionCliente = direccion;
            TelefonoCliente = telefono;
            PlacaVehiculo = placa;
        }
    }
}
