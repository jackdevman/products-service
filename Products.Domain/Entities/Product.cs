namespace Products.Domain.Entities
{
    public class Product
    {
        public int Id { get; private set; }
        public string ItemCode { get; private set; } = string.Empty;
        public string Description { get; private set; } = string.Empty;
        public string Condition { get; private set; } = string.Empty;
        public decimal Price { get; private set; }
        public decimal Cost { get; private set; }
        public bool IsActive { get; private set; }

        private Product() { }

        public static Product Create(string itemCode, string description, string condition, decimal price, decimal cost)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(itemCode);

            var product = new Product { ItemCode = itemCode.Trim(), IsActive = true };
            product.Update(description, condition, price, cost);
            return product;
        }

        public void Update(string description, string condition, decimal price, decimal cost)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(description);
            ArgumentException.ThrowIfNullOrWhiteSpace(condition);
            ArgumentOutOfRangeException.ThrowIfNegative(price);
            ArgumentOutOfRangeException.ThrowIfNegative(cost);

            Description = description.Trim();
            Condition = condition.Trim();
            Price = price;
            Cost = cost;
        }

        public void Deactivate() => IsActive = false;
    }
}
