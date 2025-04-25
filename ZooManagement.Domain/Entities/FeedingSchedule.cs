using ZooManagement.Domain.ValueObjects;
using ZooManagement.Domain.Exceptions;

namespace ZooManagement.Domain.Entities;

/// <summary>
/// Represents a feeding schedule for an animal in the zoo.
/// </summary>
public class FeedingSchedule
{
    private const string EmptyAnimalIdMessage = "AnimalId cannot be empty for a feeding schedule.";
    private const string PastFeedingTimeMessage = "Feeding time must be in the future.";
    private const string CompletedScheduleChangeMessage = "Cannot change schedule for a completed feeding.";
    private const string ScheduleChangedMessage = "Schedule {0} for animal {1} changed to {2} with food {3}.";
    private const string AlreadyCompletedMessage = "Feeding schedule {0} for animal {1} is already marked as done.";
    private const string MarkedAsCompletedMessage = "Feeding schedule {0} for animal {1} marked as completed at {2}.";

    /// <summary>
    /// Gets the unique identifier of the feeding schedule.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Gets the ID of the animal this schedule is for.
    /// </summary>
    public Guid AnimalId { get; private set; }

    /// <summary>
    /// Gets the scheduled time for feeding.
    /// </summary>
    public DateTime FeedingTime { get; private set; }

    /// <summary>
    /// Gets the type of food to be fed.
    /// </summary>
    public FoodType FoodType { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the feeding has been completed.
    /// </summary>
    public bool IsCompleted { get; private set; }

    /// <summary>
    /// Private constructor for EF Core.
    /// </summary>
    private FeedingSchedule() { }

    /// <summary>
    /// Creates a new feeding schedule.
    /// </summary>
    /// <param name="animalId">The ID of the animal to feed.</param>
    /// <param name="feedingTime">The scheduled time for feeding.</param>
    /// <param name="foodType">The type of food to feed.</param>
    /// <returns>A new instance of FeedingSchedule.</returns>
    /// <exception cref="DomainException">Thrown when animalId is empty or feeding time is in the past.</exception>
    public static FeedingSchedule Create(Guid animalId, DateTime feedingTime, FoodType foodType)
    {
        if (animalId == Guid.Empty)
            throw new DomainException(EmptyAnimalIdMessage);
        if (feedingTime <= DateTime.UtcNow)
            throw new DomainException(PastFeedingTimeMessage);

        return new FeedingSchedule
        {
            Id = Guid.NewGuid(),
            AnimalId = animalId,
            FeedingTime = feedingTime,
            FoodType = foodType,
            IsCompleted = false
        };
    }

    /// <summary>
    /// Changes the feeding schedule.
    /// </summary>
    /// <param name="newFeedingTime">The new scheduled time for feeding.</param>
    /// <param name="newFoodType">The new type of food to feed.</param>
    /// <exception cref="DomainException">Thrown when the schedule is already completed or new feeding time is in the past.</exception>
    public void ChangeSchedule(DateTime newFeedingTime, FoodType newFoodType)
    {
        if (IsCompleted)
            throw new DomainException(CompletedScheduleChangeMessage);
        if (newFeedingTime <= DateTime.UtcNow)
            throw new DomainException(PastFeedingTimeMessage);

        FeedingTime = newFeedingTime;
        FoodType = newFoodType;
        Console.WriteLine(string.Format(ScheduleChangedMessage, Id, AnimalId, FeedingTime, FoodType.Value));
    }

    /// <summary>
    /// Marks the feeding schedule as completed.
    /// </summary>
    public void MarkAsDone()
    {
        if (IsCompleted)
        {
            Console.WriteLine(string.Format(AlreadyCompletedMessage, Id, AnimalId));
            return;
        }

        IsCompleted = true;
        Console.WriteLine(string.Format(MarkedAsCompletedMessage, Id, AnimalId, DateTime.UtcNow));
    }
}
