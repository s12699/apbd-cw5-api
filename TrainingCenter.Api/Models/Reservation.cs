using System.ComponentModel.DataAnnotations;

namespace TrainingCenter.Api.Models;

public class Reservation : IValidatableObject
{
    
    public int Id { get; set; }
    
    public int RoomId { get; set; }

    [Required] public string OrganizerName { get; set; } = string.Empty;

    [Required] public string Topic { get; set; } = string.Empty;
    
    public required DateOnly Date { get; set; }
    
    public required TimeOnly StartTime { get; set; }
    
    public required TimeOnly EndTime { get; set; }
    
    public ReservationStatus Status { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {

        if (EndTime <= StartTime)
        {
            yield return new ValidationResult("EndTime must be later than StartTime", [nameof(EndTime)]);
        }
    }
}