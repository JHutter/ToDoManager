using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ToDoManagerAPI.Models
{
    public class ToDoItem
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int ToDoItemId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [ForeignKey(nameof(UserId))]
        public APIUser User { get; set; } = null!;

        [Required]
        public string Title { get; set; } = null!;

        public DateTime? DueDateUTC { get; set; }

        public string? Description { get; set; }

        public bool CompletionStatus { get; set; }
    }
}
