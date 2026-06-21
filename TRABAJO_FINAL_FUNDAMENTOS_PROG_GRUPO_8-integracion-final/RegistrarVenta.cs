using Microsoft.Data.SqlClient;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;

namespace SoftwareGestorDeVentas
{
    internal class RegistrarVenta
    {

        static int contadorVentas = 1;
        public static List<Venta> ventas = new List<Venta>();
        public static void CargarVentasbd()
        { 
            ventas.Clear();
            try
            {
                using SqlConnection connection = conexionBaseDeDatos.GetConnection();
                connection.Open();
                string sql = "select Codigo, Cliente, Producto, Cantidad, Precio, Total, Estado from Ventas";
                using SqlCommand cmd = new SqlCommand(sql, connection); // cmd = command
                using SqlDataReader reader = cmd.ExecuteReader(); //permite leer la data de la informacion de la consulta q acabo de hacer; hace al llamado al cmd .
                while (reader.Read()) 
                {
                    Venta venta = new Venta();
                    venta.Codigo = reader.GetString(0);
                    venta.Cliente = reader.GetString(1);
                    venta.Producto = reader.GetString(2);
                    venta.Cantidad = reader.GetInt32(3);
                    venta.Precio = Convert.ToDouble(reader[4]);
                    venta.Total = Convert.ToDouble(reader[5]);
                    venta.Estado = reader.GetString(6);
                    ventas.Add(venta);

                }
                Console.WriteLine("Ventasbd " + ventas.Count);
            }

            catch(Exception ex) 
            {
                Console.WriteLine("ERROR " + ex.Message);
            }
        }
        private static string generarCodigoVenta()
        {
            try
            {
                using SqlConnection conexion = conexionBaseDeDatos.GetConnection();
                conexion.Open();
                string sql = "select  COUNT(*) from Ventas";
                using SqlCommand cmd = new SqlCommand(sql, conexion); // cmd = command
                int total = Convert.ToInt32(cmd.ExecuteScalar());
                return "V" + (total + 1).ToString("0000"); 
            }
            catch (Exception ex) 
            {
                return "V" + (ventas.Count+1).ToString("0000");
            }
        }

        public static void guardarVentaBD(Venta venta)
        {
            try
            {
                using SqlConnection conexion = conexionBaseDeDatos.GetConnection();
                conexion.Open();
                string sql = "insert into Ventas(Codigo, Cliente, Producto, Cantidad, Precio, Total, Estado) values(@Codigo, @Cliente, @Producto, @Cantidad, @Precio, @Total, @Estado) ";
                using SqlCommand cmd = new SqlCommand(sql, conexion);
                cmd.Parameters.AddWithValue("@Codigo", venta.Codigo);
                cmd.Parameters.AddWithValue("@Cliente", venta.Cliente);
                cmd.Parameters.AddWithValue("@Producto", venta.Producto);
                cmd.Parameters.AddWithValue("@Cantidad", venta.Cantidad);
                cmd.Parameters.AddWithValue("@Precio", venta.Precio);
                cmd.Parameters.AddWithValue("@Total", venta.Total);
                cmd.Parameters.AddWithValue("@Estado", venta.Estado);
                cmd.ExecuteNonQuery();
                Console.WriteLine("Guardado");
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR" + ex.Message);
            }
        }

        public static void RegistroDeVenta()
        {
            string persona;
            string producto;
            int cantidad = 0;
            double precioUnitario = 0;
            string opcion;

            Console.WriteLine("Ingresa tu nombre y apellidos");
            persona = Console.ReadLine();
            do
            {
                if (persona == "")
                {
                    Console.WriteLine("Por favor, ingresa tu nombre y apellido");
                    persona = Console.ReadLine();
                }
            } while (persona == "");

            string codigoVenta = generarCodigoVenta();
            double totalboleta = 0;
            List<Venta> productos_boleta = new List<Venta>();
            
            do
            {
                Console.WriteLine("Ingresa el nombre del producto: ");
                producto = Console.ReadLine();
                do
                {
                    if (producto == "")
                    {
                        Console.WriteLine("Porfavor, ingresa el nombre del producto: ");
                        producto = Console.ReadLine();
                    }
                } while (producto == "");

                Console.WriteLine("Ingresa la cantidad que deseas: ");
                do
                {
                    if (!int.TryParse(Console.ReadLine(), out cantidad) || cantidad <= 0)
                    {
                        Console.WriteLine("Ingresa un número entero mayor a 0.");
                    }
                } while (cantidad <= 0);

                Console.WriteLine("Ingresa su precio unitario");
                do
                {
                    if (!double.TryParse(Console.ReadLine(), out precioUnitario) || precioUnitario <= 0)
                    {
                        Console.WriteLine("Porfavor, el precio unitartio debe ser un numero entero y mayor a 0");
                    }
                } while (precioUnitario <= 0);

                double total_producto = precioUnitario * cantidad;
                totalboleta += total_producto;

                Venta nuevaVenta = new Venta();
                
                nuevaVenta.Codigo = codigoVenta;
                nuevaVenta.Cliente = persona;
                nuevaVenta.Producto = producto;
                nuevaVenta.Cantidad = cantidad;
                nuevaVenta.Precio = precioUnitario;
                nuevaVenta.Total = total_producto;
                nuevaVenta.Estado = "PENDIENTE";

                guardarVentaBD(nuevaVenta);
                ventas.Add(nuevaVenta);
                productos_boleta.Add(nuevaVenta);

                Console.WriteLine("******Boleta******");
                Console.WriteLine("*** N° " + codigoVenta);
                Console.WriteLine("Cliente: " + persona);
                Console.WriteLine("--------------------");
                foreach(Venta v in productos_boleta)
                {
                    Console.WriteLine("Producto:" + v.Producto);
                    Console.WriteLine("Cantidad: " + v.Cantidad);
                    Console.WriteLine("Precio Unitario: " + v.Precio);
                    Console.WriteLine("SubTotal:" + v.Total);
                    Console.WriteLine("******************");
                }
                Console.WriteLine("Total: " + totalboleta );

                do
                {
                    Console.WriteLine("¿Deseas registrar otro producto (SI/NO)");
                    opcion = Console.ReadLine().ToUpper();

                } while (opcion != "SI" && opcion != "NO");


            } while (opcion == "SI");
               
        }
    }
}