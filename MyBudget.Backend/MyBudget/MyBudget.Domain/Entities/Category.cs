namespace MyBudget.Domain.Entities
{
    public sealed class Category
    {
        public Category()
        { }

        public Category(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
        }

        public Category(Guid id, string name, int subCategoryCount)
        {
            Id = id;
            Name = name;
            SubCategoryCount = subCategoryCount;
        }

        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int SubCategoryCount { get; set; }
    }
}