namespace MyBudget.Domain.Entities
{
    public sealed class Category
    {
        public Category()
        { }

        public Category(Guid userId, string name)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Name = name;
        }

        public Category(Guid id, Guid userId, string name, int subCategoryCount)
        {
            Id = id;
            UserId = userId;
            Name = name;
            SubCategoryCount = subCategoryCount;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SubCategoryCount { get; set; }
    }
}