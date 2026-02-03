using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using PracticaFinalCRUD.Models;
using System.Data;
#region VISTA SQL PARA DETALLE DE USUARIOS
//CREATE VIEW V_DETALLE_USUARIOS AS
//SELECT 
//    u.IDUSUARIO,
//    u.NOMBRE,
//    u.APELLIDOS,
//    u.EMAIL,
//    u.IMAGEN,
//    c.NOMBRE AS NombreCurso,
//    a.nombre AS NombreActividad,
//    i.fecha_inscripcion,
//    i.quiere_ser_capitan
//FROM USUARIOSTAJAMAR u
//LEFT JOIN CURSOSTAJAMAR c ON u.IDCURSO = c.IDCURSO
//LEFT JOIN INSCRIPCIONES i ON u.IDUSUARIO = i.id_usuario
//LEFT JOIN EVENTO_ACTIVIDADES ea ON i.IdEventoActividad = ea.IdEventoActividad
//LEFT JOIN ACTIVIDADES a ON ea.IdActividad = a.id_actividad
#endregion

namespace PracticaFinalCRUD.Repositories
{
    public class RepositoryUsuario
    {
        private DataTable tablaDetalleUsuarios;
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=Reto;Integrated Security=True";

        public RepositoryUsuario()
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            this.tablaDetalleUsuarios = new DataTable();
            SqlDataAdapter ad = new SqlDataAdapter("select * from V_DETALLE_USUARIOS", connectionString);
            ad.Fill(this.tablaDetalleUsuarios);
        }

        public List<UsuarioTajamar> GetUsuarios()
        {
            var consulta = from datos in this.tablaDetalleUsuarios.AsEnumerable()
                           group datos by datos.Field<int>("IDUSUARIO") into g
                           select g.FirstOrDefault();
            
            List<UsuarioTajamar> usuarios = new List<UsuarioTajamar>();
            foreach (var row in consulta)
            {
                UsuarioTajamar usuario = new UsuarioTajamar
                {
                    IdUsuario = row.Field<int>("IDUSUARIO"),
                    Nombre = row.Field<string>("NOMBRE"),
                    Apellidos = row.Field<string>("APELLIDOS"),
                    Email = row.Field<string>("EMAIL"),
                    Imagen = row.Field<string>("IMAGEN"),
                    IdCurso = 0
                };
                usuarios.Add(usuario);
            }
            return usuarios;
        }

        public DetalleUsuario FindUsuario(int idUsuario)
        {
            var usuarioFilas = this.tablaDetalleUsuarios.AsEnumerable()
                .Where(x => x.Field<int>("IDUSUARIO") == idUsuario)
                .ToList();

            if (usuarioFilas.Count == 0)
                return null;

            var primeraFila = usuarioFilas.FirstOrDefault();
            
            List<InscripcionDetalle> inscripciones = new List<InscripcionDetalle>();
            foreach (var fila in usuarioFilas)
            {
                if (!string.IsNullOrEmpty(fila.Field<string>("NombreActividad")))
                {
                    InscripcionDetalle inscripcionDetalle = new InscripcionDetalle
                    {
                        NombreActividad = fila.Field<string>("NombreActividad"),
                        FechaInscripcion = fila.Field<DateTime>("fecha_inscripcion"),
                        QuiereSerCapitan = fila.Field<bool>("quiere_ser_capitan")
                    };
                    inscripciones.Add(inscripcionDetalle);
                }
            }

            DetalleUsuario detalle = new DetalleUsuario
            {
                IdUsuario = primeraFila.Field<int>("IDUSUARIO"),
                Nombre = primeraFila.Field<string>("NOMBRE"),
                Apellidos = primeraFila.Field<string>("APELLIDOS"),
                Email = primeraFila.Field<string>("EMAIL"),
                Imagen = primeraFila.Field<string>("IMAGEN"),
                NombreCurso = primeraFila.Field<string>("NombreCurso") ?? "N/A",
                Inscripciones = inscripciones
            };

            return detalle;
        }
    }
}
