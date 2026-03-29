using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerJV.Clases_funcionamiento_Admin
{
    public class insertarRepuesto
    {
        public int IdRepuesto { get; set; }
        public int IdCategoria { get; set; }
        public int IdProveedor { get; set; }
        public string NombreRep { get; set; }
        public string Descripcion { get; set; }
        public int UnidDispo { get; set; }
        public decimal PrecioRep { get; set; }
        public string EstadoR {  get; set; }

        //creamos un constructos para poder acceder a las varibles de clase
        public insertarRepuesto(int idrepuesto,int idcate, int idprove, string nombrerep, string desc, int unidispo, decimal precioprep, string estadoR)
        {
            IdRepuesto = idrepuesto;
            IdCategoria = idcate;
            IdProveedor = idprove;
            NombreRep = nombrerep;
            Descripcion = desc;
            UnidDispo = unidispo;
            PrecioRep = precioprep;
            EstadoR = estadoR;
        }
    }
}
