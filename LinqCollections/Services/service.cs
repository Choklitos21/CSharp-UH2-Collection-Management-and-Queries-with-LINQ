using LinqCollections.Models;

namespace LinqCollections.Services;

public class service
{
    private List<Patient> _patients = new List<Patient>();
    private Dictionary<int, Patient> _patientsDictionary= new Dictionary<int, Patient>();

    public void addPatients()
    {
        _patients.Add(new Patient(1,  "Valentina Ríos",   28, "Vomiting and lethargy",         new Pet("Luna",  "Labrador")));
        _patients.Add(new Patient(2,  "Andrés Herrera",   45, "Persistent cough",              new Pet("Rocky", "Bulldog")));
        _patients.Add(new Patient(3,  "Camila Mendoza",   33, "Loss of appetite",              new Pet("Michi", "")));
        _patients.Add(new Patient(4,  "Diego Salazar",    19, "Skin rash and itching",         new Pet("Thor",  "German Shepherd")));
        _patients.Add(new Patient(5,  "Luisa Fernández",  52, "Eye discharge and sneezing",    new Pet("Coco",  "Persian")));
        _patients.Add(new Patient(6,  "Sebastián Castro", 37, "Limping and joint pain",        new Pet("Max",   "Golden Retriever")));
        _patients.Add(new Patient(7,  "Mariana Ospina",   24, "Excessive scratching",          new Pet("Nina",  "")));
        _patients.Add(new Patient(8,  "Felipe Vargas",    61, "Diarrhea and dehydration",      new Pet("Toby",  "Unknown breed")));
        _patients.Add(new Patient(9,  "Natalia Gómez",    41, "Hair loss and dry skin",        new Pet("Perla", "Angora")));
        _patients.Add(new Patient(10, "Jorge Ramírez",    29, "Fever and loss of appetite",    new Pet("Bruno", "")));

        _patientsDictionary = _patients.ToDictionary(p => p.Id, p => p);
    }

    public void listPatients()
    {
        foreach (Patient patient in _patients)
        {
            Console.WriteLine($@"
                Patient
                id: {patient.Id}
                Name: {patient.Name}
                Age: {patient.Age}
                Symptoms: {patient.Symptoms}
                ---PET---
                Pet name: {patient.Pet.PetName}
                Race: {patient.Pet.Race}");
        }
    }

    public void deletePatient(int id)
    {
        int removed = _patients.RemoveAll(p => p.Id == id);
        _patientsDictionary.Remove(id);

        if (removed > 0)
        {
            Console.WriteLine("Patient removed!");
            return;
        }

        Console.WriteLine("No patient found");
    }

    public void updatePatient(int id)
    {
        int index = _patients.FindIndex(p => p.Id == id);
    
        if (index == -1)
        {
            Console.WriteLine("Patient not found");
            return;
        }

        Console.WriteLine(@"
            That patient will be update for this new one:
            Patient
            id: 999
            Name: Awo
            Age: 99
            Symptoms: beri muy awo
            ---PET---
            Pet name: Pikachu
            Race: Electric");

        Patient updatedPatient = new Patient(999, "Awo", 29, "beri muy awo", new Pet("Pikachu", "Electric"));
        
        _patients[index] = updatedPatient;
        _patientsDictionary[id] = updatedPatient;
    }
}