using Microsoft.AspNet.Identity; // <--- This contains the decryption/verification engine
using Microsoft.AspNet.Identity.Owin;
using System;
using System.Linq;
using System.Threading.Tasks;
using TARF_System.Models;

namespace TARF_System.Controllers
{
    internal static class SignInManager
    {
        private static CMIdentityDB_DevEntities db = new CMIdentityDB_DevEntities();

        // This is the official utility manager that handles ASP.NET identity hashes
        private static PasswordHasher cryptoEngine = new PasswordHasher();

        internal static async Task<SignInStatus> PasswordSignInAsync(string username, string password, bool rememberMe, bool shouldLockout)
        {
            return await Task.Run(() =>
            {
                string cleanEmail = username.Trim();

                // 1. Locate the user by their email address first
                var user = db.AspNetUsers.FirstOrDefault(x => x.Email.Equals(cleanEmail, StringComparison.OrdinalIgnoreCase));

                if (user == null)
                {
                    return SignInStatus.Failure;
                }

                // 2. Pass the stored database hash and the raw typed text password into the verifier
                var verificationResult = cryptoEngine.VerifyHashedPassword(user.PasswordHash, password);

                // 3. If the math matches, let them straight through!
                if (verificationResult == PasswordVerificationResult.Success)
                {
                    return SignInStatus.Success;
                }

                return SignInStatus.Failure;
            });
        }
    }
}