namespace backend.models
{
    public class Happenings
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;
        public int Good { get; set; } = 0;
        public string ChildId { get; set; } = string.Empty;

    }
}
