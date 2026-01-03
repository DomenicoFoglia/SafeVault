using NUnit.Framework;
using SafeVault.App;

namespace SafeVault.Tests
{
    [TestFixture]
    public class SecurityTests
    {
        private InputProtector _protector;

        [SetUp]
        public void Setup()
        {
            _protector = new InputProtector();
        }

        [Test]
        public void Test_SQLInjection_Prevention()
        {
            // Simuliamo un attacco: l'utente inserisce caratteri per rompere la query SQL
            string maliciousInput = "admin' --";
            string sanitized = _protector.SanitizeUsername(maliciousInput);

            // Verifichiamo che i caratteri pericolosi (' e --) siano stati rimossi
            // Usiamo la nuova sintassi NUnit
            Assert.That(sanitized, Is.EqualTo("admin"));
        }

        [Test]
        public void Test_XSS_Prevention()
        {
            // Simuliamo un attacco: l'utente prova a iniettare uno script malevolo
            string maliciousInput = "<script>alert('Hacked')</script>test@email.com";
            string sanitized = _protector.SanitizeEmail(maliciousInput);

            // Verifichiamo che i tag <script> non siano presenti nel risultato
            Assert.That(sanitized, Does.Not.Contain("<script>"));
        }
    }
}