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
    public class PatientServiceTests
    {
        private readonly Mock<IPatientRepository> _mockPatientRepository;
        private readonly IMapper _mapper;
        private readonly PatientService _patientService;

        public PatientServiceTests()
        {
            _mockPatientRepository = new Mock<IPatientRepository>();
            
            var config = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>());
            _mapper = config.CreateMapper();
            
            _patientService = new PatientService(_mockPatientRepository.Object, _mapper);
        }

        [Fact]
        public async Task GetAllPatientsAsync_ReturnsAllPatients()
        {
            // Arrange
            var patients = new List<Patient>
            {
                new Patient { Id = "1", FirstName = "John", LastName = "Doe", Email = "john@test.com" },
                new Patient { Id = "2", FirstName = "Jane", LastName = "Smith", Email = "jane@test.com" }
            };
            _mockPatientRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(patients);

            // Act
            var result = await _patientService.GetAllPatientsAsync();

            // Assert
            Assert.Equal(2, result.Count());
            Assert.Equal("John", result.First().FirstName);
        }

        [Fact]
        public async Task GetPatientByIdAsync_ExistingId_ReturnsPatient()
        {
            // Arrange
            var patient = new Patient { Id = "1", FirstName = "John", LastName = "Doe", Email = "john@test.com" };
            _mockPatientRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(patient);

            // Act
            var result = await _patientService.GetPatientByIdAsync("1");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John", result.FirstName);
        }

        [Fact]
        public async Task GetPatientByIdAsync_NonExistingId_ReturnsNull()
        {
            // Arrange
            _mockPatientRepository.Setup(x => x.GetByIdAsync("999")).ReturnsAsync((Patient?)null);

            // Act
            var result = await _patientService.GetPatientByIdAsync("999");

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task CreatePatientAsync_ValidPatient_ReturnsCreatedPatient()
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

            var createdPatient = new Patient
            {
                Id = "1",
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com",
                Phone = "+1234567890",
                DateOfBirth = new DateTime(1990, 1, 1)
            };

            _mockPatientRepository.Setup(x => x.GetByEmailAsync("john@test.com")).ReturnsAsync((Patient?)null);
            _mockPatientRepository.Setup(x => x.CreateAsync(It.IsAny<Patient>())).ReturnsAsync(createdPatient);

            // Act
            var result = await _patientService.CreatePatientAsync(createPatientDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("John", result.FirstName);
            Assert.Equal("john@test.com", result.Email);
        }

        [Fact]
        public async Task CreatePatientAsync_DuplicateEmail_ThrowsInvalidOperationException()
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

            var existingPatient = new Patient { Id = "1", Email = "john@test.com" };
            _mockPatientRepository.Setup(x => x.GetByEmailAsync("john@test.com")).ReturnsAsync(existingPatient);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => 
                _patientService.CreatePatientAsync(createPatientDto));
        }

        [Fact]
        public async Task UpdatePatientAsync_ExistingPatient_ReturnsUpdatedPatient()
        {
            // Arrange
            var existingPatient = new Patient
            {
                Id = "1",
                FirstName = "John",
                LastName = "Doe",
                Email = "john@test.com",
                CreatedAt = DateTime.UtcNow.AddDays(-1)
            };

            var updatePatientDto = new UpdatePatientDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "john@test.com",
                Phone = "+1234567890",
                DateOfBirth = new DateTime(1990, 1, 1)
            };

            _mockPatientRepository.Setup(x => x.GetByIdAsync("1")).ReturnsAsync(existingPatient);
            _mockPatientRepository.Setup(x => x.UpdateAsync("1", It.IsAny<Patient>())).ReturnsAsync(true);

            // Act
            var result = await _patientService.UpdatePatientAsync("1", updatePatientDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Smith", result.LastName);
        }

        [Fact]
        public async Task UpdatePatientAsync_NonExistingPatient_ReturnsNull()
        {
            // Arrange
            var updatePatientDto = new UpdatePatientDto
            {
                FirstName = "John",
                LastName = "Smith",
                Email = "john@test.com"
            };

            _mockPatientRepository.Setup(x => x.GetByIdAsync("999")).ReturnsAsync((Patient?)null);

            // Act
            var result = await _patientService.UpdatePatientAsync("999", updatePatientDto);

            // Assert
            Assert.Null(result);
        }

        [Fact]
        public async Task DeletePatientAsync_ExistingPatient_ReturnsTrue()
        {
            // Arrange
            _mockPatientRepository.Setup(x => x.DeleteAsync("1")).ReturnsAsync(true);

            // Act
            var result = await _patientService.DeletePatientAsync("1");

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeletePatientAsync_NonExistingPatient_ReturnsFalse()
        {
            // Arrange
            _mockPatientRepository.Setup(x => x.DeleteAsync("999")).ReturnsAsync(false);

            // Act
            var result = await _patientService.DeletePatientAsync("999");

            // Assert
            Assert.False(result);
        }
    }
}
