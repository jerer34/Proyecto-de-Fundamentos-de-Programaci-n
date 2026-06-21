using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareGestorDeVentas
{
    internal class conexionBaseDeDatos
    {
        private const string conexionbd =
            "Server=localhost;Database=gestor_de_tienda;Trusted_Connection=True;TrustServerCertificate=True;";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(conexionbd);

        }

        public static void IniciarBaseDtos()
        {
            try
            {
                using SqlConnection con = GetConnection(); 
                con.Open();
                Console.WriteLine("conexion bd");
            }
            catch (Exception ex)
            {
                Console.WriteLine("error" + ex.Message);
            }
        }
    }



}
