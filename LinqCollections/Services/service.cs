using LinqCollections.Models;

namespace LinqCollections.Services;

public class Service
{
    private List<Patient> _patients = new List<Patient>();
    private Dictionary<int, Patient> _patientsDictionary = new Dictionary<int, Patient>();

    public void AddPatients()
    {
        _patients.Add(new Patient(1,  "Valentina Ríos",   28, "Vomiting and lethargy",       new Pet("Luna",  "Labrador")));
        _patients.Add(new Patient(2,  "Andrés Herrera",   45, "Persistent cough",            new Pet("Rocky", "Bulldog")));
        _patients.Add(new Patient(3,  "Camila Mendoza",   33, "Loss of appetite",            new Pet("Michi", "")));
        _patients.Add(new Patient(4,  "Diego Salazar",    19, "Skin rash and itching",       new Pet("Thor",  "German Shepherd")));
        _patients.Add(new Patient(5,  "Luisa Fernández",  52, "Eye discharge and sneezing",  new Pet("Coco",  "Persian")));
        _patients.Add(new Patient(6,  "Sebastián Castro", 37, "Limping and joint pain",      new Pet("Max",   "Golden Retriever")));
        _patients.Add(new Patient(7,  "Mariana Ospina",   24, "Excessive scratching",        new Pet("Nina",  "")));
        _patients.Add(new Patient(8,  "Felipe Vargas",    61, "Diarrhea and dehydration",    new Pet("Toby",  "Unknown breed")));
        _patients.Add(new Patient(9,  "Natalia Gómez",    41, "Hair loss and dry skin",      new Pet("Perla", "Angora")));
        _patients.Add(new Patient(10, "Jorge Ramírez",    29, "Fever and loss of appetite",  new Pet("Bruno", "")));

        _patientsDictionary = _patients.ToDictionary(p => p.Id, p => p);
    }

