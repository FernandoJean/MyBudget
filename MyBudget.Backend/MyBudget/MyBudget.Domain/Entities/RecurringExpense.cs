using MyBudget.Domain.Enums;

namespace MyBudget.Domain.Entities
{
    public class RecurringExpense
    {
        public Guid Id { get; private set; }
        public Guid UserId { get; private set; }
        public Guid SubCategoryId { get; private set; }
        public string Title { get; private set; } = string.Empty;
        public AmountType AmountType { get; private set; }
        public decimal BaseAmount { get; private set; }
        public int DueDay { get; private set; }
        public string? Observation { get; private set; }
        public bool IsActive { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime UpdatedAt { get; private set; }

        private RecurringExpense()
        { }

        public RecurringExpense(Guid userId, Guid subCategoryId, string title, AmountType amountType, decimal baseAmount, int dueDay, string? observation = null)
        {
            if (userId == Guid.Empty)
            {
                throw new ArgumentException("UserId é obrigatório.");
            }

            Id = Guid.NewGuid();
            UserId = userId;
            SubCategoryId = subCategoryId;
            Title = title.Trim();
            AmountType = amountType;
            BaseAmount = baseAmount;
            DueDay = dueDay;
            Observation = string.IsNullOrWhiteSpace(observation) ? null : observation.Trim();
            IsActive = true;
            CreatedAt = DateTime.UtcNow;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Deactivate()
        {
            IsActive = false;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Activate()
        {
            IsActive = true;
            UpdatedAt = DateTime.UtcNow;
        }

        public void SetActiveStatus(bool isActive)
        {
            if (isActive)
            {
                Activate();
            }
            else
            {
                Deactivate();
            }
        }

        public void Update(string title, Guid subCategoryId, AmountType amountType, decimal baseAmount, int dueDay, string? observation = null, bool isActive = true)
        {
            Title = title.Trim();
            SubCategoryId = subCategoryId;
            AmountType = amountType;
            BaseAmount = baseAmount;
            DueDay = dueDay;
            Observation = string.IsNullOrWhiteSpace(observation) ? null : observation.Trim();
            SetActiveStatus(isActive);
        }
    }
}