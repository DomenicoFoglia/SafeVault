using System;
using Microsoft.Data.SqlClient;

namespace SafeVault.App
{
    public class UserRepository
    {
        // Stringa di connessione fittizia per l'esercizio
        private readonly string _connectionString = "Server=myServer;Database=SafeVaultDB;Trusted_Connection=True;";

        public void SafeInsertUser(string username, string email)
        {
            // L'uso di 'using' garantisce che la connessione venga chiusa correttamente (Disponibilità)
            using (var connection = new SqlConnection(_connectionString))
            {
                // QUERY PARAMETRIZZATA: Usiamo @Username e @Email come segnaposto.
                // Questo impedisce all'attaccante di 'uscire' dalla stringa e iniettare comandi SQL.
                string sql = "INSERT INTO Users (Username, Email) VALUES (@Username, @Email)";
                
                var command = new SqlCommand(sql, connection);
                
                // Assegnazione esplicita dei parametri
                command.Parameters.AddWithValue("@Username", username);
                command.Parameters.AddWithValue("@Email", email);

                // Nota: In un ambiente reale qui faremmo connection.Open() e ExecuteNonQuery()
                // Per l'esercizio di coding sicuro, l'importante è la struttura della query.
                Console.WriteLine($"Esecuzione query sicura per l'utente: {username}");
            }
        }
    }
}