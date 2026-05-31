using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Cinema.Models;
using System.Data.SQLite;

namespace Cinema.Data
{
    public static class FilmRepository
    {
        public static void AddFilm(Films film)
        {
            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = @"
                    INSERT INTO Films (Title, Genre, Duration, AgeRestriction, Description, Rating)
                    VALUES (@title, @genre, @duration, @age, @description, @rating)";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@title", film.Title);
                    command.Parameters.AddWithValue("@genre", film.Genre ?? "");
                    command.Parameters.AddWithValue("@duration", film.Duration);
                    command.Parameters.AddWithValue("@age", film.AgeRestriction ?? "");
                    command.Parameters.AddWithValue("@description", film.Description ?? "");
                    command.Parameters.AddWithValue("@rating", film.Rating);
                    command.ExecuteNonQuery();
                }
            }

        }

        // READ - получить все фильмы
        public static List<Films> GetAllFilms()
        {
            var films = new List<Films>();

            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Films ORDER BY Id";

                using (var command = new SQLiteCommand(sql, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        films.Add(new Films
                        {
                            Id = Convert.ToInt32(reader["Id"]),
                            Title = reader["Title"].ToString(),
                            Genre = reader["Genre"].ToString(),
                            Duration = Convert.ToInt32(reader["Duration"]),
                            AgeRestriction = reader["AgeRestriction"].ToString(),
                            Description = reader["Description"].ToString(),
                            Rating = Convert.ToInt32(reader["Rating"])
                        });
                    }
                }
            }
            return films;
        }

        // READ - получить фильм по ID
        public static Films GetFilmById(int id)
        {
            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = "SELECT * FROM Films WHERE Id = @id";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Films
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                Title = reader["Title"].ToString(),
                                Genre = reader["Genre"].ToString(),
                                Duration = Convert.ToInt32(reader["Duration"]),
                                AgeRestriction = reader["AgeRestriction"].ToString(),
                                Description = reader["Description"].ToString(),
                                Rating = Convert.ToInt32(reader["Rating"])

                            };
                        }
                    }
                }
            }
            return null;
        }

        // UPDATE - обновить фильм
        public static void UpdateFilm(Films film)
        {
            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = @"
                    UPDATE Films 
                    SET Title = @title, Genre = @genre, Duration = @duration, 
                        AgeRestriction = @age, Description = @description
                    WHERE Id = @id";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", film.Id);
                    command.Parameters.AddWithValue("@title", film.Title);
                    command.Parameters.AddWithValue("@genre", film.Genre ?? "");
                    command.Parameters.AddWithValue("@duration", film.Duration);
                    command.Parameters.AddWithValue("@age", film.AgeRestriction ?? "");
                    command.Parameters.AddWithValue("@description", film.Description ?? "");
                    command.Parameters.AddWithValue("@rating", film.Rating);
                    command.ExecuteNonQuery();
                }
            }
        }

        // DELETE - удалить фильм
        public static void DeleteFilm(int id)
        {
            using (var connection = new SQLiteConnection(Database.ConnectionString))
            {
                connection.Open();
                string sql = "DELETE FROM Films WHERE Id = @id";

                using (var command = new SQLiteCommand(sql, connection))
                {
                    command.Parameters.AddWithValue("@id", id);
                    command.ExecuteNonQuery();
                }
            }
        }
    }
}
