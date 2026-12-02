namespace Demo.DAL.Models
{
    public class BaseEntity
    {
        #region Entity Identity
        public int Id { get; set; }
        #endregion

        #region Audit and Soft-Delete Fields
        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? ModifiedAt { get; set; }
        public string? ModifiedBy { get; set; }
        #endregion
    }
}
