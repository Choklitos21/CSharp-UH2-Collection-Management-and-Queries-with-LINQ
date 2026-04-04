namespace LinqCollections.Models;

public class Pet
{
    public string PetName { get; set; }
    public string Race { get; set; }

    public Pet(string petName, string race)
    {
        PetName = petName;
        Race = race;
    }
}