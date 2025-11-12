using AutoMapper;
using Moq;
using SlotMe.API.Mappings;
using SlotMe.API.Models;
using SlotMe.API.Models.DTOs;
using SlotMe.API.Repositories;
using SlotMe.API.Services;
using Xunit;

namespace SlotMe.Tests.Services
{
    public class AppointmentServiceTests
    {
        private readonly Mock<IAppointmentRepository> _mockAppointmentRepository;
        private readonly Mock<IPatientRepository> _mockPatientRepository;
        private readonly IMapper _mapper;
        private readonly AppointmentService _appointmentService;

        public AppointmentServiceTests()
        {
            _mockAppointmentRepository = new Mock<IAppointmentRepository>();
            _mockPatientRepository = new Mock<IPatientRepository>();
            
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();
            
            _appointmentService = new AppointmentService(
                _mockAppointmentRepository.Object, 
                _mockPatientRepository.Object, 
                _mapper);
        }

        [Fact]
        public async Task GetAllAppointmentsAsync_ReturnsAllAppointments()
        {
            // Arrange
            var appointments = new List<Appointment>
            {
                new Appointment { Id = "1", PatientId = "p1", DateTime = DateTime.UtcNow.AddDays(1) },
                new Appointment { Id = "2", PatientId = "p2", DateTime = DateTime.UtcNow.AddDays(2) }
            };
            
            var patient1 = new Patient { Id = "p1", FirstName = "John", LastName = "Doe" };
            var patient2 = new Patient { Id = "p2", FirstName = "Jane", LastName = "Smith" };

            _mockAppointmentRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(appointments);
            _mockPatientRepository.Setup(x => x.GetByIdAsync("p1")).ReturnsAsync(patient1);
            _mockPatientRepository.Setup(x => x.GetByIdAsync("p2")).ReturnsAsync(patient2);

            // Act
            var result = await _appointmentService.GetAllAppointmentsAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.NotNull(result.First().Patient);
            Assert.Equal("John", result.First().Patient!.FirstName);
        }

        [Fact]
        public async Task CreateAppointmentAsync_ValidAppointment_ReturnsCreatedAppointment()
        {
            // Arrange
            var futureDate = DateTime.UtcNow.AddDays(1).Date.AddHours(10); // 10 AM tomorrow
            var createAppointmentDto = new CreateAppointmentDto
            {
                PatientId = "p1",
                DateTime = futureDate,
                Duration = 30,
                Notes = "Regular checkup"
            };

            var patient = new Patient { Id = "p1", FirstName = "John", LastName = "Doe" };
            var createdAppointment = new Appointment
            {
                Id = "a1",
                PatientId = "p1",
                DateTime = futureDate,
                Duration = 30,
                Status = AppointmentStatus.Scheduled,
                Notes = "Regular checkup"
            };

            _mockPatientRepository.Setup(x => x.ExistsAsync("p1")).ReturnsAsync(true);
            _mockPatientRepository.Setup(x => x.GetByIdAsync("p1")).ReturnsAsync(patient);
            _mockAppointmentRepository.Setup(x => x.IsTimeSlotAvailableAsync(futureDate, 30, null)).ReturnsAsync(true);
            _mockAppointmentRepository.Setup(x => x.CreateAsync(It.IsAny<Appointment>())).ReturnsAsync(createdAppointment);

            // Act
            var result = await _appointmentService.CreateAppointmentAsync(createAppointmentDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("a1", result.Id);
            Assert.Equal("p1", result.PatientId);
            Assert.Equal(AppointmentStatus.Scheduled, result.Status);
        }

        [Fact]
        public async Task CreateAppointmentAsync_NonExistentPatient_ThrowsInvalidOperationException()
        {
            // Arrange
            var futureDate = DateTime.UtcNow.AddDays(1).Date.AddHours(10);
            var createAppointmentDto = new CreateAppointmentDto
            {
                PatientId = "nonexistent",
                DateTime = futureDate,
                Duration = 30
            };

            _mockPatientRepository.Setup(x => x.ExistsAsync("nonexistent")).ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _appointmentService.CreateAppointmentAsync(createAppointmentDto));
        }

        [Fact]
        public async Task CreateAppointmentAsync_PastDateTime_ThrowsInvalidOperationException()
        {
            // Arrange
            var pastDate = DateTime.UtcNow.AddHours(-1);
            var createAppointmentDto = new CreateAppointmentDto
            {
                PatientId = "p1",
                DateTime = pastDate,
                Duration = 30
            };

            _mockPatientRepository.Setup(x => x.ExistsAsync("p1")).ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _appointmentService.CreateAppointmentAsync(createAppointmentDto));
        }

