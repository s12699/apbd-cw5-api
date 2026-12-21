using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Api.Data;
using TrainingCenter.Api.Models;

namespace TrainingCenter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{

    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] ReservationStatus? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> reservations = InMemoryData.Reservations;
        
        if (date is not null)
        {
            reservations = reservations.Where(r => r.Date == date);
        }

        if (status is not null)
        {
            reservations = reservations.Where(r => r.Status == status);
        }

        if (roomId is not null)
        {
            reservations = reservations.Where(r => r.RoomId == roomId);
        }
        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById([FromRoute] int id)
    {
        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);

        return reservation is null ? NotFound() : Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        var error = CheckBusinessRules(reservation, ignoredReservationId: null);

        if (error is not null)
        {
            return error;
        }

        reservation.Id = InMemoryData.Reservations.Select(r => r.Id).DefaultIfEmpty(0).Max() + 1;
        InMemoryData.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update([FromRoute] int id, [FromBody] Reservation updatedReservation)
    {

        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound();
        }

        var error = CheckBusinessRules(updatedReservation, ignoredReservationId: id);

        if (error is not null)
        {
            return error;
        }

        reservation.RoomId = updatedReservation.RoomId;
        reservation.OrganizerName = updatedReservation.OrganizerName;
        reservation.Topic = updatedReservation.Topic;
        reservation.Date = updatedReservation.Date;
        reservation.StartTime = updatedReservation.StartTime;
        reservation.EndTime = updatedReservation.EndTime;
        reservation.Status = updatedReservation.Status;

        return Ok(reservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {

        var reservation = InMemoryData.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound();
        }

        if (InMemoryData.Reservations.Any(r => r.RoomId == id))
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                detail: $"Room {id} has reservations and cannot be deleted");
        }
        
        InMemoryData.Reservations.Remove(reservation);

        return NoContent();
    }

    private ObjectResult? CheckBusinessRules(Reservation reservation, int? ignoredReservationId)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);

        if (room is null)
        {
            return Problem(statusCode: StatusCodes.Status404NotFound,
                detail: $"Room {reservation.RoomId} does not exists");
        }

        if (!room.IsActive)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                detail: $"Room {room.Id} is inactive and cannot be reserved");
        }

        if (reservation.Status == ReservationStatus.Cancelled)
        {
            return null;
        }

        var overlapping = InMemoryData.Reservations.FirstOrDefault(r =>
            r.Id != ignoredReservationId &&
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.Status != ReservationStatus.Cancelled &&
            r.StartTime < reservation.EndTime &&
            reservation.StartTime < r.EndTime);

        if (overlapping is not null)
        {
            return Problem(statusCode: StatusCodes.Status409Conflict,
                detail:
                $"Room {room.Id} is already reserver from {overlapping.StartTime} to {overlapping.EndTime} (reservation {overlapping.Id}");
        }

        return null;
    }

}