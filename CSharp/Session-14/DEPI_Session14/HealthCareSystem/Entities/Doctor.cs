namespace HealthCareSystem.Entities
{
    public class Doctor
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Specialization { get; set; } = string.Empty;

        #region Navigation Properties
        // Many-to-Many with Patient (through Appointment)
        public virtual ICollection<Appointment> Appointments { get; set; } = new HashSet<Appointment>();
        #endregion
    }
}
