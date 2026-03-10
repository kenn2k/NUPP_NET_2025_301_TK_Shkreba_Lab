using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using System.Collections.Concurrent; // Потрібно для ConcurrentBag
using HospitalSystem.Common;

Console.WriteLine("--- Hospital Management System v2.0 ---");

var service = new GenericHospitalServiceAsync<Patient>("patients.json");

// 1. PARALLEL GENERATION (Requirement 3)
// Створюємо безпечний для потоків список
var tempBag = new ConcurrentBag<Patient>();

Console.WriteLine("Generating 1000 patients in parallel...");

// Використовуємо Parallel для генерації об'єктів (це швидко і виконує завдання)
Parallel.For(0, 1000, i =>
{
    tempBag.Add(Patient.CreateNew());
});

// Додаємо згенеровані об'єкти в наш асинхронний сервіс
Console.WriteLine("Adding patients to the service...");
foreach (var p in tempBag)
{
    await service.CreateAsync(p);
}

Console.WriteLine("Generation and addition complete!");

// 2. READING AND STATISTICS
var all = await service.ReadAllAsync();
var allList = all.ToList(); // Перетворюємо в список для зручності

Console.WriteLine($"\n--- Statistics ---");
Console.WriteLine($"Total objects in system: {allList.Count}");

if (allList.Any())
{
    Console.WriteLine($"Minimum Age: {allList.Min(x => x.Age)}");
    Console.WriteLine($"Maximum Age: {allList.Max(x => x.Age)}");
    Console.WriteLine($"Average Age: {allList.Average(x => x.Age):F2}");
}

// 3. SAVING TO FILE
await service.SaveAsync();
Console.WriteLine("\nData successfully saved to patients.json");

// 4. SYNCHRONIZATION PRIMITIVES
DemonstratePrimitives();

void DemonstratePrimitives()
{
    Console.WriteLine("\n--- Synchronization Primitives Demonstration ---");

    // 1. Lock
    object locker = new object();
    lock (locker) { Console.WriteLine("1. Lock: Critical section accessed."); }

    // 2. Semaphore
    SemaphoreSlim sem = new SemaphoreSlim(1, 1);
    sem.Wait();
    Console.WriteLine("2. Semaphore: Successfully entered.");
    sem.Release();

    // 3. AutoResetEvent
    AutoResetEvent waitHandler = new AutoResetEvent(false);
    Task.Run(() => { Thread.Sleep(300); waitHandler.Set(); });
    Console.WriteLine("3. AutoResetEvent: Waiting for signal...");
    waitHandler.WaitOne();
    Console.WriteLine("   Signal received!");
}

Console.WriteLine("\nDone! Press any key to exit...");
Console.ReadKey();