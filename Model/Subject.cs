namespace School_S6.Model
{
    public class Subject
    {
        public int Id { get; set; } 
        public string Name { get; set; }
        public ICollection<Teacher> teachers { get; set; } = new List<Teacher>();   
    }
}
