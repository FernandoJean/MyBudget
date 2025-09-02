namespace MyBudget.Domain.Entities
{
    public sealed class Category
    {
        public Category(string name)
        {
            Id = Guid.NewGuid();
            Name = name;
        }

        public Category(Guid id, string name)
        {
            Id = id;
            Name = name;
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
    }
}
