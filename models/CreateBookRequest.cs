using System.ComponentModel.DataAnnotations;
namespace AspNetLearning.Models;


public record CreateBookRequest(
    [Required]
    [MinLength(3)]
    string Title,

    [Required]
    [MinLength(3)]
    string Author,

    [Required]
    int PublishedYear    
);