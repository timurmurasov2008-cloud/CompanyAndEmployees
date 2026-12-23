namespace libCompEmp.Tests.Tests;

public class EmployeeTests
{
    [Fact]
    public void AddEmployee_StringAndCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        var company = new Company("Test", 1);
        context.Companies.Add(company);

        // Act
        var result = repo.AddEmployee("John Doe", company);

        // Assert
        Assert.Null(result);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();

        // Act
        var result = repo.AddEmployee("John Doe", company.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("John Doe", result.Name);
        Assert.Equal(company.Id, result.CompanyId);
    }

    [Fact]
    public void AddEmployees_ListAndCompany_ReplacesEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();
        repo.AddEmployee("Former Employee", company.Id);
        var replacements = new List<Employee>
        {
            new Employee("John", 1, company.Id),
            new Employee("Jane", 2, company.Id),
        };

        // Act
        var count = repo.AddEmployees(replacements, company);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, company.Employees.Count);
        Assert.Equal(new[] { (1, "John"), (2, "Jane") },
            company.Employees.OrderBy(e => e.Id).Select(e => (e.Id, e.Name)));
    }

    [Fact]
    public void UpdateEmployee_Exists_ChangesName()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();
        repo.AddEmployee("Original Name", company.Id);
        var stored = company.Employees.Single();
        var update = new Employee("Updated Name", stored.Id, company.Id);

        // Act
        var result = repo.UpdateEmployee(update, company);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);
        Assert.Equal("Updated Name", company.Employees.Single().Name);
    }

    [Fact]
    public void RemoveEmployee_RemoveExisting_EmployeeCountDecreases()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();
        repo.AddEmployee("John Doe", company.Id);
        var employee = company.Employees.Single();
        var before = company.Employees.Count;

        // Act
        repo.RemoveEmployee(employee, company);

        // Assert
        Assert.Equal(before - 1, company.Employees.Count);
    }

    [Fact]
    public void GetEmployees_ReturnsAllEmployees()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();
        repo.AddEmployee("John", company.Id);
        repo.AddEmployee("Jane", company.Id);

        // Act
        var result = repo.GetEmployees(company);

        // Assert
        Assert.Equal(new[] { "Jane", "John" }, result.Select(e => e.Name).Order());
    }

    [Fact]
    public void GetEmployee_InvalidIds_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var zeroEmployee = repo.GetEmployee(0, 1);
        var negativeIds = repo.GetEmployee(-5, -1);

        // Assert
        Assert.Null(zeroEmployee);
        Assert.Null(negativeIds);
    }

    [Fact]
    public void GetEmployee_ValidIds_ReturnsEmployee()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();
        repo.AddEmployee("John Doe", company.Id);
        var employee = company.Employees.Single();

        // Act
        var result = repo.GetEmployee(employee.Id, company.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(employee.Id, result.Id);
        Assert.Equal("John Doe", result.Name);
    }
}
