using Microsoft.AspNetCore.Mvc;
using TrainingCenter.Api.Models;
using TrainingCenter.Api.Data;

namespace TrainingCenter.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{

    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool activeOnly = false)
    {
        IEnumerable<Room> rooms = InMemoryData.Rooms;

        if (minCapacity is not null)
        {
            rooms = rooms.Where(r => r.Capacity >= minCapacity);
        }

        if (hasProjector is not null)
        {
            rooms = rooms.Where(r => r.HasProjector == hasProjector);
        }

        if (activeOnly)
        {
            rooms = rooms.Where(r => r.IsActive);
        }

        return Ok(rooms);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding([FromRoute] string buildingCode)
    {
        var rooms = InMemoryData.Rooms.Where(r =>
            r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase));

        return Ok(rooms);
    }
    
}