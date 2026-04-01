namespace PokemonChampionsHelperApp
{
    public class Move
    {
        private int _id;
        private string _name;
        private string _description;
        private string _type;
        private string _category;
        private int _strength;
        private int _accuracy;
        private int _powerpoints;
        private int _priority;
        private int _targets;
        private int _critstage;
        private List<string> _tags;

        public Move(int id, string name, string description, string type, string category, int strength, int accuracy, int powerpoints, int priority, int targets, int critstage, List<string> tags)
        {
            Id = id;
            Name = name;
            Description = description;
            Type = type;
            Category = category;
            Strength = strength;
            Accuracy = accuracy;
            Powerpoints = powerpoints;
            Priority = priority;
            Targets = targets;
            Critstage = critstage;
            Tags = tags;
        }

        public string Name { get => _name; set => _name = value; }
        public string Description { get => _description; set => _description = value; }
        public string Type { get => _type; set => _type = value; }
        public string Category { get => _category; set => _category = value; }
        public int Strength { get => _strength; set => _strength = value; }
        public int Accuracy { get => _accuracy; set => _accuracy = value; }
        public int Powerpoints { get => _powerpoints; set => _powerpoints = value; }
        public int Priority { get => _priority; set => _priority = value; }
        public int Targets { get => _targets; set => _targets = value; }
        public int Critstage { get => _critstage; set => _critstage = value; }
        public List<string> Tags { get => _tags; set => _tags = value; }
        public int Id { get => _id; set => _id = value; }
    }
}
