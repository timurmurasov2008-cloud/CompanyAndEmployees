using libCompEmp;

namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_StringAndCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        

        // Act
        

        // Assert
        
    }

    [Fact]
    public void AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee()
    {
        // Arrange
        

        // Act — сначала получаем ID компании из контекста (она может быть изменена фабрикой)
        

        // Assert
        
    }

    [Fact]
    public void AddEmployees_ListAndCompany_ReplacesEmployees()
    {
        // Arrange
        

        // Act
        

        // Assert
        
    }

    [Fact]
    public void UpdateEmployee_Exists_ChangesName()
    {
        // Arrange
        

        // Act
        

        // Assert
        
    }

    [Fact]
    public void RemoveEmployee_RemoveExisting_EmployeeCountDecreases()
    {
        // Arrange
        

        // Act
        

        // Assert
        
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        // Arrange
        

        // Act
        

        // Assert
        
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        // Arrange & Act
        

        // Assert
        
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        // Arrange
        

        // Act
        

        // Assert
        
    }
}