        [Fact]
        public async Task CreateAppointmentAsync_WeekendDate_ThrowsInvalidOperationException()
        {
            // Arrange
            var saturday = GetNextSaturday();
            var createAppointmentDto = new CreateAppointmentDto
            {
                PatientId = "p1",
                DateTime = saturday.AddHours(10),
                Duration = 30
            };

            _mockPatientRepository.Setup(x => x.ExistsAsync("p1")).ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _appointmentService.CreateAppointmentAsync(createAppointmentDto));
        }

        [Fact]
        public async Task CreateAppointmentAsync_OutsideClinicHours_ThrowsInvalidOperationException()
        {
            // Arrange
            var futureDate = DateTime.UtcNow.AddDays(1).Date.AddHours(8); // 8 AM (before clinic opens)
            var createAppointmentDto = new CreateAppointmentDto
            {
                PatientId = "p1",
                DateTime = futureDate,
                Duration = 30
            };

            _mockPatientRepository.Setup(x => x.ExistsAsync("p1")).ReturnsAsync(true);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _appointmentService.CreateAppointmentAsync(createAppointmentDto));
        }

        [Fact]
        public async Task CreateAppointmentAsync_TimeSlotNotAvailable_ThrowsInvalidOperationException()
        {
            // Arrange
            var futureDate = DateTime.UtcNow.AddDays(1).Date.AddHours(10);
            var createAppointmentDto = new CreateAppointmentDto
            {
                PatientId = "p1",
                DateTime = futureDate,
                Duration = 30
            };

            _mockPatientRepository.Setup(x => x.ExistsAsync("p1")).ReturnsAsync(true);
            _mockAppointmentRepository.Setup(x => x.IsTimeSlotAvailableAsync(futureDate, 30, null)).ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _appointmentService.CreateAppointmentAsync(createAppointmentDto));
        }

        [Fact]
        public async Task CancelAppointmentAsync_ExistingAppointment_ReturnsTrue()
        {
            // Arrange
            var appointment = new Appointment
            {
                Id = "a1",
                PatientId = "p1",
                DateTime = DateTime.UtcNow.AddDays(1),
                Status = AppointmentStatus.Scheduled
            };

            _mockAppointmentRepository.Setup(x => x.GetByIdAsync("a1")).ReturnsAsync(appointment);
            _mockAppointmentRepository.Setup(x => x.UpdateAsync("a1", It.IsAny<Appointment>())).ReturnsAsync(true);

            // Act
            var result = await _appointmentService.CancelAppointmentAsync("a1");

            // Assert
            Assert.True(result);
            _mockAppointmentRepository.Verify(x => x.UpdateAsync("a1", It.Is<Appointment>(a => a.Status == AppointmentStatus.Cancelled)), Times.Once);
        }

        [Fact]
        public async Task GetAvailableSlotsAsync_Weekday_ReturnsAvailableSlots()
        {
            // Arrange
            var monday = GetNextMonday();
            _mockAppointmentRepository.Setup(x => x.IsTimeSlotAvailableAsync(It.IsAny<DateTime>(), It.IsAny<int>(), It.IsAny<string?>())).ReturnsAsync(true);

            // Act
            var result = await _appointmentService.GetAvailableSlotsAsync(monday);

            // Assert
            Assert.NotEmpty(result);
            Assert.All(result, slot => Assert.True(slot.IsAvailable));
        }

        [Fact]
        public async Task GetAvailableSlotsAsync_Weekend_ReturnsEmptyList()
        {
            // Arrange
            var saturday = GetNextSaturday();

            // Act
            var result = await _appointmentService.GetAvailableSlotsAsync(saturday);

            // Assert
            Assert.Empty(result);
        }

        private DateTime GetNextSaturday()
        {
            var today = DateTime.Today;
            var daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)today.DayOfWeek + 7) % 7;
            if (daysUntilSaturday == 0) daysUntilSaturday = 7; // If today is Saturday, get next Saturday
            return today.AddDays(daysUntilSaturday);
        }

        private DateTime GetNextMonday()
        {
            var today = DateTime.Today;
            var daysUntilMonday = ((int)DayOfWeek.Monday - (int)today.DayOfWeek + 7) % 7;
            if (daysUntilMonday == 0) daysUntilMonday = 7; // If today is Monday, get next Monday
            return today.AddDays(daysUntilMonday);
        }
    }
}
