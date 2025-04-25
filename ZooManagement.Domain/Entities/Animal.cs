using ZooManagement.Domain.ValueObjects;
using ZooManagement.Domain.Exceptions;

namespace ZooManagement.Domain.Entities;

/// <summary>
/// Represents an animal in the zoo with its properties and behaviors.
/// </summary>
public class Animal
{
    private const string FutureBirthDateMessage = "Date of birth cannot be in the future.";
    private const string SickAnimalMoveMessage = "Cannot move sick animal {0}.";
    private const string FeedingMessage = "{0} ({1}) is being fed {2}. Yum!";
    private const string HealedMessage = "{0} has been healed.";
    private const string AlreadyHealthyMessage = "{0} is already healthy.";
    private const string AssignedToEnclosureMessage = "{0} assigned to enclosure {1}.";
    private const string RemovedFromEnclosureMessage = "{0} removed from enclosure.";

    /// <summary>
    /// Gets the unique identifier of the animal.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the species of the animal.
    /// </summary>
    public Species Species { get; private set; }

    /// <summary>
    /// Gets the name of the animal.
    /// </summary>
    public AnimalName Name { get; private set; }

    /// <summary>
    /// Gets the date of birth of the animal.
    /// </summary>
    public DateTime DateOfBirth { get; private set; }

    /// <summary>
    /// Gets the sex of the animal.
    /// </summary>
    public Sex Sex { get; private set; }

    /// <summary>
    /// Gets the favorite food of the animal.
    /// </summary>
    public FoodType FavoriteFood { get; private set; }

    /// <summary>
    /// Gets the current health status of the animal.
    /// </summary>
    public AnimalStatus Status { get; private set; }

    /// <summary>
    /// Gets the ID of the enclosure where the animal is currently located.
    /// </summary>
    public Guid? CurrentEnclosureId { get; private set; }

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private Animal() { }

    /// <summary>
    /// Creates a new animal with the specified properties.
    /// </summary>
    /// <param name="species">The species of the animal.</param>
    /// <param name="name">The name of the animal.</param>
    /// <param name="dateOfBirth">The date of birth of the animal.</param>
    /// <param name="sex">The sex of the animal.</param>
    /// <param name="favoriteFood">The favorite food of the animal.</param>
    /// <returns>A new instance of Animal.</returns>
    /// <exception cref="DomainException">Thrown when the date of birth is in the future.</exception>
    public static Animal Create(Species species, AnimalName name, DateTime dateOfBirth, Sex sex, FoodType favoriteFood)
    {
        if (dateOfBirth > DateTime.UtcNow)
            throw new DomainException(FutureBirthDateMessage);

        return new Animal
        {
            Id = Guid.NewGuid(),
            Species = species,
            Name = name,
            DateOfBirth = dateOfBirth,
            Sex = sex,
            FavoriteFood = favoriteFood,
            Status = AnimalStatus.Healthy,
            CurrentEnclosureId = null
        };
    }

    /// <summary>
    /// Feeds the animal with the specified food.
    /// </summary>
    /// <param name="food">The type of food to feed the animal.</param>
    public void Feed(FoodType food)
    {
        Console.WriteLine(string.Format(FeedingMessage, Name.Value, Species.Value, food.Value));
    }

    /// <summary>
    /// Heals the animal if it is sick.
    /// </summary>
    public void Heal()
    {
        if (Status == AnimalStatus.Sick)
        {
            Status = AnimalStatus.Healthy;
            Console.WriteLine(string.Format(HealedMessage, Name.Value));
        }
        else
        {
            Console.WriteLine(string.Format(AlreadyHealthyMessage, Name.Value));
        }
    }

    /// <summary>
    /// Assigns the animal to a specific enclosure.
    /// </summary>
    /// <param name="enclosureId">The ID of the enclosure to assign the animal to.</param>
    /// <exception cref="DomainException">Thrown when trying to move a sick animal.</exception>
    internal void AssignToEnclosure(Guid enclosureId)
    {
        if (CurrentEnclosureId.HasValue && CurrentEnclosureId.Value == enclosureId) 
            return;

        if (Status == AnimalStatus.Sick)
            throw new DomainException(string.Format(SickAnimalMoveMessage, Name.Value));

        CurrentEnclosureId = enclosureId;
        Console.WriteLine(string.Format(AssignedToEnclosureMessage, Name.Value, enclosureId));
    }

    /// <summary>
    /// Removes the animal from its current enclosure.
    /// </summary>
    internal void RemoveFromEnclosure()
    {
        CurrentEnclosureId = null;
        Console.WriteLine(string.Format(RemovedFromEnclosureMessage, Name.Value));
    }
}
