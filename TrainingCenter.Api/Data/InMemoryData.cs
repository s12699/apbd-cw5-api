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
    
    public static List<Reservation> Reservations { get; } =
    [
        new Reservation
        {
            Id = 1, RoomId = 2, OrganizerName = "Alan Brohle", Topic = "Introduction to HTTP",
            Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(10, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 2, RoomId = 1, OrganizerName = "John Smith", Topic = "C# Basics Lab",
            Date = new DateOnly(2026, 5, 10), StartTime = new TimeOnly(12, 0), EndTime = new TimeOnly(14, 0),
            Status = ReservationStatus.Planned
        },
        new Reservation
        {
            Id = 3, RoomId = 2, OrganizerName = "Peter Parker", Topic = "Git Workshop",
            Date = new DateOnly(2026, 5, 11), StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(11, 0),
            Status = ReservationStatus.Cancelled
        },
        new Reservation
        {
            Id = 4, RoomId = 3, OrganizerName = "Simour Watterson", Topic = "Thesis Consultation",
            Date = new DateOnly(2026, 5, 12), StartTime = new TimeOnly(15, 0), EndTime = new TimeOnly(16, 0),
            Status = ReservationStatus.Confirmed
        },
        new Reservation
        {
            Id = 5, RoomId = 4, OrganizerName = "Tom Warren", Topic = "Design Thinking Workshop",
            Date = new DateOnly(2026, 6, 2), StartTime = new TimeOnly(10, 0), EndTime = new TimeOnly(13, 0),
            Status = ReservationStatus.Planned
        }
    ];
    
}