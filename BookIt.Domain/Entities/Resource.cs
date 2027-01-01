using BookIt.Domain.Common;


namespace BookIt.Domain.Entities
{
    public class Resource : BaseEntity
    {
        public string Name { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public string AssetTag { get; private set; } = string.Empty;

        public Guid CategoryId { get; private set; }

        public Category Category { get; private set; } = null!;

        public bool RequiresApproval { get; private set; }

        public bool IsActive { get; private set; } = true;
    }
}
