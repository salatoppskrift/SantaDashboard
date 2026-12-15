namespace backend.models
{
    public class Child
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Country { get; set; } = string.Empty;
        public int Points { get; set; } = 0;
        public int? Good { get; set; } = null;

        public List<Toy> Toys { get; set; } = new List<Toy>();
    }
}
