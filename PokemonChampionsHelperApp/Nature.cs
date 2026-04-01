namespace PokemonChampionsHelperApp
{
    public class Nature
    {
        string name;
        double attackModifier;
        double defenseModifier;
        double specialAttackModifier;
        double specialDefenseModifier;
        double speedModifier;

        public Nature(string name, double attackModifier, double defenseModifier, double specialAttackModifier, double specialDefenseModifier, double speedModifier)
        {
            this.name = name;
            this.attackModifier = attackModifier;
            this.defenseModifier = defenseModifier;
            this.specialAttackModifier = specialAttackModifier;
            this.specialDefenseModifier = specialDefenseModifier;
            this.speedModifier = speedModifier;
        }

        public string Name { get => name; set => name = value; }
        public double AttackModifier { get => attackModifier; set => attackModifier = value; }
        public double DefenseModifier { get => defenseModifier; set => defenseModifier = value; }
        public double SpecialAttackModifier { get => specialAttackModifier; set => specialAttackModifier = value; }
        public double SpecialDefenseModifier { get => specialDefenseModifier; set => specialDefenseModifier = value; }
        public double SpeedModifier { get => speedModifier; set => speedModifier = value; }
    }
}
