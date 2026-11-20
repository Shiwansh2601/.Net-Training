# Part 1: Command-by-Command Breakdown

1. `dotnet new sln -n MyMoq`
   * **What it does:** Creates a new .NET Solution file (`MyMoq.sln` / `MyMoq.slnx`) in the current folder (`MoqTestProject`).
   * **Why it was needed:** A solution file acts as a container that groups multiple related projects together (your main API project and your unit test project).

2. `dotnet sln add DummyProject2/DummyProject.csproj`
   * **What it does:** Registers your Web API project (`DummyProject2`) inside the `MyMoq` solution.
   * **Why it was needed:** So that commands run at the solution level (like `dotnet build` or `dotnet test`) compile and manage both projects together.

3. `dotnet new xunit -n DummyProject.tests`
   * **What it does:** Generates a new test project folder named `DummyProject.tests` using the xUnit testing framework template.
   * **Why it was needed:** Unit tests should never reside inside the main production code (`DummyProject2`). They live in an isolated test project with dedicated test runners installed (`xunit`, `xunit.runner.visualstudio`).

4. `dotnet sln add DummyProject.tests`
   * **What it does:** Adds the newly created test project into your `MyMoq` solution.
   * **Why it was needed:** Ensures your solution contains both `DummyProject` (the application code to test) and `DummyProject.tests` (the test suite).

5. `dotnet build`
   * **What it does:** Compiles all projects linked in the solution to check for syntax errors, missing dependencies, or compiler warnings.
   * **Why it was needed:** Confirms that both projects build cleanly before writing test code.

6. `dotnet add DummyProject.tests reference DummyProject2`
   * **What it does:** Adds a project-to-project reference from `DummyProject.tests` to `DummyProject2/DummyProject.csproj`.
   * **Why it was needed:** The test project requires access to your models (`Department`, `Employee`), services (`IDepartmentService`), and repositories (`IDepartmentRepository`). Without this reference, C# cannot import the namespaces of your main project.

7. `dotnet add package moq` *(run inside `DummyProject.tests`)*
   * **What it does:** Downloads and installs the Moq library from NuGet into `DummyProject.tests.csproj`.
   * **Why it was needed:** Provides the `Mock<T>` class, `.Setup()`, and `.Verify()` methods to mock repository dependencies without connecting to SQL Server or EF Core.

---

# Part 2: Writing Your First Moq Test

Now that everything is installed, follow these steps to implement the test:

1. Inside your `DummyProject.tests` folder, open the default `UnitTest1.cs` (or rename it to `DepartmentServiceTests.cs`).
2. Replace its content with the following unit test testing `DepartmentService`:

```csharp
using System.Collections.Generic;
using DummyProject.Models;
using DummyProject.Repositories;
using DummyProject.Services;
using Moq;
using Xunit;

namespace DummyProject.tests
{
    public class DepartmentServiceTests
    {
        private readonly Mock<IDepartmentRepository> _mockRepo;
        private readonly DepartmentService _service;

        public DepartmentServiceTests()
        {
            // 1. Create a fake (mocked) IDepartmentRepository
            _mockRepo = new Mock<IDepartmentRepository>();

            // 2. Inject the mock into the real DepartmentService
            _service = new DepartmentService(_mockRepo.Object);
        }

        [Fact]
        public void GetById_WhenDepartmentExists_ReturnsDepartment()
        {
            // Arrange
            int deptId = 1;
            var fakeDepartment = new Department
            {
                DepartmentId = deptId,
                DepartmentName = "Information Technology",
                DepartmentLocation = "Building B"
            };

            // Setup: When repo.GetById(1) is called, return fakeDepartment
            _mockRepo.Setup(repo => repo.GetById(deptId))
                     .Returns(fakeDepartment);

            // Act
            var result = _service.GetById(deptId);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Information Technology", result.DepartmentName);
            Assert.Equal("Building B", result.DepartmentLocation);

            // Verify: Ensure GetById was called exactly once on the repository
            _mockRepo.Verify(repo => repo.GetById(deptId), Times.Once);
        }

        [Fact]
        public void GetById_WhenDepartmentDoesNotExist_ReturnsNull()
        {
            // Arrange
            int nonExistentId = 999;
            _mockRepo.Setup(repo => repo.GetById(nonExistentId))
                     .Returns((Department?)null);

            // Act
            var result = _service.GetById(nonExistentId);

            // Assert
            Assert.Null(result);
            _mockRepo.Verify(repo => repo.GetById(nonExistentId), Times.Once);
        }
    }
}