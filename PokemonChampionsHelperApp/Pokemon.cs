using CsvHelper;
using CsvHelper.Configuration.Attributes;

namespace PokemonChampionsHelperApp
{
    public class Pokemon
    {
        private int _natdexnumber;
        private string _name;
        private string _form;
        private string _type1;
        private string _type2;
        private string _ability1;
        private string _ability2;
        private string _ability3;
        private int _baseHP;
        private int _baseAttack;
        private int _baseDefense;
        private int _baseSpAttack;
        private int _baseSpDefense;
        private int _baseSpeed;
        private string _iconID;

        public Pokemon(int natdexnumber, string name, string form, string type1, string type2, string ability1, string ability2, string ability3, int baseHP, int baseAttack, int baseDefense, int baseSpAttack, int baseSpDefense, int baseSpeed, string iconID)
        {
            NatDexNumber = natdexnumber;
            Name = name;
            Type1 = type1;
            Type2 = type2;
            Ability1 = ability1;
            Ability2 = ability2;
            Ability3 = ability3;
            Form = form;
            BaseHP = baseHP;
            BaseAttack = baseAttack;
            BaseDefense = baseDefense;
            BaseSpAttack = baseSpAttack;
            BaseSpDefense = baseSpDefense;
            BaseSpeed = baseSpeed;
            IconID = iconID;
        }

        [Name("natdexnum")]
        public int NatDexNumber { get => _natdexnumber; set => _natdexnumber = value; }
        [Name("name")]
        public string Name { get => _name; set => _name = value; }
        [Name("form")]
        public string Form { get => _form; set => _form = value; }
        [Name("type1")]
        public string Type1 { get => _type1; set => _type1 = value; }
        [Name("type2")]
        public string Type2 { get => _type2; set => _type2 = value; }
        [Name("ability1")]
        public string Ability1 { get => _ability1; set => _ability1 = value; }
        [Name("ability2")]
        public string Ability2 { get => _ability2; set => _ability2 = value; }
        [Name("ability3")]
        public string Ability3 { get => _ability3; set => _ability3 = value; }
        [Name("basehp")]
        public int BaseHP { get => _baseHP; set => _baseHP = value; }
        [Name("baseatk")]
        public int BaseAttack { get => _baseAttack; set => _baseAttack = value; }
        [Name("basedef")]
        public int BaseDefense { get => _baseDefense; set => _baseDefense = value; }
        [Name("basespatk")]
        public int BaseSpAttack { get => _baseSpAttack; set => _baseSpAttack = value; }
        [Name("basespdef")]
        public int BaseSpDefense { get => _baseSpDefense; set => _baseSpDefense = value; }
        [Name("basespeed")]
        public int BaseSpeed { get => _baseSpeed; set => _baseSpeed = value; }
        [Name("iconid")]
        public string IconID { get => _iconID; set => _iconID = value; }
    }
}
