using ToDoManagerAPI.Models;
using ToDoManagerAPI.ViewModels;

namespace ToDoManagerAPI.Services
{
    public class ToDoItemValidationService(ToDoManagerDbContext dbContext)
    {
        const int TitleMaxLength = 50;
        const int DescriptionMaxLength = 200;

        public bool IsValidItem(ToDoItemViewModel toDoItem, bool isCreate)
        {
            return toDoItem != null
                && IsValidDate(toDoItem.DueDateUTC, isCreate)
                && IsValidTitle(toDoItem.Title)
                && IsValidDescription(toDoItem.Description);
        }

        public bool IsValidDate(DateTime? dueDateUTC, bool isNewToDoItem)
        {
            return !isNewToDoItem
                || dueDateUTC == null
                || dueDateUTC > DateTime.Now;
        }

        public bool IsValidTitle(string title)
        {
            return !string.IsNullOrWhiteSpace(title)
                && title.Length <= TitleMaxLength;
        }

        public bool IsValidDescription(string? description)
        {
            return string.IsNullOrWhiteSpace(description)
                || description.Length <= DescriptionMaxLength;
        }

        // same userid as todo item, userid not updated vs existing item
        public bool ValidateUserToDo(Guid? userId, ToDoItem toDoItem)
        {
            var existingToDoItem = dbContext.ToDoItems.Where(x => x.ToDoItemId == toDoItem.ToDoItemId).FirstOrDefault();

            return userId != Guid.Empty
                    && toDoItem != null
                    && toDoItem.UserId == userId
                    && existingToDoItem != null
                    && existingToDoItem.UserId == toDoItem.UserId;
        }
    }
}