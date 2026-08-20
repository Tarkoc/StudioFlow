namespace StudioFlow.Models;

public enum AppointmentStatus
{
    Planned,
    Completed,
    Cancelled
}

public class Appointment
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = string.Empty;

    public string? Phone { get; set; }

    public DateTime AppointmentDate { get; set; }

    public string Service { get; set; } = string.Empty;

    public AppointmentStatus Status { get; set; } = AppointmentStatus.Planned;

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public DateTime UpdatedAt { get; set; } = DateTime.Now;
}