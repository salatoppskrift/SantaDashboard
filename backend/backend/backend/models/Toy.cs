namespace backend.models
{
    public class Toy
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public int Priority { get; set; }
        public int Amount { get; set; }
        public string Description { get; set; } = string.Empty;
        public string ChildId { get; set; } = string.Empty;
    }
}
