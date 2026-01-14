using System;
using UpgradeQNXT.App.Modules;

namespace UpgradeQNXT.App
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("UpgradeQNXT started.");
			var module = new ClaimModule();
			module.UpdateClaimStatusToPend();
			module.UpdateClaimEditStatusToPend();
			// Add more method calls here if you add more logic to ClaimModule
		}
	}
}
