using Microsoft.AspNetCore.Mvc;
using Moq;
using SlotMe.API.Controllers;
using SlotMe.API.Models.DTOs;
using SlotMe.API.Services;
using Xunit;

namespace SlotMe.Tests.Controllers
{
    public class PatientsControllerTests
    {
        private readonly Mock<IPatientService> _mockPatientService;
        private readonly PatientsController _controller;

        public PatientsControllerTests()
        {
            _mockPatientService = new Mock<IPatientService>();
            _controller = new PatientsController(_mockPatientService.Object);
        }

        [Fact]
        public async Task GetAllPatients_ReturnsOkResult_WithPatients()
        {
            // Arrange
            var patients = new List<PatientDto>
            {
                new PatientDto { Id = "1", FirstName = "John", LastName = "Doe" },
                new PatientDto { Id = "2", FirstName = "Jane", LastName = "Smith" }
            };
            _mockPatientService.Setup(x => x.GetAllPatientsAsync()).ReturnsAsync(patients);

            // Act
            var result = await _controller.GetAllPatients();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedPatients = Assert.IsAssignableFrom<IEnumerable<PatientDto>>(okResult.Value);
            Assert.Equal(2, returnedPatients.Count());
        }

        [Fact]
        public async Task GetPatient_ExistingId_ReturnsOkResult()
        {
            // Arrange
            var patient = new PatientDto { Id = "1", FirstName = "John", LastName = "Doe" };
            _mockPatientService.Setup(x => x.GetPatientByIdAsync("1")).ReturnsAsync(patient);

            // Act
            var result = await _controller.GetPatient("1");

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedPatient = Assert.IsType<PatientDto>(okResult.Value);
            Assert.Equal("John", returnedPatient.FirstName);
        }

        [Fact]
        public async Task GetPatient_NonExistingId_ReturnsNotFound()
        {
            // Arrange
            _mockPatientService.Setup(x => x.GetPatientByIdAsync("999")).ReturnsAsync((PatientDto?)null);

            // Act
            var result = await _controller.GetPatient("999");

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task CreatePatient_ValidPatient_ReturnsCreatedAtAction()
        {
            // Arrange
            var createPatientDto = new CreatePatientDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com",
                Phone = "+1234567890",
                DateOfBirth = new DateTime(1990, 1, 1)
            };

            var createdPatient = new PatientDto
            {
                Id = "1",
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            };

            _mockPatientService.Setup(x => x.CreatePatientAsync(createPatientDto)).ReturnsAsync(createdPatient);

            // Act
            var result = await _controller.CreatePatient(createPatientDto);

            // Assert
            var createdAtActionResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            var returnedPatient = Assert.IsType<PatientDto>(createdAtActionResult.Value);
            Assert.Equal("John", returnedPatient.FirstName);
        }

        [Fact]
        public async Task CreatePatient_DuplicateEmail_ReturnsBadRequest()
        {
            // Arrange
            var createPatientDto = new CreatePatientDto
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com"
            };

            _mockPatientService.Setup(x => x.CreatePatientAsync(createPatientDto))
                .ThrowsAsync(new InvalidOperationException("A patient with this email already exists."));

            // Act
            var result = await _controller.CreatePatient(createPatientDto);

            // Assert
            Assert.IsType<BadRequestObjectResult>(result.Result);
        }

        [Fact]
        public async Task UpdatePatient_ExistingPatient_ReturnsOkResult()
        {
            // Arrange
            var updatePatientDto = new UpdatePatientDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "john@test.com"
            };

            var updatedPatient = new PatientDto
            {
                Id = "1",
                FirstName = "John",
                LastName = "Smith",
                Email = "john@test.com"
            };

            _mockPatientService.Setup(x => x.UpdatePatientAsync("1", updatePatientDto)).ReturnsAsync(updatedPatient);

            // Act
            var result = await _controller.UpdatePatient("1", updatePatientDto);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnedPatient = Assert.IsType<PatientDto>(okResult.Value);
            Assert.Equal("Smith", returnedPatient.LastName);
        }

        [Fact]
        public async Task UpdatePatient_NonExistingPatient_ReturnsNotFound()
        {
            // Arrange
            var updatePatientDto = new UpdatePatientDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "john@test.com"
            };

            _mockPatientService.Setup(x => x.UpdatePatientAsync("999", updatePatientDto)).ReturnsAsync((PatientDto?)null);

            // Act
            var result = await _controller.UpdatePatient("999", updatePatientDto);

            // Assert
            Assert.IsType<NotFoundObjectResult>(result.Result);
        }

        [Fact]
        public async Task DeletePatient_ExistingPatient_ReturnsNoContent()
        {
            // Arrange
            _mockPatientService.Setup(x => x.DeletePatientAsync("1")).ReturnsAsync(true);

            // Act
            var result = await _controller.DeletePatient("1");

            // Assert
            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task DeletePatient_NonExistingPatient_ReturnsNotFound()
        {
            // Arrange
            _mockPatientService.Setup(x => x.DeletePatientAsync("999")).ReturnsAsync(false);

            // Act
            var result = await _controller.DeletePatient("999");

            // Assert
            Assert.IsType<NotFoundObjectResult>(result);
        }
    }
}
