using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using ToDoManagerAPI.Models;
using ToDoManagerAPI.Services;
using ToDoManagerAPI.ViewModels;

namespace ToDoManager.Tests
{
    public class ToDoServiceTests : TestBase
    {
        [Fact]
        public async Task CreateTodo_ValidTodo_ReturnsToDoId()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "Valid todo title",
                Description = "Valid description",
                DueDateUTC = DateTime.UtcNow.AddDays(1)
            };

            var result = toDoService.CreateNewToDo(todoRequest, userId);
            var newToDo = toDoService.GetToDoById(result);

            Assert.True(result > 0);
            Assert.NotNull(newToDo);
            Assert.Equal(todoRequest.Title, newToDo.Title);
            Assert.Equal(todoRequest.Description, newToDo.Description);
            Assert.Equal(todoRequest.DueDateUTC, newToDo.DueDateUTC);
            Assert.Equal(userId, newToDo.UserId);
        }

        [Fact]
        public async Task CreateTodo_NoDate_ReturnsToDoId()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "Valid todo title",
                Description = "Valid description",
                DueDateUTC = null
            };

            var result = toDoService.CreateNewToDo(todoRequest, userId);
            var newToDo = toDoService.GetToDoById(result);

            Assert.True(result > 0);
            Assert.NotNull(newToDo);
            Assert.Equal(todoRequest.Title, newToDo.Title);
            Assert.Equal(todoRequest.Description, newToDo.Description);
            Assert.Equal(todoRequest.DueDateUTC, newToDo.DueDateUTC);
            Assert.Equal(userId, newToDo.UserId);
        }

        [Fact]
        public async Task CreateTodo_EmptyTitle_ThrowsException()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var toDoValidationService = scope.ServiceProvider.GetRequiredService<ToDoItemValidationService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "",
                Description = "Valid description",
                DueDateUTC = DateTime.UtcNow.AddDays(1)
            };

            var allToDoCount = toDoService.GetAllToDos().Count();

            var exception = Assert.Throws<Exception>(() => toDoService.CreateNewToDo(todoRequest, userId));

            Assert.NotEmpty(exception?.Message);
            Assert.Equal(allToDoCount, toDoService.GetAllToDos().Count());
        }

        [Fact]
        public async Task CreateTodo_LongTitle_ThrowsException()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var toDoValidationService = scope.ServiceProvider.GetRequiredService<ToDoItemValidationService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = new string('x', 51),
                Description = "Valid description",
                DueDateUTC = DateTime.UtcNow.AddDays(1)
            };

            var allToDoCount = toDoService.GetAllToDos().Count();

            var exception = Assert.Throws<Exception>(() => toDoService.CreateNewToDo(todoRequest, userId));

            Assert.NotEmpty(exception?.Message);
            Assert.Equal(allToDoCount, toDoService.GetAllToDos().Count());
        }

        [Fact]
        public async Task CreateTodo_LongDescription_ThrowsException()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var toDoValidationService = scope.ServiceProvider.GetRequiredService<ToDoItemValidationService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "wake up",
                Description = new string('x', 201),
                DueDateUTC = DateTime.UtcNow.AddDays(1)
            };

            var allToDoCount = toDoService.GetAllToDos().Count();

            var exception = Assert.Throws<Exception>(() => toDoService.CreateNewToDo(todoRequest, userId));

            Assert.NotEmpty(exception?.Message);
            Assert.Equal(allToDoCount, toDoService.GetAllToDos().Count());
        }

        [Fact]
        public async Task CreateTodo_PastDate_ThrowsException()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var toDoValidationService = scope.ServiceProvider.GetRequiredService<ToDoItemValidationService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "do something",
                Description = "",
                DueDateUTC = DateTime.UtcNow.AddDays(-10)
            };

            var allToDoCount = toDoService.GetAllToDos().Count();

            var exception = Assert.Throws<Exception>(() => toDoService.CreateNewToDo(todoRequest, userId));

            Assert.NotEmpty(exception?.Message);
            Assert.Equal(allToDoCount, toDoService.GetAllToDos().Count());
        }

        [Fact]
        public async Task DeleteTodo_WrongUser_ThrowsException()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var toDoValidationService = scope.ServiceProvider.GetRequiredService<ToDoItemValidationService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "do something",
                Description = "",
                DueDateUTC = null
            };

            var result = toDoService.CreateNewToDo(todoRequest, userId);
            var newToDo = toDoService.GetToDoById(result);

            var allToDoCountBefore = toDoService.GetAllToDos().Count();

            var differentUserId = await CreateUserHelper(scope, "someoneelse@whatever.com");

            var exception = Assert.Throws<Exception>(() => toDoService.DeleteToDo(newToDo.ToDoItemId, differentUserId));

            Assert.NotEmpty(exception?.Message);
            Assert.Equal(allToDoCountBefore, toDoService.GetAllToDos().Count());
        }

        [Fact]
        public async Task UpdateTodo_WrongUser_ThrowsException()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var toDoValidationService = scope.ServiceProvider.GetRequiredService<ToDoItemValidationService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "do something",
                Description = "",
                DueDateUTC = null
            };

            var result = toDoService.CreateNewToDo(todoRequest, userId);
            var newToDo = toDoService.GetToDoById(result);

            var differentUserId = await CreateUserHelper(scope, "someoneelse@whatever.com");

            var exception = Assert.Throws<Exception>(() => toDoService.UpdateToDo(todoRequest, differentUserId));

            Assert.NotEmpty(exception?.Message);
        }

        [Fact]
        public async Task DeleteTodo_Ok()
        {
            using var scope = ServiceProvider.CreateScope();
            var toDoService = scope.ServiceProvider.GetRequiredService<ToDoService>();
            var toDoValidationService = scope.ServiceProvider.GetRequiredService<ToDoItemValidationService>();
            var userId = await CreateUserHelper(scope, "testuser1@whatever.com");

            var todoRequest = new ToDoItemViewModel
            {
                Title = "do something",
                Description = "",
                DueDateUTC = null
            };

            var result = toDoService.CreateNewToDo(todoRequest, userId);
            var newToDo = toDoService.GetToDoById(result);

            var allToDoCountBefore = toDoService.GetAllToDos().Count();
            toDoService.DeleteToDo(newToDo.ToDoItemId, userId);

            Assert.Null(toDoService.GetToDoById(newToDo.ToDoItemId));
            Assert.NotEqual(allToDoCountBefore, toDoService.GetAllToDos().Count());

            var exception = Assert.Throws<Exception>(() => toDoService.DeleteToDo(newToDo.ToDoItemId, userId));

            Assert.NotEmpty(exception?.Message);
        }

        private static Task<Guid> CreateUserHelper(IServiceScope scope, string userName, string password = "thisis1Password!")
        {
            var userService = scope.ServiceProvider.GetRequiredService<UserService>();
            var userManager = scope.ServiceProvider.GetRequiredService<APIUserManager>();
            var userRequest = new UserViewModel
            {
                UserName = userName,
                Password = password
            };

            return userService.CreateUser(userRequest);
        }
    }
}
