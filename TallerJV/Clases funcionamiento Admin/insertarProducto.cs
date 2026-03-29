using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerJV.Clases_funcionamiento_Admin
{
    public class insertarProducto
    {
        public int IdProd { get; set; }
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }
        public string NombreProd { get; set; }
        public string Descripcion { get; set; }

        public decimal PrecioProd { get; set; }
        public int Cantidad { get; set; }
        public string EstadoP {  get; set; }

        //creamos un constructos para poder acceder a las varibles de clase
        public insertarProducto(int idprod, int idcate, int idprove, string nombreprodu, string desc, decimal precioproduct, int cant, string estadoP)
        {
            IdProd = idprod;
            IdCategoria = idcate;
            IdProveedor = idprove;
            NombreProd = nombreprodu;
            Descripcion = desc;
            PrecioProd = precioproduct;
            Cantidad = cant;
            EstadoP = estadoP;
        }
    }
}
