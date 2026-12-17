namespace backend.models
{
    public class Child
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Country { get; set; } = string.Empty;
        public int Points { get; set; } = 0;
        public int? Good { get; set; } = null;

        public List<Toy> Toys { get; set; } = new List<Toy>();

        public decimal Score => Math.Clamp(Points, -100, 100) / 10m;
    }
}
