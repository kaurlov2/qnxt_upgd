using System;
using Upgrade.Provider.Modules;

namespace Upgrade.Provider
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Upgrade.Provider started.");
            Console.WriteLine("Upgrade.Provider started.");
            var p = new ProviderModule();
            p.RunSelectProviders();
            p.RunInsertLicense();
            p.RunSelectQRuleProgType();
        }
    }
}
