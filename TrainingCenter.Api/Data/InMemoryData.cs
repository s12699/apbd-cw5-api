using TrainingCenter.Api.Models;

namespace TrainingCenter.Api.Data;

public static class InMemoryData
{
    
    public static List<Room> Rooms { get; } =
    [
        new Room { Id = 1, Name = "Lab 101", BuildingCode = "A", Floor = 1, Capacity = 16, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Lecture Hall 110", BuildingCode = "A", Floor = 1, Capacity = 80, HasProjector = true, IsActive = true },
        new Room { Id = 3, Name = "Consultation Room 12", BuildingCode = "B", Floor = 0, Capacity = 6, HasProjector = false, IsActive = true },
        new Room { Id = 4, Name = "Workshop 205", BuildingCode = "B", Floor = 2, Capacity = 30, HasProjector = false, IsActive = true },
        new Room { Id = 5, Name = "Lab 301", BuildingCode = "C", Floor = 3, Capacity = 24, HasProjector = true, IsActive = false }
    ];
    
}