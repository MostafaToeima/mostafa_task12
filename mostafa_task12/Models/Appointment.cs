using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;

public class Appointment
{
    public int Id { get; set; }

    [Required]
    public string PatientName { get; set; }

    [Required]
    public DateTime Date { get; set; }

    [Required]
    public TimeSpan Time { get; set; }

    public int DoctorId { get; set; }

    [ForeignKey("DoctorId")]
    [ValidateNever]
    public Doctor Doctor { get; set; }
}