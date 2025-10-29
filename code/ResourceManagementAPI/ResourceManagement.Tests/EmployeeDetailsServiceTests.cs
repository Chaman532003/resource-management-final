using Moq;
using ResourceManagement.Business_logic_layer.Services;
using ResourceManagement.Data_Access_Layer.DTOs;
using ResourceManagement.Data_Access_Layer.Interfaces;
using ResourceManagement.Data_Access_Layer.Models;
using Task = System.Threading.Tasks.Task;

namespace ResourceManagement.Tests
{
    public class EmployeeDetailsServiceTests
    {
        private readonly Mock<IEmployeeDetailsRepository> _mockRepository;
        private readonly EmployeeDetailsService _service;

        public EmployeeDetailsServiceTests()
        {
            _mockRepository = new Mock<IEmployeeDetailsRepository>();
            _service = new EmployeeDetailsService(_mockRepository.Object);
        }

        [Fact]
        public async Task GetMyProfileAsync_ValidDto_ReturnsEmployee()
        {
            // Arrange
            var dto = new EmployeeIdDto { EmpId = "EMP001" };
            var employee = new Employee { EmpId = "EMP001", Name = "Test Employee" };
            _mockRepository.Setup(r => r.GetMyProfileAsync(It.IsAny<EmployeeIdDto>())).ReturnsAsync(employee);

            // Act
            var result = await _service.GetMyProfileAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("EMP001", result.EmpId);
        }

        [Fact]
        public async Task CreateEmployeeAsync_ValidDto_ReturnsEmpId()
        {
            // Arrange
            var dto = new EmployeeProfileDto { Name = "New Employee", Email = "test@test.com" };
            var expectedEmpId = "EMP20241201120000";
            _mockRepository.Setup(r => r.CreateEmployeeAsync(It.IsAny<EmployeeProfileDto>())).ReturnsAsync(expectedEmpId);

            // Act
            var result = await _service.CreateEmployeeAsync(dto);

            // Assert
            Assert.Equal(expectedEmpId, result);
        }

        [Fact]
        public async Task UpdateMyProfileAsync_ValidDto_ReturnsTrue()
        {
            // Arrange
            var dto = new EmployeeProfileDto { EmpId = "EMP001", Name = "Updated Employee" };
            _mockRepository.Setup(r => r.UpdateMyProfileAsync(It.IsAny<EmployeeProfileDto>())).ReturnsAsync(true);

            // Act
            var result = await _service.UpdateMyProfileAsync(dto);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task DeleteEmployeeAsync_ValidDto_ReturnsTrue()
        {
            // Arrange
            var dto = new EmployeeIdDto { EmpId = "EMP001" };
            _mockRepository.Setup(r => r.DeleteEmployeeAsync(It.IsAny<EmployeeIdDto>())).ReturnsAsync(true);

            // Act
            var result = await _service.DeleteEmployeeAsync(dto);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task GetMySkillsAsync_ValidDto_ReturnsSkills()
        {
            // Arrange
            var dto = new EmployeeIdDto { EmpId = "EMP001" };
            var skills = new List<EmployeeSkill> { new EmployeeSkill { EmployeeId = "EMP001" } };
            _mockRepository.Setup(r => r.GetMySkillsAsync(It.IsAny<EmployeeIdDto>())).ReturnsAsync(skills);

            // Act
            var result = await _service.GetMySkillsAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task UploadMyProfilePhotoAsync_ValidDto_ReturnsTrue()
        {
            // Arrange
            var dto = new ProfilePhotoUploadDto { EmpId = "EMP001", PhotoData = new byte[] { 1, 2, 3 } };
            _mockRepository.Setup(r => r.UploadMyProfilePhotoAsync(It.IsAny<ProfilePhotoUploadDto>())).ReturnsAsync(true);

            // Act
            var result = await _service.UploadMyProfilePhotoAsync(dto);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task GetMyPayrollsAsync_ValidDto_ReturnsPayrolls()
        {
            // Arrange
            var dto = new EmployeeIdDto { EmpId = "EMP001" };
            var payrolls = new List<Payroll> { new Payroll { EmployeeId = "EMP001" } };
            _mockRepository.Setup(r => r.GetMyPayrollsAsync(It.IsAny<EmployeeIdDto>())).ReturnsAsync(payrolls);

            // Act
            var result = await _service.GetMyPayrollsAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetMyPayslipByIdAsync_ValidDto_ReturnsPayslip()
        {
            // Arrange
            var dto = new PayslipRequestDto { EmpId = "EMP001", PayrollId = "PAY001" };
            var payslip = new Payroll { EmployeeId = "EMP001", PayrollId = "PAY001" };
            _mockRepository.Setup(r => r.GetMyPayslipByIdAsync(It.IsAny<PayslipRequestDto>())).ReturnsAsync(payslip);

            // Act
            var result = await _service.GetMyPayslipByIdAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("EMP001", result.EmployeeId);
        }

        [Fact]
        public async Task DownloadMyPayslipAsync_ValidDto_ReturnsByteArray()
        {
            // Arrange
            var dto = new PayslipRequestDto { EmpId = "EMP001", PayrollId = "PAY001" };
            var pdfData = new byte[] { 1, 2, 3, 4 };
            _mockRepository.Setup(r => r.DownloadMyPayslipAsync(It.IsAny<PayslipRequestDto>())).ReturnsAsync(pdfData);

            // Act
            var result = await _service.DownloadMyPayslipAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(4, result.Length);
        }

        [Fact]
        public async Task GetMyDocumentsAsync_ValidDto_ReturnsDocuments()
        {
            // Arrange
            var dto = new EmployeeIdDto { EmpId = "EMP001" };
            var documents = new List<DocumentDto> { new DocumentDto { DocumentType = "Resume" } };
            _mockRepository.Setup(r => r.GetMyDocumentsAsync(It.IsAny<EmployeeIdDto>())).ReturnsAsync(documents);

            // Act
            var result = await _service.GetMyDocumentsAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task DownloadMyDocumentAsync_ValidDto_ReturnsByteArray()
        {
            // Arrange
            var dto = new DocumentRequestDto { EmpId = "EMP001", DocumentType = "Resume" };
            var documentData = new byte[] { 5, 6, 7, 8 };
            _mockRepository.Setup(r => r.DownloadMyDocumentAsync(It.IsAny<DocumentRequestDto>())).ReturnsAsync(documentData);

            // Act
            var result = await _service.DownloadMyDocumentAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(4, result.Length);
        }

        [Fact]
        public async Task UploadMyDocumentAsync_ValidDto_ReturnsTrue()
        {
            // Arrange
            var dto = new EmployeeDocumentUploadDto { EmpId = "EMP001", DocumentType = "Resume", Document = new byte[] { 1, 2, 3 } };
            _mockRepository.Setup(r => r.UploadMyDocumentAsync(It.IsAny<EmployeeDocumentUploadDto>())).ReturnsAsync(true);

            // Act
            var result = await _service.UploadMyDocumentAsync(dto);

            // Assert
            Assert.True(result);
        }
    }
}