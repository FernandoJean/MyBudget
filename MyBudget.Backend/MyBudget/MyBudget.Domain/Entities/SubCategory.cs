namespace MyBudget.Domain.Entities
{
    public sealed class SubCategory
    {
        public SubCategory(string name, Guid categoryId)
        {
            Id = Guid.NewGuid();
            Name = name;
            CategoryId = categoryId;
        }

        public SubCategory(Guid id, string name, Guid categoryId, string? categoryName)
        {
            Id = id;
            Name = name;
            CategoryId = categoryId;
            CategoryName = categoryName;
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}
