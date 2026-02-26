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
    public class OglasRepository : IOglasRepository
    {
        public bool Add(Oglas item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"INSERT INTO Oglas
                (NazivPozicije, OpisPosla, DatumIstekaOglasa, Plata, StatusOglasa, IdPoslodavca, IdKategorijaPosla)
                VALUES
                (@NazivPozicije, @OpisPosla, @DatumIstekaOglasa, @Plata, @StatusOglasa, @IdPoslodavca, @IdKategorijaPosla)";

                cmd.Parameters.AddWithValue("@NazivPozicije", item.NazivPozicije);
                cmd.Parameters.AddWithValue("@OpisPosla", item.OpisPosla);
                cmd.Parameters.AddWithValue("@DatumIstekaOglasa", item.DatumIstekaOglasa);
                cmd.Parameters.AddWithValue("@Plata", item.Plata);
                cmd.Parameters.AddWithValue("@StatusOglasa", item.StatusOglasa);
                cmd.Parameters.AddWithValue("@IdPoslodavca", item.IdPoslodavca);
                cmd.Parameters.AddWithValue("@IdKategorijaPosla", item.IdKategorijaPosla);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int Id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM Oglas WHERE IdOglasa=@x";
                cmd.Parameters.AddWithValue("@x", Id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Oglas Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM Oglas WHERE IdOglasa=@x";
                cmd.Parameters.AddWithValue("@x", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Oglas oglas = new Oglas();

                    oglas.IdOglasa = reader.GetInt32(0);
                    oglas.NazivPozicije = reader.GetString(1);
                    oglas.OpisPosla = reader.GetString(2);
                    oglas.DatumObjaveOglasa = reader.GetDateTime(3);
                    oglas.DatumIstekaOglasa = reader.GetDateTime(4);
                    oglas.Plata = reader.GetDecimal(5);
                    oglas.StatusOglasa = reader.GetString(6);
                    oglas.IdPoslodavca = reader.GetInt32(7);
                    oglas.IdKategorijaPosla = reader.GetInt32(8);

                    return oglas;
                }

                return new Oglas();
            }
        }

        public List<Oglas> GetAll()
        {
            List<Oglas> list = new List<Oglas>();

            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM Oglas";

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Oglas oglas = new Oglas();

                    oglas.IdOglasa = reader.GetInt32(0);
                    oglas.NazivPozicije = reader.GetString(1);
                    oglas.OpisPosla = reader.GetString(2);
                    oglas.DatumObjaveOglasa = reader.GetDateTime(3);
                    oglas.DatumIstekaOglasa = reader.GetDateTime(4);
                    oglas.Plata = reader.GetDecimal(5);
                    oglas.StatusOglasa = reader.GetString(6);
                    oglas.IdPoslodavca = reader.GetInt32(7);
                    oglas.IdKategorijaPosla = reader.GetInt32(8);

                    list.Add(oglas);
                }

                return list;
            }
        }

        public bool Update(Oglas item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"UPDATE Oglas SET
                    NazivPozicije=@NazivPozicije,
                    OpisPosla=@OpisPosla,
                    DatumIstekaOglasa=@DatumIstekaOglasa,
                    Plata=@Plata,
                    StatusOglasa=@StatusOglasa,
                    IdPoslodavca=@IdPoslodavca,
                    IdKategorijaPosla=@IdKategorijaPosla
                    WHERE IdOglasa=@IdOglasa";

                cmd.Parameters.AddWithValue("@NazivPozicije", item.NazivPozicije);
                cmd.Parameters.AddWithValue("@OpisPosla", item.OpisPosla);
                cmd.Parameters.AddWithValue("@DatumIstekaOglasa", item.DatumIstekaOglasa);
                cmd.Parameters.AddWithValue("@Plata", item.Plata);
                cmd.Parameters.AddWithValue("@StatusOglasa", item.StatusOglasa);
                cmd.Parameters.AddWithValue("@IdPoslodavca", item.IdPoslodavca);
                cmd.Parameters.AddWithValue("@IdKategorijaPosla", item.IdKategorijaPosla);
                cmd.Parameters.AddWithValue("@IdOglasa", item.IdOglasa);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public int CloseAllByPoslodavacId(int poslodavacId)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();

                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = @"
            UPDATE Oglas
            SET StatusOglasa = N'Zatvoren',
                DatumIstekaOglasa = GETDATE()
            WHERE IdPoslodavca = @IdPoslodavca
              AND StatusOglasa <> N'Zatvoren'";

                cmd.Parameters.AddWithValue("@IdPoslodavca", poslodavacId);

                return cmd.ExecuteNonQuery();
            }
        }
    }
}