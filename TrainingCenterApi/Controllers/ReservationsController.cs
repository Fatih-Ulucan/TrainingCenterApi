using Microsoft.AspNetCore.Mvc;
using TrainingCenterApi.Data;
using TrainingCenterApi.Models;

namespace TrainingCenterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateTime? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = DataStore.Reservations.AsQueryable();

        if (date.HasValue)
            query = query.Where(r => r.Date.Date == date.Value.Date);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }

    [HttpGet("{id}")]
    public IActionResult GetReservationById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();
        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null) return BadRequest("Room does not exist.");

        if (!room.IsActive) return BadRequest("Room is inactive.");

        bool isConflict = DataStore.Reservations.Any(r => 
            r.RoomId == reservation.RoomId && 
            r.Date.Date == reservation.Date.Date && 
            (reservation.StartTime < r.EndTime && reservation.EndTime > r.StartTime));

        if (isConflict) return Conflict("Time overlap with an existing reservation.");

        reservation.Id = DataStore.Reservations.Any() ? DataStore.Reservations.Max(r => r.Id) + 1 : 1;
        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetReservationById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updated)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        var existing = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (existing == null) return NotFound();

        bool isConflict = DataStore.Reservations.Any(r => 
            r.Id != id && 
            r.RoomId == updated.RoomId && 
            r.Date.Date == updated.Date.Date && 
            (updated.StartTime < r.EndTime && updated.EndTime > r.StartTime));

        if (isConflict) return Conflict("Update failed due to time overlap.");

        existing.RoomId = updated.RoomId;
        existing.OrganizerName = updated.OrganizerName;
        existing.Topic = updated.Topic;
        existing.Date = updated.Date;
        existing.StartTime = updated.StartTime;
        existing.EndTime = updated.EndTime;
        existing.Status = updated.Status;

        return Ok(existing);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null) return NotFound();

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }
}