# SafeVault - Security and Authentication Project

Questo repository contiene l'implementazione del progetto **SafeVault**, focalizzato sulla sicurezza del software, l'autenticazione e la protezione dei dati in ambiente .NET 10.

## 📌 Descrizione del Progetto
L'obiettivo di SafeVault è dimostrare l'applicazione di pratiche di *secure coding* per proteggere un'applicazione da vulnerabilità comuni e gestire gli accessi in modo sicuro.

## 🚀 Funzionalità Implementate

### 1. Protezione dei Dati e Validazione (Attività 1)
- **Sanitizzazione Input**: Utilizzo di Regex per pulire gli username e prevenire l'inserimento di caratteri pericolosi.
- **Prevenzione SQL Injection**: Implementazione di query parametrizzate tramite `Microsoft.Data.SqlClient` per eliminare il rischio di iniezione di codice SQL.

### 2. Autenticazione e Autorizzazione (Attività 2)
- **Password Hashing**: Utilizzo della libreria `BCrypt.Net` per l'hashing sicuro delle password (salvataggio non in chiaro).
- **Role-Based Access Control (RBAC)**: Sistema di autorizzazione che distingue tra utenti `User` e `Admin`, limitando l'accesso a funzionalità sensibili.

### 3. Security Audit e Debugging (Attività 3)
- **Risoluzione Vulnerabilità XSS**: Implementazione di `OutputService` che utilizza `HttpUtility.HtmlEncode` per neutralizzare script malevoli nell'output.
- **Refactoring Sicuro**: Correzione di query di ricerca precedentemente vulnerabili.

## 🛠️ Analisi delle Vulnerabilità e Correzioni
Durante lo sviluppo sono state identificate e risolte le seguenti criticità:
- **SQLi**: Le query che utilizzavano la concatenazione di stringhe sono state sostituite con istruzioni parametrizzate.
- **XSS**: Gli input generati dagli utenti sono ora encodati in HTML prima della visualizzazione, impedendo l'esecuzione di script nel browser.
- **Collaborazione AI**: Microsoft Copilot è stato utilizzato per generare i pattern di validazione, suggerire le migliori librerie di hashing (BCrypt) e strutturare i test di sicurezza NUnit.

## 🧪 Test di Sicurezza
Il progetto include una suite di test automatizzati che verificano:
- Efficacia della sanitizzazione.
- Correttezza del login con password hashate.
- Blocco degli accessi non autorizzati.
- Validità dell'encoding anti-XSS.

**Risultato finale dei test:** `3/3 Passed`.