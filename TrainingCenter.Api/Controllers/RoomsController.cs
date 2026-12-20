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

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById([FromRoute] int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);
        return room is null ? NotFound() : Ok(room);
    }

    [HttpPost]
    public ActionResult<Room> Create([FromBody] Room room)
    {
        room.Id = InMemoryData.Rooms.Select(r => r.Id).DefaultIfEmpty(0).Max() + 1;
        InMemoryData.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Room> Update([FromRoute] int id, [FromBody] Room updatedRoom)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound();
        }

        room.Name = updatedRoom.Name;
        room.BuildingCode = updatedRoom.BuildingCode;
        room.Floor = updatedRoom.Floor;
        room.Capacity = updatedRoom.Capacity;
        room.HasProjector = updatedRoom.HasProjector;
        room.IsActive = updatedRoom.IsActive;

        return Ok(room);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete([FromRoute] int id)
    {
        var room = InMemoryData.Rooms.FirstOrDefault(r => r.Id == id);

        if (room is null)
        {
            return NotFound();
        }

        InMemoryData.Rooms.Remove(room);

        return NoContent();
    }

}