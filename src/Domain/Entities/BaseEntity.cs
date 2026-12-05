namespace Domain.Entities
{
    public class BaseEntity { }

    public class BaseEntity<T> : BaseEntity
    {
        public T Id { get; set; }

        public DateTime CreatedAtUtc { get; set; }

        public DateTime? UpdatedAtUtc { get; set; }

        public Guid? CreatedBy { get; set; }
    }
}
