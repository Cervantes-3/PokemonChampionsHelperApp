using System.Text.Json;
using System.Text.Json.Serialization;

namespace PokemonChampionsHelperApp
{
    public class Team
    {
        private string _teamID;
        private string _teamName;
        private List<string>_teamLinks;
        private List<TeamMember> _teamMembers;

        public Team(string teamID, string teamName, List<string> teamLinks)
        {
            TeamID = teamID;
            TeamName = teamName;
            TeamLinks = teamLinks;
            LoadTeamMembers();
        }

        private void LoadTeamMembers()
        {
            // Load team members from the file path specified in the team links
            // This is a placeholder implementation and should be replaced with actual file loading logic
            TeamMembers = new List<TeamMember>();
            if (TeamLinks != null)
            {
                foreach (string link in TeamLinks)
                {
                    // Load team member from the link and add to the TeamMembers list
                    // This is a placeholder implementation and should be replaced with actual file loading logic
                    var teammate = JsonSerializer.Deserialize<TeamMember>(File.ReadAllText(link));
                    teammate.FilePath = link;
                    TeamMembers.Add(teammate);
                }
            }
        }

        public string TeamID { get => _teamID; set => _teamID = value; }
        public string TeamName { get => _teamName; set => _teamName = value; }

        [JsonPropertyName("JSONIGNORE")]
        public List<TeamMember> TeamMembers { get => _teamMembers; set => _teamMembers = value; }

        [JsonPropertyName("TeamMembers")]
        public List<string> TeamLinks { get => _teamLinks; set => _teamLinks = value; }
    }
}
