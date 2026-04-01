using System.Text.Json.Serialization;

namespace PokemonChampionsHelperApp
{
    public class TeamMember
    {
        private int _natdexnumber;
        private string _nickname;
        private string _gender;
        private string _nature;
        private string _ability;
        private List<string> _moves;
        private int _hpEVs;
        private int _atkEVs;
        private int _defEVs;
        private int _spAtkEVs;
        private int _spDefEVs;
        private int _speedEVs;
        private string _filePath;
        private string _heldItem;


        public TeamMember(int natdexnumber, string nickname, string gender, string nature, string ability, List<string> moves, int hpEVs, int atkEVs, int defEVs, int spAtkEVs, int spDefEVs, int speedEVs, string filePath, string heldItem)
        {
            Natdexnumber = natdexnumber;
            Nickname = nickname;
            Gender = gender;
            Nature = nature;
            Ability = ability;
            Moves = moves;
            HpEVs = hpEVs;
            AtkEVs = atkEVs;
            DefEVs = defEVs;
            SpAtkEVs = spAtkEVs;
            SpDefEVs = spDefEVs;
            SpeedEVs = speedEVs;
            FilePath = filePath;
            HeldItem = heldItem;
        }

        public int Natdexnumber { get => _natdexnumber; set => _natdexnumber = value; }

        public string Nickname { get => _nickname; set => _nickname = value; }

        public string Gender { get => _gender; set => _gender = value; }

        public string Nature { get => _nature; set => _nature = value; }

        [JsonPropertyName("CurrentAbility")]
        public string Ability { get => _ability; set => _ability = value; }

        public List<string> Moves { get => _moves; set => _moves = value; }

        [JsonPropertyName("HpEV")]
        public int HpEVs { get => _hpEVs; set => _hpEVs = value; }

        [JsonPropertyName("AtkEV")]
        public int AtkEVs { get => _atkEVs; set => _atkEVs = value; }

        [JsonPropertyName("DefEV")]
        public int DefEVs { get => _defEVs; set => _defEVs = value; }

        [JsonPropertyName("SpAtkEV")]
        public int SpAtkEVs { get => _spAtkEVs; set => _spAtkEVs = value; }

        [JsonPropertyName("SpDefEV")]
        public int SpDefEVs { get => _spDefEVs; set => _spDefEVs = value; }

        [JsonPropertyName("SpdEV")]
        public int SpeedEVs { get => _speedEVs; set => _speedEVs = value; }

        public string FilePath { get => _filePath; set => _filePath = value; }

        public string HeldItem { get => _heldItem; set => _heldItem = value; }
    }
}
