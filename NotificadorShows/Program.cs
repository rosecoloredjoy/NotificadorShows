using Microsoft.Toolkit.Uwp.Notifications;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Http;
using System.Security.Policy;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Xml;
namespace NotificadorShows
{
    class Program
    {
        static string[] rssFeeds =
               {
                    "https://g1.globo.com/rss/g1/",
                    "https://rss.cnnbrasil.com.br/rss/",
                    "https://www.tecmundo.com.br/rss"
                };

        static HashSet<string> linksVistos = new HashSet<string>();
        static async Task Main(string[] args)
        {


            ToastNotificationManagerCompat.OnActivated += toastArgs =>
            {
                try
                {
                    Process.Start(new ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
                catch
                {
                    Console.WriteLine("Erro ao abrir o link.");
                }

                var toastArguments = ToastArguments.Parse(toastArgs.Argument);

                if (toastArguments.Contains("url"))
                {
                    var url = toastArguments["url"];

                    System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                    {
                        FileName = url,
                        UseShellExecute = true
                    });
                }
            };

            while (true)
                {
                   
                    Console.Clear();
                    Console.WriteLine("Verificando notícias...");
                    Console.WriteLine(DateTime.Now);
                    Console.WriteLine();

                    var filtro = await VerificarNoticias();

                    foreach (var noticia in filtro)
                    {
                        if (!linksVistos.Contains(noticia.Link))
                        {
                            Console.WriteLine(noticia);
                            Notificacao(noticia);
                            linksVistos.Add(noticia.Link);
                        }
                    }

                    Console.WriteLine("\nPróxima verificação em 10 minutos...");
                    await Task.Delay(TimeSpan.FromMinutes(10));

                }

        }

        static async Task<List<Noticia>> VerificarNoticias()
        {
            // Lógica para verificar novas notícias e enviar notificações

            var palavras = File.ReadAllLines("palavras.txt");
            List<Noticia> todasNoticias = new List<Noticia>();


            HttpClient client = new HttpClient();
            foreach (var url in rssFeeds)
            {
                string xmlString = await client.GetStringAsync(url);

                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlString);

                XmlNodeList items = doc.GetElementsByTagName("item");

                foreach (XmlNode node in items)
                {
                    XmlElement element = (XmlElement)node;

                    Noticia noticia = new Noticia
                    {
                        Titulo = element["title"]?.InnerText,
                        Link = element["link"]?.InnerText,
                        Descricao = element["description"]?.InnerText
                    };

                    todasNoticias.Add(noticia);
                }
            }

            var filtro = todasNoticias
                .Where(n => palavras.Any(p =>
                    (n.Titulo != null && n.Titulo.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (n.Descricao != null && n.Descricao.IndexOf(p, StringComparison.OrdinalIgnoreCase) >= 0)
                ))
                .ToList();

            return filtro;
        }

        string LimparHtml(string texto)
        {
            return Regex.Replace(texto, "<.*?>", "");
        }

        static void Notificacao(Noticia noticia)
        {
                       new ToastContentBuilder()
                     .AddText("Nova notícia!")
                     .AddText(noticia.Titulo)
                     .AddArgument("url", noticia.Link)
                     .Show();
        }
    }

}