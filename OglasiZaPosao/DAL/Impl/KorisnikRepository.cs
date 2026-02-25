using System;
using System.Collections.Generic;
using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;

namespace DAL.Impl
{
    public class KorisnikRepository : IKorisnikRepository
    {
        public bool Add(Korisnik item)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText =
            @"INSERT INTO Korisnik
            (NazivKorisnika, EmailKorisnika, LozinkaHashKorisnika,
             TipKorisnika, OpisKorisnika, VestineKorisnika,
             DatumRegistracije, RefreshToken, RefreshTokenExpiry, Suspendovan)
            VALUES
            (@Naziv, @Email, @Lozinka, @Tip, @Opis, @Vestine,
             @Datum, @RefreshToken, @RefreshExpiry, @Suspendovan)";

            cmd.Parameters.AddWithValue("@Naziv", item.NazivKorisnika);
            cmd.Parameters.AddWithValue("@Email", item.EmailKorisnika);
            cmd.Parameters.AddWithValue("@Lozinka", item.LozinkaHashKorisnika);
            cmd.Parameters.AddWithValue("@Tip", item.TipKorisnika);
            cmd.Parameters.AddWithValue("@Opis", item.OpisKorisnika ?? "");
            cmd.Parameters.AddWithValue("@Vestine", item.VestineKorisnika ?? "");
            cmd.Parameters.AddWithValue("@Datum", item.DatumRegistracije);
            cmd.Parameters.AddWithValue("@RefreshToken", item.RefreshToken ?? "");
            cmd.Parameters.AddWithValue("@RefreshExpiry", item.RefreshTokenExpiry);
            cmd.Parameters.AddWithValue("@Suspendovan", item.Suspendovan);

            return cmd.ExecuteNonQuery() > 0;
        }

        public bool Delete(int id)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText =
                "DELETE FROM Korisnik WHERE IdKorisnika=@x";

            cmd.Parameters.AddWithValue("@x", id);

            return cmd.ExecuteNonQuery() > 0;
        }

        public Korisnik Get(int id)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText =
                "SELECT * FROM Korisnik WHERE IdKorisnika=@x";

            cmd.Parameters.AddWithValue("@x", id);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
                return Map(reader);

            return new Korisnik();
        }

        public List<Korisnik> GetAll()
        {
            List<Korisnik> list = new();

            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText = "SELECT * FROM Korisnik";

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
                list.Add(Map(reader));

            return list;
        }

        public Korisnik GetByEmail(string email)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText =
                "SELECT * FROM Korisnik WHERE EmailKorisnika=@x";

            cmd.Parameters.AddWithValue("@x", email);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
                return Map(reader);

            return new Korisnik();
        }

        public Korisnik GetByNazivKorisnika(string naziv)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText =
                "SELECT * FROM Korisnik WHERE NazivKorisnika=@x";

            cmd.Parameters.AddWithValue("@x", naziv);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
                return Map(reader);

            return new Korisnik();
        }

        public Korisnik GetByRefreshToken(string refreshToken)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();
            cmd.CommandText =
                "SELECT * FROM Korisnik WHERE RefreshToken=@x";

            cmd.Parameters.AddWithValue("@x", refreshToken);

            SqlDataReader reader = cmd.ExecuteReader();

            if (reader.Read())
                return Map(reader);

            return new Korisnik();
        }

        public bool Update(Korisnik item)
        {
            using SqlConnection sqlConnection =
                new SqlConnection(DataBaseConstant.ConnectionString);

            sqlConnection.Open();

            SqlCommand cmd = sqlConnection.CreateCommand();

            cmd.CommandText =
            @"UPDATE Korisnik SET
                NazivKorisnika=@Naziv,
                EmailKorisnika=@Email,
                LozinkaHashKorisnika=@Lozinka,
                TipKorisnika=@Tip,
                OpisKorisnika=@Opis,
                VestineKorisnika=@Vestine,
                RefreshToken=@RefreshToken,
                RefreshTokenExpiry=@RefreshExpiry,
                Suspendovan=@Suspendovan
              WHERE IdKorisnika=@Id";

            cmd.Parameters.AddWithValue("@Naziv", item.NazivKorisnika);
            cmd.Parameters.AddWithValue("@Email", item.EmailKorisnika);
            cmd.Parameters.AddWithValue("@Lozinka", item.LozinkaHashKorisnika);
            cmd.Parameters.AddWithValue("@Tip", item.TipKorisnika);
            cmd.Parameters.AddWithValue("@Opis", item.OpisKorisnika ?? "");
            cmd.Parameters.AddWithValue("@Vestine", item.VestineKorisnika ?? "");
            cmd.Parameters.AddWithValue("@RefreshToken", item.RefreshToken ?? "");
            cmd.Parameters.AddWithValue("@RefreshExpiry", item.RefreshTokenExpiry);
            cmd.Parameters.AddWithValue("@Suspendovan", item.Suspendovan);
            cmd.Parameters.AddWithValue("@Id", item.IdKorisnika);

            return cmd.ExecuteNonQuery() > 0;
        }

        private Korisnik Map(SqlDataReader reader)
        {
            return new Korisnik
            {
                IdKorisnika = reader.GetInt32(0),
                NazivKorisnika = reader.GetString(1),
                EmailKorisnika = reader.GetString(2),
                LozinkaHashKorisnika = reader.GetString(3),
                TipKorisnika = reader.GetString(4),
                OpisKorisnika = reader.GetString(5),
                VestineKorisnika = reader.GetString(6),
                DatumRegistracije = reader.GetDateTime(7),
                RefreshToken = reader.GetString(8),
                RefreshTokenExpiry = reader.GetDateTime(9),
                Suspendovan = reader.GetBoolean(10)
            };
        }
    }
}
