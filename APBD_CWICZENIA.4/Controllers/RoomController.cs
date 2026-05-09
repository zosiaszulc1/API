using APBD_CWICZENIA_4.Data;
using APBD_CWICZENIA_4.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_CWICZENIA_4.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetRooms(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var rooms = AppData.Rooms.AsEnumerable();

        if (minCapacity.HasValue)
        {
            rooms = rooms.Where(room => room.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            rooms = rooms.Where(room => room.HasProjector == hasProjector.Value);
        }

        if (activeOnly == true)
        {
            rooms = rooms.Where(room => room.IsActive);
        }

        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetRoomById([FromRoute] int id)
    {
        var room = AppData.Rooms.FirstOrDefault(room => room.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public IActionResult GetRoomsByBuilding([FromRoute] string buildingCode)
    {
        var rooms = AppData.Rooms
            .Where(room => room.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room room)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var newId = AppData.Rooms.Max(room => room.Id) + 1;

        room.Id = newId;

        AppData.Rooms.Add(room);

        return CreatedAtAction(nameof(GetRoomById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateRoom([FromRoute] int id, [FromBody] Room updatedRoom)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var room = AppData.Rooms.FirstOrDefault(room => room.Id == id);

        if (room == null)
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
    public IActionResult DeleteRoom([FromRoute] int id)
    {
        var room = AppData.Rooms.FirstOrDefault(room => room.Id == id);

        if (room == null)
        {
            return NotFound();
        }

        var hasReservations = AppData.Reservations.Any(reservation => reservation.RoomId == id);

        if (hasReservations)
        {
            return Conflict("Nie można usunąć sali, ponieważ istnieją dla niej rezerwacje.");
        }

        AppData.Rooms.Remove(room);

        return NoContent();
    }
}