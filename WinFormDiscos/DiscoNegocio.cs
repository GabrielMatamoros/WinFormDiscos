using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
namespace WinFormDiscos
{
    class DiscoNegocio
    {
        public List<Disco> listar()
        {
            List<Disco> lista = new List<Disco>();

            SqlConnection conexion = new SqlConnection();
            SqlCommand comando = new SqlCommand();
            SqlDataReader lector;

            try
            {
                conexion.ConnectionString = "server=.\\SQLEXPRESS; database=DISCOS_DB; integrated security=true";
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = "select Titulo, CantidadCanciones, UrlImagenTapa, E.Descripcion Genero , T.Descripcion Tipo from DISCOS D, ESTILOS E, TIPOSEDICION T Where E.Id = D.IdEstilo And T.Id = D.IdEstilo";
                //select Titulo, CantidadCanciones, E.Descripcion Estilo from DISCOS D, ESTILOS E Where E.Id   =  D.IdEstilo

                comando.Connection = conexion;
                conexion.Open();
                lector = comando.ExecuteReader();

                while (lector.Read())
                {
                    Disco aux = new Disco();

                    aux.Titulo = (string)lector["Titulo"];
                    aux.CantidadCanciones = (int)lector["CantidadCanciones"];
                    aux.UrlImagenTapa = (string)lector["UrlImagenTapa"];
                    aux.Genero = new Estilo();
                    aux.Genero.Descripcion = (string)lector["Genero"];
                    aux.Tipo = new TipoEdicion();
                    aux.Tipo.Descripcion = (string)lector["Tipo"];

                    lista.Add(aux);
                }
                conexion.Close();
                return lista;
              }
            catch (Exception ex)
            {

                throw ex;
            }




        }
    }
}
