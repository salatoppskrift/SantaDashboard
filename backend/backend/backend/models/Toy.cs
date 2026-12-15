using System.Security.Cryptography.X509Certificates;

namespace backend.models
{
    public class Toy
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Priority { get; set; }
        public int Amount { get; set; }
        public string Description { get; set; }
        public string ChildId { get; set; }
    }
}
