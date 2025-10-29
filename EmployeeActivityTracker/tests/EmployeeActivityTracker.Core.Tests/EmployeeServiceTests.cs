using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EmployeeActivityTracker.Core.Interfaces;
using EmployeeActivityTracker.Core.Models;
using Moq;
using Xunit;

namespace EmployeeActivityTracker.Core.Tests
{
    public class EmployeeServiceTests
    {
        private readonly Mock<IEmployeeRepository> _employeeRepositoryMock;
        private readonly EmployeeService _employeeService;

        public EmployeeServiceTests()
        {
            _employeeRepositoryMock = new Mock<IEmployeeRepository>();
            _employeeService = new EmployeeService(_employeeRepositoryMock.Object);
        }

        [Fact]
        public async Task AddEmployee_ShouldAddEmployee()
        {
            var employee = new Employee { Id = 1, Name = "John Doe", Role = "Developer" };
            _employeeRepositoryMock.Setup(repo => repo.AddAsync(employee)).ReturnsAsync(employee);

            var result = await _employeeService.AddEmployeeAsync(employee);

            Assert.Equal(employee, result);
            _employeeRepositoryMock.Verify(repo => repo.AddAsync(employee), Times.Once);
        }

        [Fact]
        public async Task GetEmployee_ShouldReturnEmployee()
        {
            var employee = new Employee { Id = 1, Name = "John Doe", Role = "Developer" };
            _employeeRepositoryMock.Setup(repo => repo.GetByIdAsync(1)).ReturnsAsync(employee);

            var result = await _employeeService.GetEmployeeByIdAsync(1);

            Assert.Equal(employee, result);
            _employeeRepositoryMock.Verify(repo => repo.GetByIdAsync(1), Times.Once);
        }

        [Fact]
        public async Task UpdateEmployee_ShouldUpdateEmployee()
        {
            var employee = new Employee { Id = 1, Name = "John Doe", Role = "Developer" };
            _employeeRepositoryMock.Setup(repo => repo.UpdateAsync(employee)).ReturnsAsync(employee);

            var result = await _employeeService.UpdateEmployeeAsync(employee);

            Assert.Equal(employee, result);
            _employeeRepositoryMock.Verify(repo => repo.UpdateAsync(employee), Times.Once);
        }

        [Fact]
        public async Task DeleteEmployee_ShouldDeleteEmployee()
        {
            var employeeId = 1;
            _employeeRepositoryMock.Setup(repo => repo.DeleteAsync(employeeId)).Returns(Task.CompletedTask);

            await _employeeService.DeleteEmployeeAsync(employeeId);

            _employeeRepositoryMock.Verify(repo => repo.DeleteAsync(employeeId), Times.Once);
        }

        [Fact]
        public async Task GetAllEmployees_ShouldReturnAllEmployees()
        {
            var employees = new List<Employee>
            {
                new Employee { Id = 1, Name = "John Doe", Role = "Developer" },
                new Employee { Id = 2, Name = "Jane Smith", Role = "Manager" }
            };
            _employeeRepositoryMock.Setup(repo => repo.GetAllAsync()).ReturnsAsync(employees);

            var result = await _employeeService.GetAllEmployeesAsync();

            Assert.Equal(employees, result);
            _employeeRepositoryMock.Verify(repo => repo.GetAllAsync(), Times.Once);
        }
    }
}