using TodoApi.Data;
using TodoApi.Models;

namespace TodoApi.Tests;

public class FakeTodoRepository : ITodoRepository
{
    private readonly List<TodoItem> _todos = new();
    private int _nextId = 1;

    public Task<List<TodoItem>> GetAllAsync()
    {
        return Task.FromResult(_todos.OrderBy(t => t.Id).ToList());
    }

    public Task<TodoItem?> GetByIdAsync(int id)
    {
        var todo = _todos.FirstOrDefault(t => t.Id == id);
        return Task.FromResult(todo);
    }

    public Task<TodoItem> AddAsync(TodoItem item)
    {
        item.Id = _nextId++;
        _todos.Add(item);
        return Task.FromResult(item);
    }

    public Task<bool> UpdateAsync(int id, TodoItem updated)
    {
        var existing = _todos.FirstOrDefault(t => t.Id == id);
        if (existing is null)
        {
            return Task.FromResult(false);
        }

        existing.Title = updated.Title;
        existing.Description = updated.Description;
        existing.IsComplete = updated.IsComplete;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(int id)
    {
        var existing = _todos.FirstOrDefault(t => t.Id == id);
        if (existing is null)
        {
            return Task.FromResult(false);
        }

        _todos.Remove(existing);
        return Task.FromResult(true);
    }
}