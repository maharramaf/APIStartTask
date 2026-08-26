namespace APIstart.Models
{
    public class Group : BaseEntity
    {
        public  string  Name { get; set; }
        public  Room  Room { get; set; }
        public int RoomId { get; set; }
    }
}
