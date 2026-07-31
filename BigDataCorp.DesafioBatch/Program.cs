using BigDataCorp.DesafioBatch.Readers;
using BigDataCorp.DesafioBatch.Rules;
using BigDataCorp.DesafioBatch.Writers;

namespace BigDataCorp.DesafioBatch {
    internal class Program {
        private const int FlushInterval = 100_000;
        static void Main(string[] args) {
            if(args.Length != 1) {
                Console.WriteLine("Uso: ./CsvBatch <arquivo.jsonl>");
                return;
            }
            var jsonPath = args[0];

            if(!File.Exists(jsonPath)) {
                Console.WriteLine($"Arquivo não encontrado: {jsonPath}");
                return;
            }            

            var reader = new JsonLineReader();
            var filter = new ClubExportFilter();
            long clubCount;
            using(var clubWriter = new ClubCsvWriter("clubs.csv"))
            using(var playerWriter = new PlayerCsvWriter("players.csv")) {
                Console.WriteLine($"Iniciando leitura do JSON [{jsonPath}]...\n");
                int recordsSinceFlush = 0;
                clubCount = 0;
                foreach(var club in reader.Read(jsonPath)) {                    
                    if(!filter.ShouldExport(club)) {
                        continue;
                    }
                    clubWriter.Write(club);
                    playerWriter.Write(club);
                    clubCount++;
                    recordsSinceFlush++;
                    if(recordsSinceFlush >= FlushInterval) {
                        clubWriter.Flush();
                        playerWriter.Flush();
                        Console.WriteLine($"{clubCount:N0} clubes exportados.");
                        recordsSinceFlush = 0;
                    }
                }
                clubWriter.Flush();
                playerWriter.Flush();
            }
            Console.WriteLine($"\nFINALIZADO! {clubCount:N0} clubes exportados.\n\nPressione ENTER para sair.");
            Console.ReadLine();
        }
    }
}
