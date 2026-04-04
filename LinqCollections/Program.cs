using LinqCollections.Services;

Service svc = new Service();
svc.AddPatients();

bool running = true;

while (running)
{
    Console.WriteLine("\n----------Menu----------");
    Console.WriteLine("  1.  List all patients");
    Console.WriteLine("  2.  Get patient by ID");
    Console.WriteLine("  3.  Delete patient");
    Console.WriteLine("  4.  Update patient");
    Console.WriteLine("  5.  Filter by age");
    Console.WriteLine("  6.  Filter by age");
    Console.WriteLine("  7.  List patient names");
    Console.WriteLine("  8.  Order by age");
    Console.WriteLine("  9.  Group by pet race");
    Console.WriteLine("  10. First / FirstOrDefault examples");
    Console.WriteLine("  11. Any / All / Count examples");
    Console.WriteLine("  12. Chained query example");
    Console.WriteLine("  13. Youngest and oldest patient");
    Console.WriteLine("  14. Count pets by race");
    Console.WriteLine("  15. Check unknown breed");
    Console.WriteLine("  16. Names uppercase & alphabetical");
    Console.WriteLine("  0.  Exit");
    Console.Write("  Select an option: ");

    string input = Console.ReadLine();

    Console.WriteLine();

    switch (input)
    {
        case "1":
            svc.ListPatients();
            break;
        case "2":
            Console.Write("Enter patient ID: ");
            if (int.TryParse(Console.ReadLine(), out int searchId))
                svc.GetPatientById(searchId);
            else
                Console.WriteLine("Invalid ID.");
            break;
        case "3":
            Console.Write("Enter patient ID to delete: ");
            if (int.TryParse(Console.ReadLine(), out int deleteId))
                svc.DeletePatient(deleteId);
            else
                Console.WriteLine("Invalid ID.");
            break;
        case "4":
            Console.Write("Enter patient ID to update: ");
            if (int.TryParse(Console.ReadLine(), out int updateId))
            {
                Console.Write("New name: ");
                string name = Console.ReadLine();
                Console.Write("New age: ");
                int.TryParse(Console.ReadLine(), out int age);
                Console.Write("New symptoms: ");
                string symptoms = Console.ReadLine();
                Console.Write("Pet name: ");
                string petName = Console.ReadLine();
                Console.Write("Pet race: ");
                string petRace = Console.ReadLine();
                svc.UpdatePatient(updateId, new LinqCollections.Models.Patient(
                    updateId, name, age, symptoms,
                    new LinqCollections.Models.Pet(petName, petRace)));
            }
            else
                Console.WriteLine("Invalid ID.");
            break;
        case "5":
            Console.Write("Minimum age: ");
            if (int.TryParse(Console.ReadLine(), out int minAge5))
                svc.FilterByAgeMethodSyntax(minAge5);
            else
                Console.WriteLine("Invalid age.");
            break;
        case "6":
            Console.Write("Minimum age: ");
            if (int.TryParse(Console.ReadLine(), out int minAge6))
                svc.FilterByAgeQuerySyntax(minAge6);
            else
                Console.WriteLine("Invalid age.");
            break;
        case "7":
            svc.ListPatientNames();
            break;
        case "8":
            svc.OrderByAge();
            break;
        case "9":
            svc.GroupByPetRace();
            break;
        case "10":
            svc.FirstPatientExamples();
            break;
        case "11":
            svc.AnyAllCountExamples();
            break;
        case "12":
            svc.ChainedQueryExample();
            break;
        case "13":
            svc.YoungestAndOldest();
            break;
        case "14":
            svc.CountPetsByRace();
            break;
        case "15":
            svc.CheckUnknownBreed();
            break;
        case "16":
            svc.NamesUppercaseAlphabetical();
            break;
        case "0":
            running = false;
            Console.WriteLine("Goodbye!");
            break;
        default:
            Console.WriteLine("Invalid option, please try again.");
            break;
    }
}