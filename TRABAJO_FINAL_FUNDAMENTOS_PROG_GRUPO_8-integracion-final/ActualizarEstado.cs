
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Text;

namespace SoftwareGestorDeVentas
{
    internal class ActualizarEstado
    {
        public static void ActualizacionDeEstado()
        {
            Console.Write("Ingrese el código de la venta a actualizar: ");
            string codigoBuscado = Console.ReadLine().ToUpper();

            foreach (Venta venta in RegistrarVenta.ventas)
            {
                if (venta.Codigo.ToUpper() == codigoBuscado)
                {
                    Console.WriteLine("\n***** VENTA ENCONTRADA *****");
                    Console.WriteLine("Código: " + venta.Codigo);
                    Console.WriteLine("Cliente: " + venta.Cliente);
                    Console.WriteLine("Producto: " + venta.Producto);
                    Console.WriteLine("Estado actual: " + venta.Estado);

                    Console.WriteLine("\nEstados disponibles:");
                    Console.WriteLine("1. PENDIENTE");
                    Console.WriteLine("2. PAGADO");
                    Console.WriteLine("3. ENTREGADO");
                    Console.WriteLine("4. CANCELADO");

                    Console.Write("Seleccione el nuevo estado: ");
                    string opcion = Console.ReadLine();

                    string NuevoEstado;
                    switch (opcion)
                    {
                        case "1":
                            NuevoEstado = "PENDIENTE";
                            break;
                        case "2":
                            NuevoEstado = "PAGADO";
                            break;
                        case "3":
                            NuevoEstado = "ENTREGADO";
                            break;
                        case "4":
                            NuevoEstado = "CANCELADO";
                            break;
                        default:
                            Console.WriteLine("Opción inválida. No se actualizó el estado.");
                            return;
                    }
                    ActualizarEstadoBD(venta.Codigo, NuevoEstado);
                    venta.Estado = NuevoEstado;
                    Console.WriteLine("Estado actualizado correctamente a: " + venta.Estado);
                    return;
                }
            }

            Console.WriteLine("No se encontró una venta con ese código.");
        }

        public static void ActualizarEstadoBD(string codigo, string nuevoEstado)
        {
            try
            {
                using SqlConnection connection = conexionBaseDeDatos.GetConnection();
                connection.Open();
                string sql = "UPDATE Ventas SET Estado = @Estado WHERE Codigo = @Codigo;";
                using SqlCommand cmd = new SqlCommand(sql, connection);
                cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                cmd.Parameters.AddWithValue("@Codigo", codigo);
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error" + ex.Message);
            }
        }
    }
}
