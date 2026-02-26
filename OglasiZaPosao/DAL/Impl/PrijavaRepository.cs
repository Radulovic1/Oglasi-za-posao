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
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO Prijava (StatusPrijave, KomentarNaPrijavi, IdKandidata, IdOglasa)
                VALUES (@StatusPrijave, @KomentarNaPrijavi, @IdKandidata, @IdOglasa)";

            cmd.Parameters.AddWithValue("@StatusPrijave", item.StatusPrijave ?? "");
            cmd.Parameters.AddWithValue("@KomentarNaPrijavi", item.KomentarNaPrijavi ?? "");
            cmd.Parameters.AddWithValue("@IdKandidata", item.IdKandidata);
            cmd.Parameters.AddWithValue("@IdOglasa", item.IdOglasa);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = "DELETE FROM Prijava WHERE IdPrijave=@x";
            cmd.Parameters.AddWithValue("@x", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        public Prijava Get(int id)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Prijava WHERE IdPrijave=@x";
            cmd.Parameters.AddWithValue("@x", id);

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
                return Map(reader);

            return new Prijava();
        }

        public List<Prijava> GetAll()
        {
            List<Prijava> list = new();

            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Prijava ORDER BY DatumPrijave DESC";

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                list.Add(Map(reader));

            return list;
        }

        public bool Update(Prijava item)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = @"
                UPDATE Prijava SET
                    StatusPrijave=@StatusPrijave,
                    KomentarNaPrijavi=@KomentarNaPrijavi
                WHERE IdPrijave=@IdPrijave";

            cmd.Parameters.AddWithValue("@StatusPrijave", item.StatusPrijave ?? "");
            cmd.Parameters.AddWithValue("@KomentarNaPrijavi", item.KomentarNaPrijavi ?? "");
            cmd.Parameters.AddWithValue("@IdPrijave", item.IdPrijave);

            return cmd.ExecuteNonQuery() > 0;
        }

        public Prijava GetByKandidatAndOglas(int kandidatId, int oglasId)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM Prijava
                WHERE IdKandidata=@k AND IdOglasa=@o";

            cmd.Parameters.AddWithValue("@k", kandidatId);
            cmd.Parameters.AddWithValue("@o", oglasId);

            using SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
                return Map(reader);

            return new Prijava();
        }

        public List<Prijava> GetByKandidatId(int kandidatId)
        {
            List<Prijava> list = new();

            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM Prijava
                WHERE IdKandidata=@k
                ORDER BY DatumPrijave DESC";

            cmd.Parameters.AddWithValue("@k", kandidatId);

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                list.Add(Map(reader));

            return list;
        }

        public List<Prijava> GetByOglasId(int oglasId)
        {
            List<Prijava> list = new();

            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = @"
                SELECT * FROM Prijava
                WHERE IdOglasa=@o
                ORDER BY DatumPrijave DESC";

            cmd.Parameters.AddWithValue("@o", oglasId);

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                list.Add(Map(reader));

            return list;
        }

        public List<Prijava> GetForPoslodavac(int poslodavacId)
        {
            // sve prijave na oglase tog poslodavca
            List<Prijava> list = new();

            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = @"
                SELECT p.*
                FROM Prijava p
                INNER JOIN Oglas o ON o.IdOglasa = p.IdOglasa
                WHERE o.IdPoslodavca=@pid
                ORDER BY p.DatumPrijave DESC";

            cmd.Parameters.AddWithValue("@pid", poslodavacId);

            using SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                list.Add(Map(reader));

            return list;
        }

        public int CountByOglasId(int oglasId)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = "SELECT COUNT(*) FROM Prijava WHERE IdOglasa=@o";
            cmd.Parameters.AddWithValue("@o", oglasId);

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private Prijava Map(SqlDataReader reader)
        {
            return new Prijava
            {
                IdPrijave = reader.GetInt32(0),
                DatumPrijave = reader.GetDateTime(1),
                StatusPrijave = reader.GetString(2),
                KomentarNaPrijavi = reader.GetString(3),
                IdKandidata = reader.GetInt32(4),
                IdOglasa = reader.GetInt32(5)
            };
        }
    }
}
