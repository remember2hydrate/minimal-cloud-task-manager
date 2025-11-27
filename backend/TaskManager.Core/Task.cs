using System;
using System.ComponentModel.DataAnnotations;

namespace TaskManager.Core
{
    public class Task
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        [StringLength(255, MinimumLength = 1)]
        public string Title { get; set; }

        [StringLength(2000)]
        public string Description { get; set; }

        public bool IsCompleted { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
