using System;
using UpgradeEnrollment.App.Modules;

namespace UpgradeEnrollment.App
{
	class Program
	{
		static void Main(string[] args)
		{
			Console.WriteLine("UpgradeEnrollment started.");
			var module = new EnrollmentModule();
			module.DeleteEnrollRestrictionByJoin();
			module.InsertEnrollRestriction();
			module.UpdateEnrollKeys();
			module.SelectEnrollmentData();
			// Add more method calls here if you add more logic to EnrollmentModule
		}
	}
}
