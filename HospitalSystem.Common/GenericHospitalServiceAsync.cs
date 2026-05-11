using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.Concurrent;
using HospitalSystem.Common;
using HospitalSystem.Infrastructure; 
using HospitalSystem.Infrastructure.Models; 

Console.WriteLine("--- Hospital Management System v3.0 (EF Core + SQLite) ---");


using var dbContext = new HospitalSystemContext();
var repository = new Repository<PatientModel>(dbContext);


var service = new GenericHospitalServiceAsync<PatientModel>(repository, dbContext);

var tempBag = new ConcurrentBag<PatientModel>();

Console.WriteLine("Generating 1000 patients in parallel for Database...");

Parallel.For(0, 1000, i =>
{
    
    tempBag.Add(new PatientModel
    {
        Name = "Patient_" + Guid.NewGuid().ToString().Substring(0, 5),
        Age = new Random().Next(18, 90),
        Diagnosis = i % 2 == 0 ? "Flu" : "Healthy"
    });
});

Console.WriteLine("Adding patients to the service...");
foreach (var p in tempBag)
{
    await service.CreateAsync(p);
}


Console.WriteLine("Saving data to hospital.db...");
await service.SaveAsync();

Console.WriteLine("Generation and Database update complete!");


var all = await service.ReadAllAsync();
var allList = all.ToList();

Console.WriteLine($"\n--- Database Statistics ---");
Console.WriteLine($"Total objects in DB: {allList.Count}");

if (allList.Any())
{
    Console.WriteLine($"Minimum Age: {allList.Min(x => x.Age)}");
    Console.WriteLine($"Maximum Age: {allList.Max(x => x.Age)}");
    Console.WriteLine($"Average Age: {allList.Average(x => x.Age):F2}");
}


DemonstratePrimitives();

void DemonstratePrimitives()
{
    Console.WriteLine("\n--- Synchronization Primitives Demonstration ---");

    object locker = new object();
    lock (locker) { Console.WriteLine("1. Lock: Critical section accessed."); }

    SemaphoreSlim sem = new SemaphoreSlim(1, 1);
    sem.Wait();
    Console.WriteLine("2. Semaphore: Successfully entered.");
    sem.Release();

    AutoResetEvent waitHandler = new AutoResetEvent(false);
    Task.Run(() => { Thread.Sleep(300); waitHandler.Set(); });
    Console.WriteLine("3. AutoResetEvent: Waiting for signal...");
    waitHandler.WaitOne();
    Console.WriteLine("   Signal received!");
}

Console.WriteLine("\nDone! Press any key to exit...");
Console.ReadKey();