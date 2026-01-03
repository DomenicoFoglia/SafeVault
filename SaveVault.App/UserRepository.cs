using Microsoft.Data.SqlClient;

namespace SaveVault.App
{
    public class UserRepository
    {
        private readonly string _connectionString = "Server=myServer;Database=SafeVaultDB;Trusted_Connection=True;";

        // Metodo per inserimento sicuro
        public void SafeInsertUser(string username, string email)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                string sql = "INSERT INTO Users (Username, Email) VALUES (@Username, @Email)";
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Email", email);
                // connection.Open(); command.ExecuteNonQuery();
            }
        }

        // STEP 3: Metodo di ricerca sicuro (Correzione del bug di concatenazione)
        public void SearchUser(string searchTerm)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                // MAI fare: "WHERE Username = '" + searchTerm + "'"
                string sql = "SELECT * FROM Users WHERE Username = @SearchTerm";
                var command = new SqlCommand(sql, connection);
                command.Parameters.AddWithValue("@SearchTerm", searchTerm);
            }
        }
    }
}