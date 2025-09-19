using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Sql;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace frmAgenda
{
    internal class clsConexionDb
    {
        string cadenaConexion = "Server=localhost;Database=Agenda;Trusted_Connection=True";
        //conector
        SqlConnection coneccionBaseDatos;
        //OleDbConnection coneccionBaseDatos;
        //comando
        SqlCommand comandoBaseDatos;
        //OleDbCommand comandoBaseDatos;

        //OleDbDataReader lectorDataReader;
        SqlDataReader lectorDataReader;

        public string nombreBaseDeDatos;

        public void DbConnection()
        {
            try
            {
                //coneccionBaseDatos = new SqlConnection(cadenaConexion);
                coneccionBaseDatos = new SqlConnection(cadenaConexion);

                nombreBaseDeDatos = coneccionBaseDatos.Database;

                coneccionBaseDatos.Open();

                //MessageBox.Show("Conectado a " + nombreBaseDeDatos);
            }
            catch (Exception e)
            {
                MessageBox.Show("Tiene un errorcito - " + e.Message);
            }
        }

        public void Agregar(string asunto, string fecha, string obs)
        {
            //Creo en memoria el objeto
            comandoBaseDatos = new SqlCommand();
            // Cargo la conexion a la base
            comandoBaseDatos.Connection = coneccionBaseDatos;

            // Dar indicaciones que quiero hacer en la db
            comandoBaseDatos.CommandType = System.Data.CommandType.Text;
            // sentencia SQL para consultar la base
            comandoBaseDatos.CommandText = "INSERT INTO Actividades (Asunto, Fechas, Observacion) " + "VALUES (@Asunto, @Fecha, @Observacion)";

            // Cargar parámetros
            comandoBaseDatos.Parameters.AddWithValue("@Asunto", asunto);
            comandoBaseDatos.Parameters.AddWithValue("@Fecha", fecha);
            comandoBaseDatos.Parameters.AddWithValue("@Observacion", obs);

            comandoBaseDatos.ExecuteNonQuery();
        }
    }
}
