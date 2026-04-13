using System.ComponentModel.DataAnnotations;

public class Doctor
{
    public int Id { get; set; }

    [Required]
    public string Name { get; set; }

    [Required]
    public string Specialization { get; set; }

    public string ImageUrl { get; set; }
}