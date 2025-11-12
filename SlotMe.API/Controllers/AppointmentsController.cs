using Microsoft.AspNetCore.Mvc;
using SlotMe.API.Models.DTOs;
using SlotMe.API.Services;

namespace SlotMe.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;

        public AppointmentsController(IAppointmentService appointmentService)
        {
            _appointmentService = appointmentService;
        }

        /// <summary>
        /// Get all appointments with patient information
        /// </summary>
        /// <returns>A list of all appointments including patient details</returns>
        /// <response code="200">Returns the list of appointments</response>
        /// <response code="500">If there was an internal server error</response>
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<AppointmentDto>), 200)]
        [ProducesResponseType(500)]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAllAppointments()
        {
            try
            {
                var appointments = await _appointmentService.GetAllAppointmentsAsync();
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving appointments.", error = ex.Message });
            }
        }

        /// <summary>
        /// Get appointment by ID
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<AppointmentDto>> GetAppointment(string id)
        {
            try
            {
                var appointment = await _appointmentService.GetAppointmentByIdAsync(id);
                if (appointment == null)
                {
                    return NotFound(new { message = "Appointment not found." });
                }

                return Ok(appointment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving the appointment.", error = ex.Message });
            }
        }

        /// <summary>
        /// Get appointments by patient ID
        /// </summary>
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<AppointmentDto>>> GetAppointmentsByPatient(string patientId)
        {
            try
            {
                var appointments = await _appointmentService.GetAppointmentsByPatientIdAsync(patientId);
                return Ok(appointments);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving patient appointments.", error = ex.Message });
            }
        }

        /// <summary>
        /// Get available time slots for a specific date
        /// </summary>
        [HttpGet("available")]
        public async Task<ActionResult<IEnumerable<AvailableSlotDto>>> GetAvailableSlots([FromQuery] DateTime date)
        {
            try
            {
                var availableSlots = await _appointmentService.GetAvailableSlotsAsync(date.Date);
                return Ok(availableSlots);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while retrieving available slots.", error = ex.Message });
            }
        }

        /// <summary>
        /// Check if a time slot is available
        /// </summary>
        [HttpGet("check-availability")]
        public async Task<ActionResult<bool>> CheckAvailability([FromQuery] DateTime dateTime, [FromQuery] int duration = 30)
        {
            try
            {
                var isAvailable = await _appointmentService.IsTimeSlotAvailableAsync(dateTime, duration);
                return Ok(new { isAvailable, dateTime, duration });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while checking availability.", error = ex.Message });
            }
        }

        /// <summary>
        /// Create a new appointment
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<AppointmentDto>> CreateAppointment(CreateAppointmentDto createAppointmentDto)
        {
            try
            {
                var appointment = await _appointmentService.CreateAppointmentAsync(createAppointmentDto);
                return CreatedAtAction(nameof(GetAppointment), new { id = appointment.Id }, appointment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while creating the appointment.", error = ex.Message });
            }
        }

        /// <summary>
        /// Update an existing appointment
        /// </summary>
        [HttpPut("{id}")]
        public async Task<ActionResult<AppointmentDto>> UpdateAppointment(string id, UpdateAppointmentDto updateAppointmentDto)
        {
            try
            {
                var appointment = await _appointmentService.UpdateAppointmentAsync(id, updateAppointmentDto);
                if (appointment == null)
                {
                    return NotFound(new { message = "Appointment not found." });
                }

                return Ok(appointment);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while updating the appointment.", error = ex.Message });
            }
        }

        /// <summary>
        /// Cancel an appointment
        /// </summary>
        [HttpPatch("{id}/cancel")]
        public async Task<IActionResult> CancelAppointment(string id)
        {
            try
            {
                var success = await _appointmentService.CancelAppointmentAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Appointment not found." });
                }

                return Ok(new { message = "Appointment cancelled successfully." });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while cancelling the appointment.", error = ex.Message });
            }
        }

        /// <summary>
        /// Delete an appointment
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAppointment(string id)
        {
            try
            {
                var success = await _appointmentService.DeleteAppointmentAsync(id);
                if (!success)
                {
                    return NotFound(new { message = "Appointment not found." });
                }

                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "An error occurred while deleting the appointment.", error = ex.Message });
            }
        }
    }
}
