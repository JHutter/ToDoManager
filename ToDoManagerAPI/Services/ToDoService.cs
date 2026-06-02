using Microsoft.EntityFrameworkCore;
using ToDoManagerAPI.Models;
using ToDoManagerAPI.ViewModels;

namespace ToDoManagerAPI.Services
{
    public class ToDoService(
        ToDoManagerDbContext dbContext,
        ToDoItemValidationService toDoItemValidationService)
    {
        public IEnumerable<ToDoItemViewModel> GetToDosForUser(Guid userId)
        {
            return dbContext.ToDoItems.Where(x => x.UserId == userId)
                .Select(x => new ToDoItemViewModel
                {
                    Id = x.ToDoItemId,
                    Title = x.Title,
                    DueDateUTC = x.DueDateUTC,
                    Description = x.Description,
                    CompletionStatus = x.CompletionStatus
                });
        }

        public ToDoItem? GetToDoById(int toDoItemId)
        {
            return dbContext.ToDoItems
                .Where(x => x.ToDoItemId == toDoItemId)
                .FirstOrDefault();
        }

        public ToDoItem? GetToDoForUserById(Guid userId, int toDoId)
        {
            return dbContext.ToDoItems.Where(x => x.UserId == userId && x.ToDoItemId == toDoId)
                
                .FirstOrDefault();
        }

        public int CreateNewToDo(ToDoItemViewModel newItem, Guid userId)
        {
            if (!toDoItemValidationService.IsValidItem(newItem, isCreate: true))
            {
                throw new Exception("Invalid Item");
            }

            var newToDoItem = new ToDoItem
            {
                UserId = userId,
                Title = newItem.Title,
                DueDateUTC = newItem.DueDateUTC,
                Description = newItem.Description,
                CompletionStatus = newItem.CompletionStatus
            };

            dbContext.ToDoItems.Add(newToDoItem);

            dbContext.SaveChanges();

            return newToDoItem.ToDoItemId;
        }

        public bool UpdateToDo(ToDoItemViewModel updatedItem, Guid userId)
        {
            var newToDoItem = new ToDoItem
            {
                ToDoItemId = updatedItem.Id,
                UserId = userId,
                Title = updatedItem.Title,
                DueDateUTC = updatedItem.DueDateUTC,
                Description = updatedItem.Description,
                CompletionStatus = updatedItem.CompletionStatus
            };

            var existingToDo = this.GetToDoForUserById(userId, updatedItem!.Id);

            if (!toDoItemValidationService.ValidateUserToDo(userId, newToDoItem)
                || !toDoItemValidationService.IsValidItem(updatedItem, isCreate: false))
            {
                throw new Exception("Invalid Item");
            }

            if (existingToDo != null)
            {
                existingToDo.Title = updatedItem.Title;
                existingToDo.DueDateUTC = updatedItem.DueDateUTC;
                existingToDo.CompletionStatus = updatedItem.CompletionStatus;
                existingToDo.Description = updatedItem.Description!;

                dbContext.SaveChanges();
            }

            return true;
        }

        public void DeleteToDo(int toDoId, Guid userId)
        {
            var toDoItem = GetToDoById(toDoId);

            if (!toDoItemValidationService.ValidateUserToDo(userId, toDoItem))
            {
                throw new Exception("Cannot delete");
            }
            
            dbContext
                .ToDoItems
                .Where(x => x.ToDoItemId == toDoId
                        && x.UserId == userId)
                .ExecuteDelete();

            dbContext.SaveChanges();
        }

        public IEnumerable<ToDoItem> GetAllToDos()
        {
            return dbContext.ToDoItems;
        }
    }
}
