namespace EspacioMonstruos
{
    public class Monster
    {
        public int id { set; get; }
        public string Name { get; set; }
        public string Type { get; set; }
        public string Species { get; set; }
        public string Description { get; set; }
        public List<string> Elements { get; set; }
        public List<Ailment> Ailments { get; set; }
        public List<Location> Locations { get; set; }
        public List<Resistance> Resistances { get; set; }
        public List<Weakness> Weaknesses { get; set; }
        public List<Rewards> Rewards { get; set; }
    }

    public class Weakness
    {
        public string Element { get; set; }
        public int Stars { get; set; }
        public string Condition { get; set; }
    }
    public class Ailment
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class Location
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ZoneCount { get; set; }
    }
    public class Resistance
    {
        public string Element { get; set; }
        public string Condition { get; set; }
    }
    public class Rewards
    {
        public int id { set; get; }
        public Item Item { set; get; }
        public List<Condition> Conditions { get; set; }
    }
    public class Item
    {
        public int id { set; get; }
        public string Name { get; set; }
        public string Description { get; set; }
        public int Rarity { set; get; }
        public int CarryLimit { set; get; }
        public int Value { set; get; }
    }
    public class Condition
    {
        public string Type { get; set; }
        public string Subtype { get; set; }
        public string Rank { get; set; }
        public int Quantity { get; set; }
        public int Chance { get; set; }
    }
}