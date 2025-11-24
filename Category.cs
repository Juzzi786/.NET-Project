using System.ComponentModel.DataAnnotations;

namespace Personal_Expense_Tracker.Models // <-- This is the fix
{
    public class Category
    {
        [Key]
        public int CategoryId { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        public string Name { get; set; } = null!; // <-- Fix

        // Foreign Key for the user
        public string UserId { get; set; } = null!; // <-- Fix
    }
}