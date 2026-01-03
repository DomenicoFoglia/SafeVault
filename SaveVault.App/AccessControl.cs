// SafeVault.App/AccessControl.cs
using System.Collections.Generic;

namespace SafeVault.App
{
    public class AccessControl
    {
        // Simulazione di una dashboard amministrativa
        public string GetAdminDashboard(string userRole)
        {
            // Passo 3: Restringe l'accesso in base al ruolo
            if (userRole == "Admin")
            {
                return "Benvenuto nella Admin Dashboard. Accesso ai dati finanziari concesso.";
            }
            
            return "Accesso Negato: Permessi insufficienti.";
        }
    }
}