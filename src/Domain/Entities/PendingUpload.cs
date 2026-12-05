namespace Domain.Entities
{
    public sealed class PendingUpload : BaseEntity<Guid>
    {
        public Guid UserId { get; set; }
        public string S3Key { get; set; } = string.Empty;
        public Guid? EventId { get; set; }
        public Guid? SubSectionId { get; set; }

        public DateTime ExpiresAtUtc { get; set; }
        // Navigation
        public User User { get; set; }
        public SubSection? SubSection { get; set; }
        public Event? Event { get; set; }
    }
}
