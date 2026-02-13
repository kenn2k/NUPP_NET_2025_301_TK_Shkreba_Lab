using System;
using System.Linq; 
using HospitalSystem.Common;


Console.WriteLine("Hospital Management System".ToHeader());


var patientService = new GenericHospitalService<Patient>();


Console.WriteLine("\nCreating patients...");

var p1 = new Patient("Sanya", 45);

p1.OnDiagnosisAssigned += (msg) => Console.WriteLine($"{msg}");

var p2 = new Patient("Andrew", 22);


patientService.Create(p1);
patientService.Create(p2);


p1.SetDiagnosis("Cold");


Console.WriteLine("\nReading all patients:");
var allPatients = patientService.ReadAll();
foreach (var p in allPatients)
{
    Console.WriteLine(p.GetSummary());
}


Console.WriteLine("\nUpdating Sanya's information...");

var patientToUpdate = patientService.Read(p1.Id);
if (patientToUpdate != null)
{
    patientToUpdate.Age = 46; 
    patientToUpdate.Name = "Sanya (Updated)";

    
    patientService.Update(patientToUpdate);
    Console.WriteLine("Update successful!");
}


Console.WriteLine("\nDeleting Andrew from system...");
var patientToDelete = patientService.ReadAll().FirstOrDefault(x => x.Name == "Andrew");
if (patientToDelete != null)
{
    patientService.Remove(patientToDelete);
    Console.WriteLine("Patient Andrew removed.");
}


Console.WriteLine("\nFinal list of patients:".ToHeader());
foreach (var p in patientService.ReadAll())
{
    Console.WriteLine(p.GetSummary());
}


Console.WriteLine("");
MedicalEntity.ShowTotal();

Console.WriteLine("\nPress any key to exit...");
Console.ReadKey();