using System;
using System.Collections.Generic;
using System.Text;

namespace BigDataCorp.DesafioBatch.Tests.TestData {
    public static class ClubJson {
        public const string Corinthians = """{"club_id":"SCCP","name":"Sport Club Corinthians Paulista","championship":"SERIE A","founding_date":"1910-09-01","city":"São Paulo","state":"SP","country":"Brasil","stadium":"Neo Química Arena","president":"Augusto Melo","nickname":"Timão","colors":["preto","branco"],"titles":30,"players":[{"player_id":"SCCP-10","name":"Rodrigo Garro","age":26,"goals":8,"debut_date":"2024-01-18","position":"Meia","shirt_number":10,"nationality":"Argentina","market_value":12000000},{"player_id":"SCCP-9","name":"Yuri Alberto","age":24,"goals":15,"debut_date":"2023-08-05","position":"Atacante","shirt_number":9,"nationality":"Brasil","market_value":15000000},{"player_id":"SCCP-1","name":"Hugo Souza","age":25,"goals":0,"debut_date":"2024-07-20","position":"Goleiro","shirt_number":1,"nationality":"Brasil","market_value":8000000}]}""";

        public const string Santos = """{"club_id":"SFC","name":"Santos Futebol Clube","championship":"SERIE B","founding_date":"1912-04-14","city":"Santos","state":"SP","country":"Brasil","stadium":"Vila Belmiro","president":"Marcelo Teixeira","nickname":null,"colors":["preto","branco"],"titles":8,"players":[{"player_id":"SFC-11","name":"Guilherme","age":23,"goals":9,"debut_date":"2023-02-11","position":"Atacante","shirt_number":11,"nationality":"Brasil","market_value":6000000},{"player_id":"SFC-5","name":"João Schmidt","age":31,"goals":2,"debut_date":"2023-01-15","position":"Volante","shirt_number":5,"nationality":"Brasil","market_value":3000000}]}""";

        public const string Nacional = """{"club_id":"NAC","name":"Nacional Atlético Clube","championship":"SEM CAMPEONATO","founding_date":"1919-06-04","city":"São Paulo","state":"SP","country":"Brasil","stadium":"Nicolau Alayon","president":"Antônio Carlos","nickname":"Naça","colors":["azul","branco","vermelho"],"titles":0,"players":[]}""";

        public const string Invalid_1 = """{"club_id":"SCCP","name":"Corinthians",}""";

        public const string Invalid_2 = """{"club_id":"SCCP","name":"Corinthians""";

        public const string Invalid_3 = "Esse texto não é JSON";
    }
}
