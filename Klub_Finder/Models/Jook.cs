namespace Klub_Finder.Models
{
    public class Jook
    {
        public int Id { get; set; }
        public string DrinkName { get; set; }
        public string DrinkType { get; set; }
        public int AlcoholPercentage { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public DateTime RegistreerimsKuupäevn { get; set; } = DateTime.Now;
    }   
}
