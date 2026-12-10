using System.ComponentModel.DataAnnotations;

namespace projetTP.Models{


public class Movie
{
    [ConcurrencyCheck]
public int  Id { get; set; }
[Required(ErrorMessage = "Le nom est obligatoire.")]
[StringLength(100, MinimumLength = 2, ErrorMessage = "Le nom doit contenir entre 2 et 100 caractères.")]
    public string Name { get; set; } = "";
public Guid GenreId { get; set; }
public Genre? Genre { get; set; }

public bool IsAvailable { get; set; } = true; 
}}