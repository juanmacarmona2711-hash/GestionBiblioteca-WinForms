using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace WebBiblioteca.Modelo
{
    public class ConexionDB
    {
        private static string cadena = ConfigurationManager.ConnectionStrings["BibliotecaConn"].ConnectionString;

        public static SqlConnection Conectar()
        {
            SqlConnection con = new SqlConnection(cadena);
            try
            {
                con.Open();
                return con;
            }
            catch (Exception ex)
            {
                throw new Exception("Error de conexión: " + ex.Message);
            }
        }

        public static SqlDataReader Consultar(string sql, SqlConnection con, SqlParameter[] parametros = null)
        {
            SqlCommand cmd = new SqlCommand(sql, con);
            if (parametros != null)
                cmd.Parameters.AddRange(parametros);
            return cmd.ExecuteReader();
        }

        public static DataTable ConsultarTabla(string sql, SqlParameter[] parametros = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = Conectar())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public static int Operar(string sql, SqlParameter[] parametros = null)
        {
            using (SqlConnection con = Conectar())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parametros != null)
                    cmd.Parameters.AddRange(parametros);
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
