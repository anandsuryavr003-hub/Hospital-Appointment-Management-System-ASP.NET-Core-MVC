namespace Core_Project.Models
{
    public class Appointment
    {
        public int Appointment_ID { get; set; }
        public int Doctor_ID { get; set; }
        public int User_ID { get; set; }
        public string? SlotTime { get; set; }
        public string? AppointmentDate { get; set; }
        public string? Status { get; set; }
        public string? UserName { get; set; }
        public string? UserEmail { get; set; }
    }
}
