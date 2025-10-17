using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Net.Http;

namespace ServerCosty
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            HttpListener listener = new HttpListener();
            listener.Prefixes.Add("http://localhost:5000/");
            listener.Start();
            Console.WriteLine("Server started");
            Console.WriteLine("Waiting for players");

            HttpClient httpClient = new HttpClient();
            string apiKey = "0710b8e1-aad2-4d4e-a000-a3b95e57dfb3";

            Player? waitingPlayer = null;
            object lockObj = new();

            while (true)
            {
                HttpListenerContext context = await listener.GetContextAsync();
                _ = Task.Run(async () =>
                {
                    HttpListenerResponse resp = context.Response;
                    try
                    {
                        string path = context.Request.Url!.AbsolutePath.Trim('/');
                        string[] parts = path.Split('/');

                        if (parts.Length != 2)
                        {
                            await WriteResponse(resp, "Invalid format");
                            return;
                        }

                        int userNum = int.Parse(parts[0]);
                        bool isWithPerson = bool.Parse(parts[1]);

                        if (!isWithPerson)
                        {
                            int dice1 = await GetRandomDice(httpClient, apiKey);
                            string result = dice1 == userNum ? "You win!" : "You lose!";
                            Console.WriteLine($"Player={userNum}, Roll={dice1}, {result}");
                            await WriteResponse(resp, $"{dice1}:{result}");
                        }
                        else
                        {
                            Player currentPlayer = new Player()
                            {
                                Number = userNum,
                                Context = context
                            };

                            Player? opponent = null;

                            lock (lockObj)
                            {
                                if (waitingPlayer == null)
                                {
                                    waitingPlayer = currentPlayer;
                                    Console.WriteLine($"Player 1 joined (num={userNum}), waiting for opponent...");
                                    return;
                                }
                                else
                                {
                                    opponent = waitingPlayer;
                                    waitingPlayer = null;
                                }
                            }

                            Console.WriteLine($"Match started: P1={opponent.Number}, P2={currentPlayer.Number}");

                            int dice1 = await GetRandomDice(httpClient, apiKey);
                            int dice2 = await GetRandomDice(httpClient, apiKey);

                            string result = dice1 > dice2 ? "Player 1 wins!" :
                                            dice1 < dice2 ? "Player 2 wins!" : "Draw!";

                            Console.WriteLine($"Results: P1={dice1}, P2={dice2} → {result}");

                            await WriteResponse(opponent.Context.Response, $"{dice1}:{dice2}:{result}");
                            await WriteResponse(currentPlayer.Context.Response, $"{dice1}:{dice2}:{result}");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine("❌ Error: " + ex.Message);
                        await WriteResponse(resp, "Error: " + ex.Message);
                    }
                });
            }
        }

        class Player
        {
            public int Number { get; set; }
            public HttpListenerContext Context { get; set; } = null!;
        }

        static async Task<int> GetRandomDice(HttpClient client, string apiKey)
        {
            var payload = new
            {
                jsonrpc = "2.0",
                method = "generateIntegers",
                @params = new
                {
                    apiKey = apiKey,
                    n = 1,
                    min = 1,
                    max = 6
                },
                id = 42
            };

            var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
            var response = await client.PostAsync("https://api.random.org/json-rpc/4/invoke", content);
            string json = await response.Content.ReadAsStringAsync();

            using var doc = JsonDocument.Parse(json);
            int number = doc.RootElement.GetProperty("result").GetProperty("random").GetProperty("data")[0].GetInt32();
            return number;
        }

        static async Task WriteResponse(HttpListenerResponse resp, string msg)
        {
            byte[] buffer = Encoding.UTF8.GetBytes(msg);
            resp.ContentLength64 = buffer.Length;
            await resp.OutputStream.WriteAsync(buffer);
            resp.OutputStream.Close();
        }
    }
}
