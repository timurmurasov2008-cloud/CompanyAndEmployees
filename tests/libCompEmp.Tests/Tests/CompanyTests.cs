namespace libCompEmp.Tests.Tests;

public class CompanyTests
{
    [Fact]
    public void AddCompany_NullFactory_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var result = repo.AddCompany("Test");

        // Assert
        Assert.Null(result);
        Assert.Empty(context.Companies);
    }

    [Fact]
    public void UpdateCompany_Exists_ChangesName()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Original Name");
        var stored = context.Companies.Single();
        var update = new Company("Updated Name", stored.Id);

        // Act
        var result = repo.UpdateCompany(update);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Updated Name", result.Name);
        Assert.Equal("Updated Name", context.Companies.Single().Name);
    }

    [Fact]
    public void RemoveCompany_RemoveExisting_CompanyCountDecreases()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();
        var before = context.Companies.Count;

        // Act
        repo.RemoveCompany(company);

        // Assert
        Assert.Equal(before - 1, context.Companies.Count);
    }

    [Fact]
    public void GetCompanies_ReturnsAllCompanies()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("TechCorp");
        repo.AddCompany("SoftTech");

        // Act
        var companies = repo.GetCompanies();

        // Assert
        Assert.Equal(new[] { "SoftTech", "TechCorp" }, companies.Select(c => c.Name).Order());
    }

    [Fact]
    public void GetCompany_InvalidId_ReturnsNull()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);

        // Act
        var zero = repo.GetCompany(0);
        var negative = repo.GetCompany(-5);

        // Assert
        Assert.Null(zero);
        Assert.Null(negative);
    }

    [Fact]
    public void GetCompany_ValidId_ReturnsCompany()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Test");
        var company = context.Companies.Single();

        // Act
        var result = repo.GetCompany(company.Id);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(company.Id, result.Id);
        Assert.Equal("Test", result.Name);
    }

    [Fact]
    public void AddCompanies_ClearAndReplace_CompaniesAreReplaced()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);
        repo.AddCompany("Old Company 1");
        repo.AddCompany("Old Company 2");
        var replacements = new List<Company>
        {
            new Company("New Company 1", 1),
            new Company("New Company 2", 2),
        };

        // Act
        var count = repo.AddCompanies(replacements);

        // Assert
        Assert.Equal(2, count);
        Assert.Equal(2, context.Companies.Count);
        Assert.Equal(replacements.Select(c => (c.Id, c.Name)).OrderBy(c => c.Id),
            context.Companies.Select(c => (c.Id, c.Name)).OrderBy(c => c.Id));
    }
}
