using System.ComponentModel.DataAnnotations;

namespace ToDoManagerAPI.ViewModels
{
    public class ToDoItemViewModel
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public DateTime? DueDateUTC { get; set; }

        public string? Description { get; set; }

        public bool CompletionStatus { get; set; }
    }
}
