using System.ComponentModel.DataAnnotations;
namespace TodoAPI.Models
{
    public class TodoItem
    {
        public long Id { get; set; }
        [Required(AllowEmptyStrings = false)]
        [StringLength(200, ErrorMessage = "Title cannot exceed 200 characters.")]
        public string Title { get; set; } = string.Empty;
        public bool IsComplete { get; set; }
    }
}
