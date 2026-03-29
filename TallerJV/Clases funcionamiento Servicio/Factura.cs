using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerJV
{
    public class GenerarFactura
    {
        //metodos accesores get y set
        public int IdVendedor { get; set; }
        public int IdCliente { get; set; }
        public string NIT {  get; set; }
        public int IdProducto { get; set; }
        public int IdServicio { get; set; }
        public int IdRepuesto { get; set; }
        public string Giro { get; set; }
        public DateTime FechaEntrada { get; set; }
        public string CondicionPago { get; set; }
        public int CantidadRepuesto { get; set; }
        public int CantidadProducto { get; set; }

        //creamos un constructos para poder acceder a las varibles de clase
        public GenerarFactura(int idvendedor, int idcliente, string nit, int idproducto, int idservicio, int idrepuesto, string giro, DateTime fechaentrada, string condicionpago, int cantidadrepuesto, int cantidadproducto) 
        {
            IdVendedor = idvendedor;
            IdCliente = idcliente;
            NIT = nit;
            IdProducto = idproducto;
            IdServicio = idservicio;
            IdRepuesto = idrepuesto;
            Giro = giro;
            FechaEntrada = fechaentrada;
            CondicionPago = condicionpago;
            CantidadRepuesto = cantidadrepuesto;
            CantidadProducto = cantidadproducto;
        }
    }
}
