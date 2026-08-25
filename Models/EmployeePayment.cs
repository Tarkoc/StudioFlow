namespace StudioFlow.Models;

public class EmployeePayment
{
    public int Id { get; set; }

    // Ödemeyi alan personel
    public int EmployeeId { get; set; }

    public Employee Employee { get; set; } = null!;

    // Ödeme tarihi
    public DateTime PaymentDate { get; set; } = DateTime.Now;

    // Ödeme tutarı
    public decimal Amount { get; set; }

    // Ödeme türü
    public EmployeePaymentType PaymentType { get; set; }

    // Açıklama
    public string? Description { get; set; }
}

public enum EmployeePaymentType
{
    Salary,
    Advance,
    Bonus,
    Other
}