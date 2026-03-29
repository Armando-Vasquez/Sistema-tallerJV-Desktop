using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TallerJV
{
    public class Vehiculo
    {
        //metodos accesores get y set
        public string PlacaVehiculo {  get; set; }
        public string MarcaVehiculo { get; set; }
        public string ModeloVehiculo { get; set; }
        public DateTime FechaEntrada { get; set; }
        public int IdCliente { get; set; }

        //creamos un constructos para poder acceder a las varibles de clase
        public Vehiculo(string placa, string marca, string modelo, DateTime fechaentrada, int idcliente) 
        {
            PlacaVehiculo = placa;
            MarcaVehiculo = marca;
            ModeloVehiculo = modelo;
            FechaEntrada = fechaentrada;
            IdCliente = idcliente;
        }
    }
}
