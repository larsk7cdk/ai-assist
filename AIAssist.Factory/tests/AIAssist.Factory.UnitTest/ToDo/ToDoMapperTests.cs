using AIAssist.Factory.Domain.Models;
using AIAssist.Factory.Persistence.Entities;
using AIAssist.Factory.Persistence.Mappers;
using AIAssist.Shared.Persistence.Interfaces;
using FluentAssertions;

namespace AIAssist.Factory.UnitTest.ToDo;

public class ToDoMapperTests
{
    private IEntityMapper<ToDoModel, ToDoEntity> _sut = new ToDoMapper();

    [Fact]
    public void MapToEntity_MapFromModelAsNewEntity_MapsCorrectly()
    {
        // Arrange
        var model = new ToDoModel
        {
            Name = "ToDo Model Name",
            Description = "ToDo Model Description",
            Status = "ToDo Model Status",
        };

        // Act
        var actual = _sut.MapToEntity(model);

        // Assert
        actual.Name.Should().Be(model.Name);
        actual.Description.Should().Be(model.Description);
        actual.Status.Should().Be(model.Status);
    }

    [Fact]
    public void MapToEntity_MapFromModelAsUpdateEntity_MapsCorrectly()
    {
        // Arrange
        var model = new ToDoModel
        {
            Id = 1,
            Name = "ToDo Model Name",
            Description = "ToDo Model Description",
            Status = "ToDo Model Status"
        };

        var entity = new ToDoEntity
        {
            Id = 1,
            Name = string.Empty,
            Description = string.Empty,
            Status = string.Empty,
        };

        // Act
        var actual = _sut.MapToEntity(model, entity);

        // Assert
        actual.Id.Should().Be(model.Id);
        actual.Name.Should().Be(model.Name);
        actual.Description.Should().Be(model.Description);
        actual.Status.Should().Be(model.Status);
    }
    
    
    [Fact]
    public void MapToModel_MapFromEntityToModel_MapsCorrectly()
    {
        // Arrange
        var entity = new ToDoEntity
        {
            Id = 1,
            Name = "ToDo Entity Name",
            Description = "ToDo Entity Description",
            Status = "ToDo Entity Status",
            DateCreated = new  DateTime(2026, 3, 1),
            DateModified =  new DateTime(2026, 4, 2),
        };

        // Act
        var actual = _sut.MapToModel(entity);

        // Assert
        actual.Id.Should().Be(entity.Id);
        actual.Name.Should().Be(entity.Name);
        actual.Description.Should().Be(entity.Description);
        actual.Status.Should().Be(entity.Status);
        actual.DateCreated.Should().Be(entity.DateCreated);
        actual.DateModified.Should().Be(entity.DateModified);
    }
}