# Отчёт по тестированию библиотеки «Компании и сотрудники»

Выполнил Мурасов Тимур Маратович.

Пройдены все 17 тестов, в том числе 7 тестов для компаний, 8 для сотрудников и 2 интеграционных теста репозитория.

## Команда запуска

```powershell
dotnet test CompanyAndEmployees.sln --logger "console;verbosity=normal"
```

## Полный вывод

```text
  Determining projects to restore...
  Restored P:\src\CEConsole\CEConsole.csproj (in 90 ms).
  Restored P:\src\libCompEmp\libCompEmp.csproj (in 85 ms).
  Restored P:\tests\libCompEmp.Tests\libCompEmp.Tests.csproj (in 165 ms).
  libCompEmp -> P:\src\libCompEmp\bin\Debug\net10.0\libCompEmp.dll
  libCompEmp.Tests -> P:\tests\libCompEmp.Tests\bin\Debug\net10.0\libCompEmp.Tests.dll
Test run for P:\tests\libCompEmp.Tests\bin\Debug\net10.0\libCompEmp.Tests.dll (.NETCoreApp,Version=v10.0)
VSTest version 18.0.1 (x64)

Starting test execution, please wait...
A total of 1 test files matched the specified pattern.
[xUnit.net 00:00:00.00] xUnit.net VSTest Adapter v2.8.2+699d445a1a (64-bit .NET 10.0.3)
[xUnit.net 00:00:00.05]   Discovering: libCompEmp.Tests
[xUnit.net 00:00:00.07]   Discovered:  libCompEmp.Tests
[xUnit.net 00:00:00.08]   Starting:    libCompEmp.Tests
  Passed libCompEmp.Tests.Tests.EmployeeTests.GetEmployee_InvalidIds_ReturnsNull [19 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.AddCompany_NullFactory_ReturnsNull [20 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.UpdateCompany_Exists_ChangesName [1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.GetEmployee_ValidIds_ReturnsEmployee [1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.RemoveEmployee_RemoveExisting_EmployeeCountDecreases [< 1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.AddEmployee_StringAndCompany_NullFactory_ReturnsNull [< 1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.AddEmployees_ListAndCompany_ReplacesEmployees [6 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.AddEmployee_StringAndCompanyId_ValidFactory_CreatesEmployee [< 1 ms]
  Passed libCompEmp.Tests.Tests.EmployeeTests.UpdateEmployee_Exists_ChangesName [< 1 ms]
  Passed libCompEmp.Tests.Tests.RepositoryIntegrationTests.AddCompanies_ClearAndReplace_CompaniesAreReplaced [31 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.AddCompanies_ClearAndReplace_CompaniesAreReplaced [8 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.GetCompany_InvalidId_ReturnsNull [< 1 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.GetCompany_ValidId_ReturnsCompany [< 1 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.RemoveCompany_RemoveExisting_CompanyCountDecreases [< 1 ms]
[xUnit.net 00:00:00.16]   Finished:    libCompEmp.Tests
  Passed libCompEmp.Tests.Tests.EmployeeTests.GetEmployees_ReturnsAllEmployees [1 ms]
  Passed libCompEmp.Tests.Tests.CompanyTests.GetCompanies_ReturnsAllCompanies [< 1 ms]
  Passed libCompEmp.Tests.Tests.RepositoryIntegrationTests.AddCompany_AddEmployees_GetEmployees_ReturnsThemAll [1 ms]

Test Run Successful.
Total tests: 17
     Passed: 17
 Total time: 0,5124 Seconds
```
