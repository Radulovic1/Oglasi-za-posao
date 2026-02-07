using Entities;
using DAL.Abstract;
using Core.Constant;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Impl
{
    public class PrijavaRepository : IPrijavaRepository
    {
        public bool Add(Prijava item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"INSERT INTO Prijava
                (StatusPrijave, KomentarNaPrijavi, IdKandidata, IdOglasa)
                VALUES
                (@StatusPrijave, @KomentarNaPrijavi, @IdKandidata, @IdOglasa)";

                cmd.Parameters.AddWithValue("@StatusPrijave", item.StatusPrijave);
                cmd.Parameters.AddWithValue("@KomentarNaPrijavi", item.KomentarNaPrijavi);
                cmd.Parameters.AddWithValue("@IdKandidata", item.IdKandidata);
                cmd.Parameters.AddWithValue("@IdOglasa", item.IdOglasa);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int Id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM Prijava WHERE IdPrijave=@x";
                cmd.Parameters.AddWithValue("@x", Id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Prijava Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM Prijava WHERE IdPrijave=@x";
                cmd.Parameters.AddWithValue("@x", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Prijava prijava = new Prijava();

                    prijava.IdPrijave = reader.GetInt32(0);
                    prijava.DatumPrijave = reader.GetDateTime(1);
                    prijava.StatusPrijave = reader.GetString(2);
                    prijava.KomentarNaPrijavi = reader.GetString(3);
                    prijava.IdKandidata = reader.GetInt32(4);
                    prijava.IdOglasa = reader.GetInt32(5);

                    return prijava;
                }

                return new Prijava();
            }
        }

        public List<Prijava> GetAll()
        {
            List<Prijava> list = new List<Prijava>();

            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM Prijava";

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Prijava prijava = new Prijava();

                    prijava.IdPrijave = reader.GetInt32(0);
                    prijava.DatumPrijave = reader.GetDateTime(1);
                    prijava.StatusPrijave = reader.GetString(2);
                    prijava.KomentarNaPrijavi = reader.GetString(3);
                    prijava.IdKandidata = reader.GetInt32(4);
                    prijava.IdOglasa = reader.GetInt32(5);

                    list.Add(prijava);
                }

                return list;
            }
        }

        public bool Update(Prijava item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"UPDATE Prijava SET
                    StatusPrijave=@StatusPrijave,
                    KomentarNaPrijavi=@KomentarNaPrijavi,
                    IdKandidata=@IdKandidata,
                    IdOglasa=@IdOglasa
                    WHERE IdPrijave=@IdPrijave";

                cmd.Parameters.AddWithValue("@StatusPrijave", item.StatusPrijave);
                cmd.Parameters.AddWithValue("@KomentarNaPrijavi", item.KomentarNaPrijavi);
                cmd.Parameters.AddWithValue("@IdKandidata", item.IdKandidata);
                cmd.Parameters.AddWithValue("@IdOglasa", item.IdOglasa);
                cmd.Parameters.AddWithValue("@IdPrijave", item.IdPrijave);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
