using BigDataCorp.DesafioBatch.Models;

namespace BigDataCorp.DesafioBatch.Rules {
    public sealed class ClubExportFilter {

        private static readonly HashSet<string> AllowedChampionships = [ "SERIE A", "SERIE B" ];

        public bool ShouldExport(Club club) {
            return AllowedChampionships.Contains(club.Championship);
        }
    }
}
