using System;
using System.Text;
using System.Text.Json;
using HttpClient = Cosmos.Network.Http.HttpClient;
using StringContent = Cosmos.Network.Http.StringContent;
using HttpResponseMessage = Cosmos.Network.Http.HttpResponseMessage;

namespace Project1
{
    public static class PraxyAI
    {
        public static void Ask(string question)
        {
            try
            {
                string api_Key = "PUT_YOUR_KEY_HERE"; //hehe never give this to anyone!

                string url = "https://generativelanguage.googleapis.com/v1beta/openai/chat/completions";
                string safeQuestion = JsonEncodedText.Encode(question).ToString();
                string json = "{\"model\":\"gemini-3.5-flash-lite\",\"messages\":[{\"role\":\"user\",\"content\":\"" + safeQuestion + "\"}]}";

                HttpClient client = new HttpClient(); //create the clinet 

                //authorization header to the api key!
                client.DefaultRequestHeaders.Add("Authorization", "Bearer " + api_Key);
                //string content
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                Console.WriteLine("Praxy-AI is thinking...... (v2)"); //just fooling like it is thinking lol!
                //use the Cosmos post shit to do it !
                HttpResponseMessage response = client.Post(url, content);

                //get the result 
                string result = response.Content.ReadAsString();
                if ((int)response.StatusCode != 200)
                {
                    Console.WriteLine("Praxy-AI is cooked lol!");
                    Console.WriteLine(result);
                    return;
                }
                JsonDocument doc = JsonDocument.Parse(result);

                string answer = doc.RootElement
                    .GetProperty("choices")[0]
                    .GetProperty("message")
                    .GetProperty("content")
                    .GetString();
                //show the answer now !

                Pager.Show("Praxy-AI: " + answer);
            }
            catch (Exception ex) //not your ex lol !
            {
                Exception e = ex;
                while (e != null)
                {
                    Console.WriteLine("AI Error: " + e.GetType().Name + ": " + e.Message);
                    e = e.InnerException;
                }
            }
        }
    }
}
