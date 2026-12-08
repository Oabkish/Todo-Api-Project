using Microsoft.AspNetCore.Mvc;
using TodoApi.Controllers;
using TodoApi.Models;

namespace TodoApi.Tests;

public class TodoControllerTests
{
    private readonly FakeTodoRepository _repository;
    private readonly TodoController _controller;

    public TodoControllerTests()
    {
        _repository = new FakeTodoRepository();
        _controller = new TodoController(_repository);
    }

    [Fact]
    public async Task GetAll_ReturnsAllTodos()
    {
        // Arrange
        await _repository.AddAsync(new TodoItem { Title = "First" });
        await _repository.AddAsync(new TodoItem { Title = "Second" });

        // Act
        var result = await _controller.GetAll();

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var todos = Assert.IsType<List<TodoItem>>(ok.Value);
        Assert.Equal(2, todos.Count);
    }

    [Fact]
    public async Task GetById_ExistingId_ReturnsTodo()
    {
        // Arrange
        var added = await _repository.AddAsync(new TodoItem { Title = "Find me" });

        // Act
        var result = await _controller.GetById(added.Id);

        // Assert
        var ok = Assert.IsType<OkObjectResult>(result.Result);
        var todo = Assert.IsType<TodoItem>(ok.Value);
        Assert.Equal("Find me", todo.Title);
    }

    [Fact]
    public async Task GetById_MissingId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);
    }

    [Fact]
    public async Task Create_ReturnsCreatedAndIgnoresClientId()
    {
        // Arrange
        var newTodo = new TodoItem { Id = 500, Title = "New todo" };

        // Act
        var result = await _controller.Create(newTodo);

        // Assert
        var created = Assert.IsType<CreatedAtActionResult>(result.Result);
        Assert.Equal(nameof(TodoController.GetById), created.ActionName);

        var todo = Assert.IsType<TodoItem>(created.Value);
        Assert.Equal(1, todo.Id);
        Assert.Equal("New todo", todo.Title);
    }

    [Fact]
    public async Task Update_ExistingId_ChangesTodo()
    {
        // Arrange
        var added = await _repository.AddAsync(new TodoItem { Title = "Old title" });
        var changes = new TodoItem { Title = "New title", IsComplete = true };

        // Act
        var result = await _controller.Update(added.Id, changes);

        // Assert
        Assert.IsType<NoContentResult>(result);
        var saved = await _repository.GetByIdAsync(added.Id);
        Assert.Equal("New title", saved!.Title);
        Assert.True(saved.IsComplete);
    }

    [Fact]
    public async Task Update_MissingId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.Update(999, new TodoItem { Title = "Nope" });

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }

    [Fact]
    public async Task Delete_ExistingId_RemovesTodo()
    {
        // Arrange
        var added = await _repository.AddAsync(new TodoItem { Title = "Delete me" });

        // Act
        var result = await _controller.Delete(added.Id);

        // Assert
        Assert.IsType<NoContentResult>(result);
        Assert.Null(await _repository.GetByIdAsync(added.Id));
    }

    [Fact]
    public async Task Delete_MissingId_ReturnsNotFound()
    {
        // Act
        var result = await _controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);
    }
}