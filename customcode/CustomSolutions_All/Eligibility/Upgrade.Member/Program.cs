using System;
using Upgrade.Member.Modules;

namespace Upgrade.Member
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Upgrade.Member started.");
            var m = new MembersModule();
            // Use available methods:
            m.RunFailSelectMemberEthnicid();
            m.RunUpdateStatusActiveForEntities();
            m.RunUpdateEthnicidFromEthnicity();
        }
    }
}
