using Newtonsoft.Json;
Console.WriteLine("Hello, World!");
string json = File.ReadAllText("config.json");
var config = JsonConvert.DeserializeObject<Dictionary<string, object>>(json);
Console.WriteLine(config["LoadPatterns"]);