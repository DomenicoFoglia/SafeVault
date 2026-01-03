using NUnit.Framework;
using SafeVault.App;

namespace SafeVault.Tests
{
    [TestFixture]
    public class FinalSecurityTests
    {
        private InputProtector _protector;
        private AuthService _authService;
        private AccessControl _accessControl;
        private OutputService _outputService;

        [SetUp]
        public void Setup()
        {
            _protector = new InputProtector();
            _authService = new AuthService();
            _accessControl = new AccessControl();
            _outputService = new OutputService();
        }

        // --- TEST PARTE 1: Validazione Input ---
        [Test]
        public void Test_Sanitization_RemovesSpecialChars()
        {
            string input = "admin'--";
            Assert.That(_protector.SanitizeUsername(input), Is.EqualTo("admin"));
        }

        // --- TEST PARTE 2: Autenticazione & Hashing ---
        [Test]
        public void Test_Auth_PasswordIsHashed()
        {
            string pwd = "myPassword123";
            string hash = _authService.HashPassword(pwd);
            Assert.That(hash, Is.Not.EqualTo(pwd));
            Assert.That(_authService.VerifyLogin(pwd, hash), Is.True);
        }

        // --- TEST PARTE 3: Debugging XSS (Encoding) ---
        [Test]
        public void Test_XSS_OutputEncoding()
        {
            // Simuliamo un input malevolo che è riuscito a entrare nel sistema
            string maliciousInput = "<script>alert('hack')</script>";
            
            // Verifichiamo che l'output sia codificato e quindi INNOCUO
            string result = _outputService.FormatUserContent(maliciousInput);
            
            Assert.That(result, Does.Not.Contain("<script>"));
            Assert.That(result, Is.EqualTo("&lt;script&gt;alert(&#39;hack&#39;)&lt;/script&gt;"));
        }
    }
}