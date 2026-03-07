using System.Net;
using FluentAssertions;

namespace AIAssist.Factory.IntegrationsTest.ToDo;

/// <summary>
/// Integration tests for ToDoController.
/// These tests validate the full stack including validation, handlers, and database operations.
/// </summary>
public class TodoControllerTests(FactoryWebApplicationFactory factory) : IClassFixture<FactoryWebApplicationFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task CreateTodo_WithValidData_ReturnsCreated()
    {
        // Arrange
        var request = new
        {
            Name = "Test ToDo",
            Description = "Test Description",
            Status = "Ny"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/todo", request, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);

        var content = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        content.Should().Contain("id");

        // Verify Location header
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/todo/");
    }

    [Fact]
    public async Task CreateToDo_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var request = new
        {
            Name = "", // Invalid: empty name
            Description = "Test Description",
            Status = "Ny"
        };

        // Act
        var response = await _client.PostAsJsonAsync("/todo", request, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UpdateToDo_WithValidData_ReturnsOk()
    {
        // Arrange - First create a To-Do
        var createRequest = new
        {
            Name = "Original Name",
            Description = "Original Description",
            Status = "Ny"
        };

        var createResponse = await _client.PostAsJsonAsync("/todo", createRequest, TestContext.Current.CancellationToken);
        var createContent = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>(TestContext.Current.CancellationToken);
        var todoId = createContent!["id"];

        var updateRequest = new
        {
            Id = todoId,
            Name = "Updated Name",
            Description = "Updated Description",
            Status = "Igang"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/todo", updateRequest, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var updateContent = await response.Content.ReadFromJsonAsync<Dictionary<string, int>>(TestContext.Current.CancellationToken);
        updateContent!["id"].Should().Be(todoId);

        // Verify the update by getting the ToDos details
        var getResponse = await _client.GetAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);
        var todo = await getResponse.Content.ReadFromJsonAsync<Dictionary<string, string>>(TestContext.Current.CancellationToken);

        todo.Should().NotBeNull();
        todo["name"].Should().Be("Updated Name");
        todo["description"].Should().Be("Updated Description");
        todo["status"].Should().Be("Igang");
    }

    [Fact]
    public async Task UpdateTodo_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var updateRequest = new
        {
            Id = 99999,
            Name = "Updated Name",
            Description = "Updated Description",
            Status = "Ny"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/todo", updateRequest, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task UpdateToDo_WithInvalidData_ReturnsBadRequest()
    {
        // Arrange
        var updateRequest = new
        {
            Id = 1,
            Name = "", // Invalid: empty name
            Description = "Test Description",
            Status = "Ny"
        };

        // Act
        var response = await _client.PutAsJsonAsync("/todo", updateRequest, TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task DeleteTodo_WithValidId_ReturnsOk()
    {
        // Arrange - First create a To-Do
        var createRequest = new
        {
            Name = "ToDo to Delete",
            Description = "Will be deleted",
            Status = "Ny"
        };
        var createResponse = await _client.PostAsJsonAsync("/todo", createRequest, TestContext.Current.CancellationToken);
        var createContent = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>(TestContext.Current.CancellationToken);
        var todoId = createContent!["id"];

        // Act
        var response = await _client.DeleteAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);

        // Verify the To-Do is deleted by trying to get it
        var getResponse = await _client.GetAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);
        getResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task DeleteTodo_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var invalidId = 99999;

        // Act
        var response = await _client.DeleteAsync($"/todo/{invalidId}", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetToDoDetails_WithValidId_ReturnsToDo()
    {
        // Arrange - First create a To-Do
        var createRequest = new
        {
            Name = "Test ToDo for Get",
            Description = "Test Description",
            Status = "Ny"
        };

        var createResponse = await _client.PostAsJsonAsync("/todo", createRequest, TestContext.Current.CancellationToken);
        createResponse.EnsureSuccessStatusCode();
        var createContent = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>(TestContext.Current.CancellationToken);
        var todoId = createContent!["id"];

        // Act
        var response = await _client.GetAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var todo = await response.Content.ReadFromJsonAsync<Dictionary<string, string>>(TestContext.Current.CancellationToken);

        todo.Should().NotBeNull();

        todo.Should().NotBeNull();
        int.Parse(todo["id"]).Should().NotBe(0);
        todo["name"].Should().Be("Test ToDo for Get");
        todo["description"].Should().Be("Test Description");
        todo["status"].Should().Be("Ny");
    }

    [Fact]
    public async Task GetToDoDetails_WithInvalidId_ReturnsNotFound()
    {
        // Arrange
        var invalidId = 99999;

        // Act
        var response = await _client.GetAsync($"/todo/{invalidId}", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetAllToDos_ReturnsListOfToDos()
    {
        // Arrange - Create multiple ToDos
        var createRequest1 = new
        {
            Name = "ToDo 1",
            Description = "First test Todo",
            Status = "Ny"
        };

        var createRequest2 = new
        {
            Name = "ToDo 2",
            Description = "Second test ToDo",
            Status = "Ny"
        };

        await _client.PostAsJsonAsync("/todo", createRequest1, TestContext.Current.CancellationToken);
        await _client.PostAsJsonAsync("/todo", createRequest2, TestContext.Current.CancellationToken);

        // Act
        var response = await _client.GetAsync("/todo", TestContext.Current.CancellationToken);

        // Assert
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var todos = await response.Content.ReadFromJsonAsync<List<Dictionary<string, string>>>(TestContext.Current.CancellationToken);
        todos.Should().NotBeNull();
        todos.Should().HaveCountGreaterThanOrEqualTo(2);

        // Verify all ToDos have required properties
        todos.Should().AllSatisfy(todo =>
        {
            int.Parse(todo["id"]).Should().NotBe(0);
            todo["name"].Should().NotBeEmpty();
            todo["status"].Should().NotBeEmpty();
        });
    }

    [Fact]
    public async Task ToDoCrudWorkflow_CreateUpdateGetDelete_WorksCorrectly()
    {
        // This test validates the complete CRUD workflow

        // 1. Create
        var createRequest = new
        {
            Name = "Workflow Test ToDo",
            Description = "Testing full workflow",
            Status = "Ny"
        };

        var createResponse = await _client.PostAsJsonAsync("/todo", createRequest, TestContext.Current.CancellationToken);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var createContent = await createResponse.Content.ReadFromJsonAsync<Dictionary<string, int>>(TestContext.Current.CancellationToken);
        var todoId = createContent!["id"];

        // 2. Read (Get Details)
        var getResponse = await _client.GetAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var todo = await getResponse.Content.ReadFromJsonAsync<Dictionary<string, string>>(TestContext.Current.CancellationToken);
        todo.Should().NotBeNull();
        todo["name"].Should().Be("Workflow Test ToDo");

        // 3. Update
        var updateRequest = new
        {
            Id = todoId,
            Name = "Updated Workflow ToDo",
            Description = "Updated description",
            Status = "Ny"
        };

        var updateResponse = await _client.PutAsJsonAsync("/todo", updateRequest, TestContext.Current.CancellationToken);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // 4. Read again to verify update
        var getResponse2 = await _client.GetAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);
        var updatedTodo = await getResponse2.Content.ReadFromJsonAsync<Dictionary<string, string>>(TestContext.Current.CancellationToken);
        updatedTodo.Should().NotBeNull();
        updatedTodo["name"].Should().Be("Updated Workflow ToDo");

        // 5. Verify ToDos appears in GetAll list
        var getAllResponse = await _client.GetAsync("/todo", TestContext.Current.CancellationToken);
        var allTodos = await getAllResponse.Content.ReadFromJsonAsync<List<Dictionary<string, string>>>(TestContext.Current.CancellationToken);
        allTodos.Should().Contain(a => int.Parse(a["Id"]) == todoId && a["name"] == "Updated Workflow ToDo");

        // 6. Delete
        var deleteResponse = await _client.DeleteAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.OK);

        // 7. Verify deletion
        var getFinalResponse = await _client.GetAsync($"/todo/{todoId}", TestContext.Current.CancellationToken);
        getFinalResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}