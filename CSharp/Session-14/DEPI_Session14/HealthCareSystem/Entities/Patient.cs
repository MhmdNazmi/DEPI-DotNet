namespace HealthCareSystem.Entities
{
    public class Patient
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime DateOfBirth { get; set; }

        #region Navigation Properties
        // Many-to-Many with Doctor (through Appointment)
        public virtual ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
        #endregion
    }
}
