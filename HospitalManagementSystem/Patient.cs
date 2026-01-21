namespace HospitalManagementSystem
{
  public class Patient
  {
    private int Id { get; set; }
    private string PatientCode { get; set; } = null!;
    private string FullName { get; set; } = null!;
    private DateTime DateOfBirth { get; set; }
    private string Gender { get; set; } = null!;
    private string PhoneNumber { get; set; } = null!;
    private bool isActive { get; set; } = true!;
    private DateTime CreatedAt { get; set; }
  }
}