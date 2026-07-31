using BigDataCorp.DesafioBatch.Readers;
using BigDataCorp.DesafioBatch.Rules;
using BigDataCorp.DesafioBatch.Writers;

namespace BigDataCorp.DesafioBatch {
    internal class Program {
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
            int clubCount;
            using(var clubWriter = new ClubCsvWriter("clubs.csv"))
            using(var playerWriter = new PlayerCsvWriter("players.csv")) {
                Console.WriteLine($"Iniciando leitura do JSON [{jsonPath}]...");
                int flushCount = 0;
                clubCount = 0;
                foreach(var club in reader.Read(jsonPath)) {
                    if(flushCount >= 100000) {
                        clubWriter.Flush();
                        playerWriter.Flush();
                        Console.WriteLine($"FLUSH. {clubCount:N0} clubes processados.");
                        flushCount = 0;
                    }
                    if(!filter.ShouldExport(club)) {
                        continue;
                    }
                    clubWriter.Write(club);
                    playerWriter.Write(club);
                    flushCount++;
                    clubCount++;
                }
            }
            Console.WriteLine($"\nFINALIZADO! {clubCount:N0} clubes processados.\n\nPressione ENTER para sair.");
            Console.ReadLine();
        }
    }
}
