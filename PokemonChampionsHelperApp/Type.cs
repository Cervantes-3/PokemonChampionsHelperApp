namespace PokemonChampionsHelperApp
{
    public class Type
    {
        private string _name;
        private double _grassDamage;
        private double _fireDamage;
        private double _waterDamage;
        private double _electricDamage;
        private double _iceDamage;
        private double _fightingDamage;
        private double _poisonDamage;
        private double _groundDamage;
        private double _flyingDamage;
        private double _psychicDamage;
        private double _bugDamage;
        private double _rockDamage;
        private double _ghostDamage;
        private double _dragonDamage;
        private double _darkDamage;
        private double _steelDamage;
        private double _fairyDamage;
        private double _normalDamage;
        private List<string> _tagImmunities;

        public Type(string name, double grassDamage, double fireDamage, double waterDamage, double electricDamage, double iceDamage, double fightingDamage, double poisonDamage, double groundDamage, double flyingDamage, double psychicDamage, double bugDamage, double rockDamage, double ghostDamage, double dragonDamage, double darkDamage, double steelDamage, double fairyDamage, double normalDamage, List<string> tagImmunities)
        {
            Name = name;
            GrassDamage = grassDamage;
            FireDamage = fireDamage;
            WaterDamage = waterDamage;
            ElectricDamage = electricDamage;
            IceDamage = iceDamage;
            FightingDamage = fightingDamage;
            PoisonDamage = poisonDamage;
            GroundDamage = groundDamage;
            FlyingDamage = flyingDamage;
            PsychicDamage = psychicDamage;
            BugDamage = bugDamage;
            RockDamage = rockDamage;
            GhostDamage = ghostDamage;
            DragonDamage = dragonDamage;
            DarkDamage = darkDamage;
            SteelDamage = steelDamage;
            FairyDamage = fairyDamage;
            NormalDamage = normalDamage;
            TagImmunities = tagImmunities;
        }

        public string Name { get => _name; set => _name = value; }
        public double GrassDamage { get => _grassDamage; set => _grassDamage = value; }
        public double FireDamage { get => _fireDamage; set => _fireDamage = value; }
        public double WaterDamage { get => _waterDamage; set => _waterDamage = value; }
        public double ElectricDamage { get => _electricDamage; set => _electricDamage = value; }
        public double IceDamage { get => _iceDamage; set => _iceDamage = value; }
        public double FightingDamage { get => _fightingDamage; set => _fightingDamage = value; }
        public double PoisonDamage { get => _poisonDamage; set => _poisonDamage = value; }
        public double GroundDamage { get => _groundDamage; set => _groundDamage = value; }
        public double FlyingDamage { get => _flyingDamage; set => _flyingDamage = value; }
        public double PsychicDamage { get => _psychicDamage; set => _psychicDamage = value; }
        public double BugDamage { get => _bugDamage; set => _bugDamage = value; }
        public double RockDamage { get => _rockDamage; set => _rockDamage = value; }
        public double GhostDamage { get => _ghostDamage; set => _ghostDamage = value; }
        public double DragonDamage { get => _dragonDamage; set => _dragonDamage = value; }
        public double DarkDamage { get => _darkDamage; set => _darkDamage = value; }
        public double SteelDamage { get => _steelDamage; set => _steelDamage = value; }
        public double FairyDamage { get => _fairyDamage; set => _fairyDamage = value; }
        public double NormalDamage { get => _normalDamage; set => _normalDamage = value; }
        public List<string> TagImmunities { get => _tagImmunities; set => _tagImmunities = value; }
    }
}
