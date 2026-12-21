using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Api.Data;
using TrainingCenter.Api.Models;

namespace TrainingCenter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationController : ControllerBase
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

}