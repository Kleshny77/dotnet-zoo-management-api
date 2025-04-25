using ZooManagement.Domain.ValueObjects;
using ZooManagement.Domain.Exceptions;

namespace ZooManagement.Domain.Entities;

/// <summary>
/// Represents an enclosure in the zoo where animals are kept.
/// </summary>
public class Enclosure
{
    private const string InvalidSizeMessage = "Size and capacity must be positive.";
    private const string EnclosureFullMessage = "Enclosure {0} ({1}) is full.";
    private const string IncompatibleTypeMessage = "Enclosure type {0} cannot accommodate species {1}.";
    private const string AnimalAddedMessage = "Animal {0} added to enclosure {1}. Current count: {2}";
    private const string AnimalRemovedMessage = "Animal {0} removed from enclosure {1}. Current count: {2}";
    private const string CleaningMessage = "Enclosure {0} ({1}) is being cleaned.";

    /// <summary>
    /// Gets the unique identifier of the enclosure.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the type of the enclosure.
    /// </summary>
    public EnclosureType Type { get; private set; }

    /// <summary>
    /// Gets the size of the enclosure in square meters.
    /// </summary>
    public int Size { get; private set; }

    /// <summary>
    /// Gets the maximum number of animals that can be accommodated in the enclosure.
    /// </summary>
    public int MaxCapacity { get; private set; }

    /// <summary>
    /// Gets the list of animal IDs currently in the enclosure.
    /// </summary>
    public List<Guid> AnimalIds { get; private set; } = new List<Guid>();

    /// <summary>
    /// Gets the current number of animals in the enclosure.
    /// </summary>
    public int CurrentAnimalCount => AnimalIds.Count;

    /// <summary>
    /// Gets a value indicating whether the enclosure is at maximum capacity.
    /// </summary>
    public bool IsFull => CurrentAnimalCount >= MaxCapacity;

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private Enclosure() { }

    /// <summary>
    /// Creates a new enclosure with the specified properties.
    /// </summary>
    /// <param name="type">The type of the enclosure.</param>
    /// <param name="size">The size of the enclosure in square meters.</param>
    /// <param name="maxCapacity">The maximum number of animals that can be accommodated.</param>
    /// <returns>A new instance of Enclosure.</returns>
    /// <exception cref="DomainException">Thrown when size or capacity is not positive.</exception>
    public static Enclosure Create(EnclosureType type, int size, int maxCapacity)
    {
        if (size <= 0 || maxCapacity <= 0)
            throw new DomainException(InvalidSizeMessage);

        return new Enclosure
        {
            Id = Guid.NewGuid(),
            Type = type,
            Size = size,
            MaxCapacity = maxCapacity
        };
    }

    /// <summary>
    /// Adds an animal to the enclosure.
    /// </summary>
    /// <param name="animal">The animal to add.</param>
    /// <exception cref="EnclosureFullException">Thrown when the enclosure is at maximum capacity.</exception>
    /// <exception cref="IncompatibleAnimalTypeException">Thrown when the animal type is not compatible with the enclosure type.</exception>
    public void AddAnimal(Animal animal)
    {
        if (IsFull)
            throw new EnclosureFullException(string.Format(EnclosureFullMessage, Id, Type));

        if (!CanAccommodate(animal.Species))
            throw new IncompatibleAnimalTypeException(string.Format(IncompatibleTypeMessage, Type, animal.Species.Value));

        if (AnimalIds.Contains(animal.Id)) 
            return;

        AnimalIds.Add(animal.Id);
        animal.AssignToEnclosure(Id);
        Console.WriteLine(string.Format(AnimalAddedMessage, animal.Name.Value, Id, CurrentAnimalCount));
    }

    /// <summary>
    /// Removes an animal from the enclosure.
    /// </summary>
    /// <param name="animal">The animal to remove.</param>
    public void RemoveAnimal(Animal animal)
    {
        if (AnimalIds.Remove(animal.Id))
        {
            animal.RemoveFromEnclosure();
            Console.WriteLine(string.Format(AnimalRemovedMessage, animal.Name.Value, Id, CurrentAnimalCount));
        }
    }

    /// <summary>
    /// Determines whether the enclosure can accommodate an animal of the specified species.
    /// </summary>
    /// <param name="species">The species to check.</param>
    /// <returns>True if the species is compatible with the enclosure type; otherwise, false.</returns>
    public bool CanAccommodate(Species species)
    {
        return Type switch
        {
            EnclosureType.Predator => species.Value.Contains("Lion") || species.Value.Contains("Tiger"),
            EnclosureType.Herbivore => species.Value.Contains("Zebra") || species.Value.Contains("Giraffe"),
            EnclosureType.Avian => species.Value.Contains("Eagle") || species.Value.Contains("Parrot"),
            EnclosureType.Aquarium => species.Value.Contains("Fish") || species.Value.Contains("Shark"),
            _ => false
        };
    }

    /// <summary>
    /// Performs cleaning of the enclosure.
    /// </summary>
    public void Clean()
    {
        Console.WriteLine(string.Format(CleaningMessage, Id, Type));
    }
}