    public void ListPatients()
    {
        foreach (Patient patient in _patients)
        {
            Console.WriteLine($@"
                Patient
                Id:       {patient.Id}
                Name:     {patient.Name}
                Age:      {patient.Age}
                Symptoms: {patient.Symptoms}
                ---PET---
                Pet name: {patient.Pet.PetName}
                Race:     {patient.Pet.Race}");
        }
    }

    public void GetPatientById(int id)
    {
        if (_patientsDictionary.TryGetValue(id, out Patient found))
            Console.WriteLine($"Found: {found.Name} | Pet: {found.Pet.PetName} ({found.Pet.Race})");
        else
            Console.WriteLine($"No patient found with ID {id}");
    }

    public void DeletePatient(int id)
    {
        int removed = _patients.RemoveAll(p => p.Id == id);
        _patientsDictionary.Remove(id);

        Console.WriteLine(removed > 0 ? "Patient removed!" : "No patient found.");
    }

    public void UpdatePatient(int id, Patient updatedPatient)
    {
        int index = _patients.FindIndex(p => p.Id == id);

        if (index == -1)
        {
            Console.WriteLine("Patient not found.");
            return;
        }

        _patients[index] = updatedPatient;
        _patientsDictionary[id] = updatedPatient;
        Console.WriteLine($"Patient {id} updated successfully.");
    }

    public void FilterByAgeMethodSyntax(int minAge)
    {
        List<Patient> result = _patients
            .Where(p => p.Age > minAge)
            .ToList();

        Console.WriteLine($"\n-- Patients older than {minAge} (method syntax) --");
        foreach (var p in result)
            Console.WriteLine($"  {p.Name} | Age: {p.Age}");
    }

    public void FilterByAgeQuerySyntax(int minAge)
    {
        var result = from p in _patients
                     where p.Age > minAge
                     select p;

        Console.WriteLine($"\n-- Patients older than {minAge} (query syntax) --");
        foreach (var p in result)
            Console.WriteLine($"  {p.Name} | Age: {p.Age}");
    }

    public void ListPatientNames()
    {
        List<string> names = _patients
            .Select(p => p.Name)
            .ToList();

        Console.WriteLine("\n-- Patient names --");
        foreach (var name in names)
            Console.WriteLine($"  {name}");
    }

    public void OrderByAge()
    {
        var ascending  = _patients.OrderBy(p => p.Age);
        var descending = _patients.OrderByDescending(p => p.Age);

        Console.WriteLine("\n-- Ordered by age ascending --");
        foreach (var p in ascending)
            Console.WriteLine($"  {p.Name} | Age: {p.Age}");

        Console.WriteLine("\n-- Ordered by age descending --");
        foreach (var p in descending)
            Console.WriteLine($"  {p.Name} | Age: {p.Age}");
    }

    public void GroupByPetRace()
    {
        var groups = _patients.GroupBy(p => p.Pet.Race);

        Console.WriteLine("\n-- Patients grouped by pet race --");
        foreach (var group in groups)
        {
            Console.WriteLine($"  Race: '{group.Key}'");
            foreach (var p in group)
                Console.WriteLine($"    - {p.Name} | Pet: {p.Pet.PetName}");
        }
    }

    public void FirstPatientExamples()
    {
        Patient first  = _patients.First();
        Patient? older = _patients.FirstOrDefault(p => p.Age > 100);

        Console.WriteLine($"\n-- First patient: {first.Name}");
        Console.WriteLine($"-- Patient older than 100: {older?.Name ?? "none found"}");
    }

    public void AnyAllCountExamples()
    {
        bool anyUnknownBreed = _patients.Any(p => p.Pet.Race == "");
        bool allHaveSymptoms = _patients.All(p => !string.IsNullOrEmpty(p.Symptoms));
        int totalPatients    = _patients.Count();
        int patientsOver40   = _patients.Count(p => p.Age > 40);

        Console.WriteLine($"\n-- Any patient with unknown breed: {anyUnknownBreed}");
        Console.WriteLine($"-- All patients have symptoms:     {allHaveSymptoms}");
        Console.WriteLine($"-- Total patients:                 {totalPatients}");
        Console.WriteLine($"-- Patients over 40:               {patientsOver40}");
    }

    public void ChainedQueryExample()
    {
        var result = _patients
            .Where(p => p.Pet.Race == "Labrador" || p.Pet.Race == "Bulldog")
            .OrderBy(p => p.Age)
            .Select(p => new { p.Name, p.Age, p.Pet.PetName, p.Pet.Race });

        Console.WriteLine("\n-- Labrador/Bulldog owners ordered by age --");
        foreach (var item in result)
            Console.WriteLine($"  {item.Name} | Age: {item.Age} | Pet: {item.PetName} ({item.Race})");
    }

    public void YoungestAndOldest()
    {
        Patient youngest = _patients.OrderBy(p => p.Age).First();
        Patient oldest   = _patients.OrderByDescending(p => p.Age).First();

        Console.WriteLine($"\n-- Youngest: {youngest.Name} | Age: {youngest.Age}");
        Console.WriteLine($"-- Oldest:   {oldest.Name} | Age: {oldest.Age}");
    }

    public void CountPetsByRace()
    {
        var counts = _patients
            .GroupBy(p => p.Pet.Race)
            .Select(g => new { Race = g.Key, Count = g.Count() });

        Console.WriteLine("\n-- Pets count by race --");
        foreach (var item in counts)
            Console.WriteLine($"  '{item.Race}': {item.Count}");
    }

    public void CheckUnknownBreed()
    {
        bool exists = _patients.Any(p => string.IsNullOrEmpty(p.Pet.Race));
        Console.WriteLine($"\n-- Any pet with no breed defined: {exists}");
    }

    public void NamesUppercaseAlphabetical()
    {
        List<string> names = _patients
            .Select(p => p.Name.ToUpper())
            .OrderBy(name => name)
            .ToList();

        Console.WriteLine("\n-- Patient names uppercase & alphabetical --");
        foreach (var name in names)
            Console.WriteLine($"  {name}");
    }
}