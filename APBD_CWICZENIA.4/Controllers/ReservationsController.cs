using APBD_CWICZENIA_4.Data;
using APBD_CWICZENIA_4.Models;
using Microsoft.AspNetCore.Mvc;

namespace APBD_CWICZENIA_4.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = AppData.Reservations.AsEnumerable();

        if (date.HasValue)
        {
            reservations = reservations.Where(reservation => reservation.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            reservations = reservations.Where(reservation =>
                reservation.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            reservations = reservations.Where(reservation => reservation.RoomId == roomId.Value);
        }

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetReservationById([FromRoute] int id)
    {
        var reservation = AppData.Reservations.FirstOrDefault(reservation => reservation.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (reservation.EndTime <= reservation.StartTime)
        {
            return BadRequest("EndTime musi być późniejsze niż StartTime.");
        }

        var room = AppData.Rooms.FirstOrDefault(room => room.Id == reservation.RoomId);

        if (room == null)
        {
            return NotFound("Sala o podanym RoomId nie istnieje.");
        }

        if (!room.IsActive)
        {
            return BadRequest("Nie można dodać rezerwacji dla sali nieaktywnej.");
        }

        var isConflict = AppData.Reservations.Any(existingReservation =>
            existingReservation.RoomId == reservation.RoomId &&
            existingReservation.Date == reservation.Date &&
            reservation.StartTime < existingReservation.EndTime &&
            reservation.EndTime > existingReservation.StartTime);

        if (isConflict)
        {
            return Conflict("Rezerwacja koliduje czasowo z inną rezerwacją tej sali.");
        }

        var newId = AppData.Reservations.Max(reservation => reservation.Id) + 1;

        reservation.Id = newId;

        AppData.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetReservationById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation([FromRoute] int id, [FromBody] Reservation updatedReservation)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (updatedReservation.EndTime <= updatedReservation.StartTime)
        {
            return BadRequest("EndTime musi być późniejsze niż StartTime.");
        }

        var reservation = AppData.Reservations.FirstOrDefault(reservation => reservation.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        var room = AppData.Rooms.FirstOrDefault(room => room.Id == updatedReservation.RoomId);

        if (room == null)
        {
            return NotFound("Sala o podanym RoomId nie istnieje.");
        }

        if (!room.IsActive)
        {
            return BadRequest("Nie można przypisać rezerwacji do sali nieaktywnej.");
        }

        var isConflict = AppData.Reservations.Any(existingReservation =>
            existingReservation.Id != id &&
            existingReservation.RoomId == updatedReservation.RoomId &&
            existingReservation.Date == updatedReservation.Date &&
            updatedReservation.StartTime < existingReservation.EndTime &&
            updatedReservation.EndTime > existingReservation.StartTime);

        if (isConflict)
        {
            return Conflict("Rezerwacja koliduje czasowo z inną rezerwacją tej sali.");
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
    public IActionResult DeleteReservation([FromRoute] int id)
    {
        var reservation = AppData.Reservations.FirstOrDefault(reservation => reservation.Id == id);

        if (reservation == null)
        {
            return NotFound();
        }

        AppData.Reservations.Remove(reservation);

        return NoContent();
    }
}