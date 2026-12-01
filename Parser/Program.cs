using Common;
using HtmlAgilityPack;
using System.Diagnostics;
using System.Net;

namespace Parser
{
    internal class Program
    {
        public static float TimeUpdate = 60;
        public static int Month = 1;
        public static string Url = "https://permaviat.ru/";
        public static List<News> News = new List<News>();
        public static System.Timers.Timer Timer;
        public static Stream streamFile = File.Create("debug.txt");
        public static TextWriterTraceListener Listner = new TextWriterTraceListener(streamFile);

        public static async Task Main(string[] args)
        {
            Trace.Listeners.Add(Listner);
            Trace.AutoFlush = true;

            Console.WriteLine("Введите частоту");
            string timeUpdate = Console.ReadLine();
            TimeUpdate = Convert.ToInt32(timeUpdate);

            Console.WriteLine("Введите период");
            string period = Console.ReadLine();
            Month = Convert.ToInt32(period);

            Timer = new System.Timers.Timer(TimeUpdate*1000);
            Timer.Elapsed += TimerTick;
            Timer.Start();

            Console.Read();
        }
        public static void TimerTick(object sender, EventArgs e)
        {
            SyncGetContent();
        }
        public static async void SyncGetContent()
        {
            string Content = await GetContent();
            ParseContent(Content);
        }
        public static async Task<string> GetContent()
        {
            try
            {
                Trace.WriteLine("Получение контента");
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(Url);
                using (HttpWebResponse response = (HttpWebResponse)await request.GetResponseAsync())
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        string Content = await reader.ReadToEndAsync();
                        Trace.WriteLine("Получил контент");
                        return Content;
                    }
                }
            } catch (Exception ex)
            {
                Trace.WriteLine(ex.Message);
                return null;
            }
        }
        public static void ParseContent(string content)
        {
            try
            {
                Trace.WriteLine("Начало парсинга");
                News.Clear();
                HtmlDocument htmlDocument = new HtmlDocument();
                htmlDocument.LoadHtml(content);
                var Doc = htmlDocument.DocumentNode;
                var listNews = Doc.SelectNodes("//div[@class='news']");

                foreach(var item in listNews)
                {
                    string src = item.SelectSingleNode(".//a").GetAttributeValue("href", "none");
                    string name = item.SelectSingleNode(".//div[@class='header']").InnerText;
                    string date = item.SelectSingleNode(".//div[@class='date']").InnerText;

                    DateTime newDate = DateTime.Parse(date);

                    if (newDate.Month != Month) continue;
                    News nNew = new News();
                    nNew.Name = name;
                    nNew.Date = newDate;
                    nNew.Src = src;

                    News.Add(nNew);
                    Console.WriteLine($"{src}, {name}, {newDate}");
                }
                Trace.WriteLine("Завершил парсинг");

            } catch (Exception ex)
            {
                Trace.WriteLine("Ошибка парсинга");
            }
        }
    }
}