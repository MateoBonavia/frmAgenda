using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Sql;
using System.Data.SqlClient;
using static System.Runtime.InteropServices.JavaScript.JSType;
using System.Data.OleDb;

namespace frmAgenda
{
    internal class clsConexionDb
    {
        //cadena de conexion
        string cadenaConexion = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=../../../db/dbAgenda.accdb";
        //SqlConnection coneccionBaseDatos;
        OleDbConnection coneccionBaseDatos;
        //SqlCommand comandoBaseDatos;
        OleDbCommand comandoBaseDatos;
        //OleDbDataReader lectorDataReader;
        OleDbDataReader dataReader;

        public string nombreBaseDeDatos;

        public void DbConnection()
        {
            try
            {
                coneccionBaseDatos = new OleDbConnection(cadenaConexion);

                nombreBaseDeDatos = coneccionBaseDatos.Database;

                coneccionBaseDatos.Open();

                //MessageBox.Show("Conectado a " + nombreBaseDeDatos);
            }
            catch (Exception e)
            {
                MessageBox.Show("Tiene un errorcito - " + e.Message);
            }
        }

        public void Agregar(string asunto, DateTime fecha, string obs)
        {
            int id = 1;
            try
            {
                // Cargo la conexion a la base
                coneccionBaseDatos = new OleDbConnection(cadenaConexion);

                // Abro la conexion.
                coneccionBaseDatos.Open();
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;

                // Comando a ejecutar paraconseguir el ultimo id.
                comandoBaseDatos.CommandText = "SELECT MAX(IdActividad) FROM Actividades;";
                dataReader = comandoBaseDatos.ExecuteReader();

                if (dataReader.Read())
                {
                    if (dataReader[0] != DBNull.Value)
                    {
                        id = Convert.ToInt32(dataReader[0]) + 1;
                    }
                }
                dataReader.Close();

                // Comando a ejecutar para agregar.
                comandoBaseDatos.CommandText = $"INSERT INTO Actividades ([IdActividad], [Asunto], [Fecha], [Observación]) " +
                               $"VALUES ({id}, '{asunto}', #{fecha.ToString("MM/dd/yyyy HH:mm:ss")}#, '{obs}')";
                comandoBaseDatos.ExecuteNonQuery();
                MessageBox.Show("Actividad agregada con éxito.");
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        public void ListarDatos(DataGridView dgvActividades)
        {
            try
            {
                // Cargo la conexion a la base
                coneccionBaseDatos = new OleDbConnection(cadenaConexion);

                // Abro la conexion.
                coneccionBaseDatos.Open();
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;

                // Comando a ejecutar.
                comandoBaseDatos.CommandText = "SELECT * FROM Actividades";
                dataReader = comandoBaseDatos.ExecuteReader();

                while (dataReader.Read())
                {
                    dgvActividades.Rows.Add(dataReader[0], dataReader[1], dataReader[2], dataReader[3]);
                }
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }

        public void Eliminar(Int32 id)
        {
            try
            {
                // Cargo la conexion a la base
                coneccionBaseDatos = new OleDbConnection(cadenaConexion);

                // Abro la conexion.
                coneccionBaseDatos.Open();
                comandoBaseDatos = new OleDbCommand();
                comandoBaseDatos.Connection = coneccionBaseDatos;

                // Comando a ejecutar.
                comandoBaseDatos.CommandText = $"DELETE FROM Actividades WHERE [IdActividad] = {id}";
                comandoBaseDatos.ExecuteNonQuery();

                MessageBox.Show("Actividad eliminada con éxito.");
            }
            catch (Exception e)
            {
                MessageBox.Show(e.Message);
            }
        }
    }
}
