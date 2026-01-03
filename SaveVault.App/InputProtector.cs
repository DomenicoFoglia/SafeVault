using System.Text.RegularExpressions;
using System.Web;

namespace SafeVault.App
{
    public class InputProtector
    {
        // Rimuove caratteri malevoli dallo username (solo lettere e numeri ammessi)
        public string SanitizeUsername(string username)
        {
            if (string.IsNullOrEmpty(username)) return string.Empty;

            // Regex che tiene solo caratteri alfanumerici
            // Questo previene SQL Injection basate su apici (') e commenti (--)
            return Regex.Replace(username, @"[^a-zA-Z0-9]", "");
        }

        // Sanitizza l'email rimuovendo tag HTML per prevenire XSS
        public string SanitizeEmail(string email)
        {
            if (string.IsNullOrEmpty(email)) return string.Empty;

            // Rimuove tag tipo <script> o <html>
            string clean = Regex.Replace(email, "<.*?>", string.Empty);
            
            // Converte caratteri speciali in entità HTML (es. > diventa &gt;)
            return HttpUtility.HtmlEncode(clean).Trim();
        }
    }
}