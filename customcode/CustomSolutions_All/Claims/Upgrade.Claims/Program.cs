using System;
using Upgrade.Claims.Modules;

namespace Upgrade.Claims
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Upgrade.Claims started.");
            var module = new ClaimsModule();
            // Use available methods:
            module.RunSelectClaims();
            ClaimsModule.RunInsertLongClaimAttribute();
            module.RunDualClaims();
        }
    }
}
