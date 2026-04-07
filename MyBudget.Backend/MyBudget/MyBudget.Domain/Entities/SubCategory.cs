namespace MyBudget.Domain.Entities
{
    public sealed class SubCategory
    {
        public SubCategory()
        {

        }

        public SubCategory(Guid userId, string name, Guid categoryId)
        {
            Id = Guid.NewGuid();
            UserId = userId;
            Name = name;
            CategoryId = categoryId;
        }

        public SubCategory(Guid id, Guid userId, string name, Guid categoryId, string? categoryName)
        {
            Id = id;
            UserId = userId;
            Name = name;
            CategoryId = categoryId;
            CategoryName = categoryName;
        }

        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string Name { get; set; }
        public Guid CategoryId { get; set; }
        public string? CategoryName { get; set; }
    }
}