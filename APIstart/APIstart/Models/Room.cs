namespace APIstart.Models
{
    public class Room : BaseEntity
    {
        public string  Name { get; set; }
        public  int  Capacity { get; set; }
        public ICollection<Group> Groups { get; set; }
    }

}

