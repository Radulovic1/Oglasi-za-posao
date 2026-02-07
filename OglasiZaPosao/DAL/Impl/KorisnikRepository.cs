<<<<<<< HEAD
﻿using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Impl
{
    public class KorisnikRepository : IKorisnikRepository
    {
        public bool Add(Korisnik item)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText =
                    @"INSERT INTO Korisnik
                      (NazivKorisnika, EmailKorisnika, LozinkaHashKorisnika,
                       TipKorisnika, OpisKorisnika, VestineKorisnika)
                      VALUES
                      (@Naziv, @Email, @LozinkaHash, @Tip, @Opis, @Vestine)";

                cmd.Parameters.AddWithValue("@Naziv", item.NazivKorisnika);
                cmd.Parameters.AddWithValue("@Email", item.EmailKorisnika);
                cmd.Parameters.AddWithValue("@LozinkaHash", item.LozinkaHashKorisnika);
                cmd.Parameters.AddWithValue("@Tip", item.TipKorisnika);
                cmd.Parameters.AddWithValue("@Opis", item.OpisKorisnika);
                cmd.Parameters.AddWithValue("@Vestine", item.VestineKorisnika);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText = "DELETE FROM Korisnik WHERE IdKorisnika=@id";
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Korisnik Get(int id)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText = "SELECT * FROM Korisnik WHERE IdKorisnika=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }

                return new Korisnik();
            }
        }

        public List<Korisnik> GetAll()
        {
            List<Korisnik> list = new List<Korisnik>();

            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText = "SELECT * FROM Korisnik";
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(MapKorisnik(reader));
                }

                return list;
            }
        }

        public Korisnik GetByEmail(string email)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText =
                    "SELECT * FROM Korisnik WHERE EmailKorisnika=@email";
                cmd.Parameters.AddWithValue("@email", email);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }

                return new Korisnik();
            }
        }

        public bool Update(Korisnik item)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText =
                    @"UPDATE Korisnik
                      SET NazivKorisnika=@Naziv,
                          EmailKorisnika=@Email,
                          LozinkaHashKorisnika=@LozinkaHash,
                          TipKorisnika=@Tip,
                          OpisKorisnika=@Opis,
                          VestineKorisnika=@Vestine
                      WHERE IdKorisnika=@Id";

                cmd.Parameters.AddWithValue("@Naziv", item.NazivKorisnika);
                cmd.Parameters.AddWithValue("@Email", item.EmailKorisnika);
                cmd.Parameters.AddWithValue("@LozinkaHash", item.LozinkaHashKorisnika);
                cmd.Parameters.AddWithValue("@Tip", item.TipKorisnika);
                cmd.Parameters.AddWithValue("@Opis", item.OpisKorisnika);
                cmd.Parameters.AddWithValue("@Vestine", item.VestineKorisnika);
                cmd.Parameters.AddWithValue("@Id", item.IdKorisnika);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Korisnik MapKorisnik(SqlDataReader reader)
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
                DatumRegistracije = reader.GetDateTime(7)
            };
        }
    }
}
=======
﻿using Core.Constant;
using DAL.Abstract;
using Entities;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Impl
{
    public class KorisnikRepository : IKorisnikRepository
    {
        public bool Add(Korisnik item)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText =
                    @"INSERT INTO Korisnik
                      (NazivKorisnika, EmailKorisnika, LozinkaHashKorisnika,
                       TipKorisnika, OpisKorisnika, VestineKorisnika)
                      VALUES
                      (@Naziv, @Email, @LozinkaHash, @Tip, @Opis, @Vestine)";

                cmd.Parameters.AddWithValue("@Naziv", item.NazivKorisnika);
                cmd.Parameters.AddWithValue("@Email", item.EmailKorisnika);
                cmd.Parameters.AddWithValue("@LozinkaHash", item.LozinkaHashKorisnika);
                cmd.Parameters.AddWithValue("@Tip", item.TipKorisnika);
                cmd.Parameters.AddWithValue("@Opis", item.OpisKorisnika);
                cmd.Parameters.AddWithValue("@Vestine", item.VestineKorisnika);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int id)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText = "DELETE FROM Korisnik WHERE IdKorisnika=@id";
                cmd.Parameters.AddWithValue("@id", id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Korisnik Get(int id)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText = "SELECT * FROM Korisnik WHERE IdKorisnika=@id";
                cmd.Parameters.AddWithValue("@id", id);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }

                return new Korisnik();
            }
        }

        public List<Korisnik> GetAll()
        {
            List<Korisnik> list = new List<Korisnik>();

            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText = "SELECT * FROM Korisnik";
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(MapKorisnik(reader));
                }

                return list;
            }
        }

        public Korisnik GetByEmail(string email)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText =
                    "SELECT * FROM Korisnik WHERE EmailKorisnika=@email";
                cmd.Parameters.AddWithValue("@email", email);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return MapKorisnik(reader);
                }

                return new Korisnik();
            }
        }

        public bool Update(Korisnik item)
        {
            using (SqlConnection sqlConnection =
                   new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();

                cmd.CommandText =
                    @"UPDATE Korisnik
                      SET NazivKorisnika=@Naziv,
                          EmailKorisnika=@Email,
                          LozinkaHashKorisnika=@LozinkaHash,
                          TipKorisnika=@Tip,
                          OpisKorisnika=@Opis,
                          VestineKorisnika=@Vestine
                      WHERE IdKorisnika=@Id";

                cmd.Parameters.AddWithValue("@Naziv", item.NazivKorisnika);
                cmd.Parameters.AddWithValue("@Email", item.EmailKorisnika);
                cmd.Parameters.AddWithValue("@LozinkaHash", item.LozinkaHashKorisnika);
                cmd.Parameters.AddWithValue("@Tip", item.TipKorisnika);
                cmd.Parameters.AddWithValue("@Opis", item.OpisKorisnika);
                cmd.Parameters.AddWithValue("@Vestine", item.VestineKorisnika);
                cmd.Parameters.AddWithValue("@Id", item.IdKorisnika);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        private Korisnik MapKorisnik(SqlDataReader reader)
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
                DatumRegistracije = reader.GetDateTime(7)
            };
        }
    }
}
>>>>>>> 9869c77bd80c272623a7b08ffa5c0af6860b09d4
