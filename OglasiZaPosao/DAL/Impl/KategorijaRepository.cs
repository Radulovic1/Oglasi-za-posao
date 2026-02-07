using Core.Constant;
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
    public class KategorijaRepository : IKategorijaRepository
    {
        public bool Add(Kategorija item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "INSERT INTO Kategorija(NazivKategorije) VALUES(@NazivKategorije)";

                cmd.Parameters.AddWithValue("@NazivKategorije", item.NazivKategorije);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool Delete(int Id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "DELETE FROM Kategorija WHERE IdKategorije=@x";

                cmd.Parameters.AddWithValue("@x", Id);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Kategorija Get(int id)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM Kategorija WHERE IdKategorije=@x";

                cmd.Parameters.AddWithValue("@x", id);
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Kategorija kategorija = new Kategorija();
                    kategorija.IdKategorije = reader.GetInt32(0);
                    kategorija.NazivKategorije = reader.GetString(1);
                    return kategorija;
                }

                return new Kategorija();
            }
        }

        public List<Kategorija> GetAll()
        {
            List<Kategorija> list = new List<Kategorija>();

            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "SELECT * FROM Kategorija";

                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Kategorija kategorija = new Kategorija();
                    kategorija.IdKategorije = reader.GetInt32(0);
                    kategorija.NazivKategorije = reader.GetString(1);
                    list.Add(kategorija);
                }

                return list;
            }
        }

        public bool Update(Kategorija item)
        {
            using (SqlConnection sqlConnection = new SqlConnection(DataBaseConstant.ConnectionString))
            {
                sqlConnection.Open();
                SqlCommand cmd = sqlConnection.CreateCommand();
                cmd.CommandText = "UPDATE Kategorija SET NazivKategorije=@NazivKategorije WHERE IdKategorije=@IdKategorije";

                cmd.Parameters.AddWithValue("@NazivKategorije", item.NazivKategorije);
                cmd.Parameters.AddWithValue("@IdKategorije", item.IdKategorije);

                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}

