using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;
using PracticaFinalCRUD.Models;
using System.Collections.Generic;
using System.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
#region PROCEDIMIENTOS ALMACENADOS
//    create procedure SP_PLANTILLA_UPSERT
//    @HOSPITAL_COD int,
//    @SALA_COD int,
//    @EMPLEADO_NO int,
//    @APELLIDO nvarchar(50),
//    @FUNCION nvarchar(50),
//    @T nvarchar(50),
//    @SALARIO int
//as
//begin
//    set nocount on;

//    -- 1. verificamos si la persona ya existe usando el EMPLEADO_NO
//    if exists(select 1 from PLANTILLA where EMPLEADO_NO = @EMPLEADO_NO)
//    begin
//        -- 2. si existe, hacemos update
//        update PLANTILLA
//        set HOSPITAL_COD = @HOSPITAL_COD,
//            SALA_COD = @SALA_COD,
//            APELLIDO = @APELLIDO,
//            FUNCION = @FUNCION,
//            T = @T,
//            SALARIO = @SALARIO
//        where EMPLEADO_NO = @EMPLEADO_NO;

//        print 'Registro actualizado correctamente.';
//    end
//    else
//    begin
//        -- 3. si no existe, hacemos insert
//        insert into PLANTILLA(HOSPITAL_COD, SALA_COD, EMPLEADO_NO, APELLIDO, FUNCION, T, SALARIO)
//        values(@HOSPITAL_COD, @SALA_COD, @EMPLEADO_NO, @APELLIDO, @FUNCION, @T, @SALARIO);

//    print 'Nuevo registro insertado correctamente.';
//    end
//end
//go
#endregion

namespace PracticaFinalCRUD.Repositories
{
    public class RepositoryPlantilla
    {
        //USAREMOS TANTO LINQ COMO SQL PURO PARA HACER LAS CONSULTAS
        private DataTable tablaPlantillas;
        private SqlConnection cn;
        private SqlCommand cm;
        private SqlDataReader reader;
        string connectionString = @"Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=HOSPITAL;Integrated Security=True";
        public RepositoryPlantilla()
        {
            string sql = "select * from PLANTILLA";
            SqlDataAdapter ad = new SqlDataAdapter(sql, connectionString);
            this.tablaPlantillas = new DataTable();
            ad.Fill(this.tablaPlantillas);
        }

        public List<Plantilla> GetPlantillas()
        {
            var consulta = from datos in this.tablaPlantillas.AsEnumerable()
                           select datos;
            List<Plantilla> plantillas = new List<Plantilla>();
            foreach (var row in consulta)
            {
                Plantilla plantilla = new Plantilla
                {
                    Hospital_Cod = row.Field<int>("HOSPITAL_COD"),
                    Sala_Cod = row.Field<int>("SALA_COD"),
                    Empleado_No = row.Field<int>("EMPLEADO_NO"),
                    Apellido = row.Field<string>("APELLIDO"),
                    Funcion = row.Field<string>("FUNCION"),
                    Turno = row.Field<string>("T"),
                    Salario = row.Field<int>("SALARIO")
                };
                plantillas.Add(plantilla);
            }
            return plantillas;
        }

        public Plantilla FindPlantilla(int empleado_no)
        {
            var consulta = from datos in this.tablaPlantillas.AsEnumerable()
                           where datos.Field<int>("EMPLEADO_NO") == empleado_no
                           select datos;
            var row = consulta.FirstOrDefault();
            Plantilla plantilla = new Plantilla
            {
                Hospital_Cod = row.Field<int>("HOSPITAL_COD"),
                Sala_Cod = row.Field<int>("SALA_COD"),
                Empleado_No = row.Field<int>("EMPLEADO_NO"),
                Apellido = row.Field<string>("APELLIDO"),
                Funcion = row.Field<string>("FUNCION"),
                Turno = row.Field<string>("T"),
                Salario = row.Field<int>("SALARIO")
            };
            return plantilla;
        }

        public ResumenPlantilla GetPlantillaFuncion(string funcion)
        {
            var consulta = from datos in this.tablaPlantillas.AsEnumerable()
                           where datos.Field<string>("FUNCION") == funcion
                           orderby datos.Field<string>("FUNCION")
                           select datos;
            if (consulta.Count() == 0)
            {
                ResumenPlantilla resumenVacio = new ResumenPlantilla
                {
                    MaximoSalario = 0,
                    MinimoSalario = 0,
                    MediaSalarial = 0,
                    Plantillas = new List<Plantilla>()
                };
                return resumenVacio;
            }
            else
            {
                consulta = consulta.OrderByDescending(x => x.Field<int>("SALARIO"));
                int personas = consulta.Count();
                int maximo = consulta.First().Field<int>("SALARIO");
                double media = consulta.Average(x => x.Field<int>("SALARIO"));
                int sum = consulta.Sum(x => x.Field<int>("SALARIO"));
                List<Plantilla> plantillas = new List<Plantilla>();
                foreach (var row in consulta)
                {
                    Plantilla plantilla = new Plantilla
                    {
                        Hospital_Cod = row.Field<int>("HOSPITAL_COD"),
                        Sala_Cod = row.Field<int>("SALA_COD"),
                        Empleado_No = row.Field<int>("EMPLEADO_NO"),
                        Apellido = row.Field<string>("APELLIDO"),
                        Funcion = row.Field<string>("FUNCION"),
                        Turno = row.Field<string>("T"),
                        Salario = row.Field<int>("SALARIO")
                    };
                    plantillas.Add(plantilla);
                }
                ResumenPlantilla resumen = new ResumenPlantilla
                {
                    Personas = personas,
                    MaximoSalario = maximo,
                    MinimoSalario = sum - (int)(media * (personas - 1)),
                    MediaSalarial = media,
                    Plantillas = plantillas
                };
                return resumen;
            }
        }

        public List<string> GetFunciones()
        {
            var consulta = (from datos in this.tablaPlantillas.AsEnumerable()
                           select datos.Field<string>("FUNCION")).Distinct().ToList();
            return consulta;
        }

        public async Task UpsertPlantillaAsync(Plantilla plantilla)
        {
            this.cn = new SqlConnection(connectionString);
            this.cm = new SqlCommand("SP_PLANTILLA_UPSERT", this.cn);
            this.cm.CommandType = CommandType.StoredProcedure;

            this.cm.Parameters.AddWithValue("@HOSPITAL_COD", plantilla.Hospital_Cod);
            this.cm.Parameters.AddWithValue("@SALA_COD", plantilla.Sala_Cod);
            this.cm.Parameters.AddWithValue("@EMPLEADO_NO", plantilla.Empleado_No);
            this.cm.Parameters.AddWithValue("@APELLIDO", plantilla.Apellido);
            this.cm.Parameters.AddWithValue("@FUNCION", plantilla.Funcion);
            this.cm.Parameters.AddWithValue("@T", plantilla.Turno);
            this.cm.Parameters.AddWithValue("@SALARIO", plantilla.Salario);

            this.cn.Open();
            await this.cm.ExecuteNonQueryAsync();
            this.cn.Close();
        }
    }
}
