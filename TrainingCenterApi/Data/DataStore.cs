using TrainingCenterApi.Models;

namespace TrainingCenterApi.Data;

public static class DataStore
{
    public static List<Room> Rooms { get; set; } = new List<Room>
    {
        new Room { Id = 1, Name = "Lab 204", BuildingCode = "B", Floor = 2, Capacity = 24, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Conf Room A", BuildingCode = "A", Floor = 1, Capacity = 10, HasProjector = false, IsActive = true }
    };

    public static List<Reservation> Reservations { get; set; } = new List<Reservation>();
}