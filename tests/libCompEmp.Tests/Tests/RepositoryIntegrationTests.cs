namespace libCompEmp.Tests.Tests;

public class RepositoryIntegrationTests
{
    [Fact]
    public void AddCompany_AddEmployees_GetEmployees_ReturnsThemAll()
    {
        // Arrange
        var context = new ApplicationContext();
        var repo = new Repository(context);
        using var factory = new CEFactory(repo);
        repo.FactoryRegistration(factory);

        // Act
        repo.AddCompany("TechCorp");
        repo.AddCompany("SoftTech");
        var techCorp = context.Companies.Single(c => c.Name == "TechCorp");
        var softTech = context.Companies.Single(c => c.Name == "SoftTech");
        repo.AddEmployee("Alice", techCorp.Id);
        repo.AddEmployee("Bob", techCorp.Id);
        repo.AddEmployee("Charlie", softTech.Id);

        var companies = repo.GetCompanies();
        var techEmployees = repo.GetEmployees(techCorp);
        var softEmployees = repo.GetEmployees(softTech);
        var aliceId = techCorp.Employees.Single(e => e.Name == "Alice").Id;
        var charlieId = softTech.Employees.Single(e => e.Name == "Charlie").Id;
        var alice = repo.GetEmployee(aliceId, techCorp.Id);
        var charlie = repo.GetEmployee(charlieId, softTech.Id);

        // Assert
        Assert.Equal(new[] { "SoftTech", "TechCorp" }, companies.Select(c => c.Name).Order());
        Assert.Equal(new[] { "Alice", "Bob" }, techEmployees.Select(e => e.Name).Order());
        Assert.Equal("Charlie", Assert.Single(softEmployees).Name);
        Assert.NotNull(alice);
        Assert.Equal("Alice", alice.Name);
        Assert.Equal(techCorp.Id, alice.CompanyId);
        Assert.NotNull(charlie);
        Assert.Equal("Charlie", charlie.Name);
        Assert.Equal(softTech.Id, charlie.CompanyId);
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
            new Company("New Company 3", 3),
        };

        // Act
        var count = repo.AddCompanies(replacements);

        // Assert
        Assert.Equal(3, count);
        Assert.Equal(3, context.Companies.Count);
        Assert.Equal(replacements.Select(c => (c.Id, c.Name)).OrderBy(c => c.Id),
            context.Companies.Select(c => (c.Id, c.Name)).OrderBy(c => c.Id));
    }
}
