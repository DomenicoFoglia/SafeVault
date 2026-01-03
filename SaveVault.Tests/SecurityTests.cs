// Aggiungi questi test in SafeVault.Tests/SecurityTests.cs
using NUnit.Framework;
using SafeVault.App;

namespace SafeVault.Tests
{
    [TestFixture]
    public class AuthTests
    {
        private AuthService _authService;
        private AccessControl _accessControl;

        [SetUp]
        public void Setup()
        {
            _authService = new AuthService();
            _accessControl = new AccessControl();
        }

        [Test]
        public void Test_PasswordHashing_ShouldNotStorePlainText()
        {
            string password = "PasswordSicura123!";
            string hash = _authService.HashPassword(password);

            // Verifica che l'hash sia diverso dalla password originale
            Assert.That(hash, Is.Not.EqualTo(password));
            // Verifica che il login funzioni con l'hash generato
            Assert.That(_authService.VerifyLogin(password, hash), Is.True);
        }

        [Test]
        public void Test_UnauthorizedAccess_ToAdminDashboard()
        {
            // Simuliamo un utente con ruolo semplice
            string result = _accessControl.GetAdminDashboard("User");

            // Verifichiamo che l'accesso venga negato
            Assert.That(result, Does.Contain("Accesso Negato"));
        }

        [Test]
        public void Test_AuthorizedAccess_ToAdminDashboard()
        {
            // Simuliamo un utente con ruolo Admin
            string result = _accessControl.GetAdminDashboard("Admin");

            // Verifichiamo che l'accesso sia concesso
            Assert.That(result, Does.Contain("Benvenuto"));
        }
    }
}