using System.Web;

namespace SafeVault.App
{
    public class OutputService
    {
        // STEP 3: Correzione XSS. 
        // Questa funzione prende il testo "sporco" e lo converte in formato sicuro per il web.
        public string FormatUserContent(string rawInput)
        {
            if (string.IsNullOrEmpty(rawInput)) return string.Empty;

            // Trasforma i caratteri pericolosi (es. < >) in entità HTML sicure.
            // Esempio: <script> diventa &lt;script&gt;
            return HttpUtility.HtmlEncode(rawInput);
        }
    }
}