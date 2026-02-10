namespace CoffeeMatch.Models
{
    public class Coffee
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Intensity { get; set; } 
        public bool HasMilk { get; set; }  
        public string Description { get; set; } 
    }
}