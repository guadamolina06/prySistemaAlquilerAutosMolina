using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Runtime.InteropServices.ComTypes;


namespace prySistemaAlquilerAutosMolina
{
    internal class clsVehiculo
    {
        public string Marca 
        { get; set; }
        public string Patente
        { get; set; }
        public string NroSeguro
        { get; set; }

        public clsVehiculo(string Marca, string Patente, string NroSeguro)
        {
            this.Marca = Marca;
            this.Patente = Patente;
            this.NroSeguro = NroSeguro;
        }
         public void GuardarVehiculo(clsVehiculo Vehiculo)
        {
            StreamWriter Archivo = new StreamWriter("./Vehiculos.txt",  true);
            Archivo.WriteLine(Vehiculo.Marca + ";" + Vehiculo.Patente + ";" + Vehiculo.NroSeguro);
            Archivo.Close();
        }
        
        // Método para leer los vehículos desde el archivo y devolver una lista
        public static List<clsVehiculo> LeerVehiculos()
        {
            List<clsVehiculo> lista = new List<clsVehiculo>();
            if (File.Exists("./Vehiculos.txt"))
            {
                using (StreamReader Archivo = new StreamReader("./Vehiculos.txt"))
                {
                    string linea;
                    while ((linea = Archivo.ReadLine()) != null)
                    {
                        string[] datos = linea.Split(';');
                        if (datos.Length == 3)
                        {
                            clsVehiculo v = new clsVehiculo(datos[0], datos[1], datos[2]);
                            lista.Add(v);
                        }
                    }
                }
            }
            return lista;
        }

        public static bool PatenteExiste(string patente)
        {
            List<clsVehiculo> lista = LeerVehiculos();
            foreach (clsVehiculo v in lista)
            {
                if (v.Patente.ToUpper() == patente.ToUpper().Trim())
                    return true;
            }
            return false;
        }

    }
}
