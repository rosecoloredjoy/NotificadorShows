using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Net.Http;

namespace NotificadorShows
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string url = "https://g1.globo.com/rss/g1/";

            HttpClient client = new HttpClient();
            string xmlString = await client.GetStringAsync(url);

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xmlString);

            XmlNodeList items = xmlDoc.GetElementsByTagName("item");

            List<Noticia> noticias = new List<Noticia>();

            foreach (XmlNode node in items)
            {
                XmlElement element = (XmlElement)node;

                Noticia noticia = new Noticia
                {
                    Titulo = element.GetElementsByTagName("title")[0].InnerText,
                    Link = element.GetElementsByTagName("link")[0].InnerText,
                    DataPublicacao = element.GetElementsByTagName("pubDate")[0].InnerText,
                    Descricao = element.GetElementsByTagName("description")[0].InnerText
                };

                string show = "show";
                string bh = "belo horizonte";


                var filtro = noticias
                    .Where(n =>
                        (n.Titulo != null && (
                            n.Titulo.Contains(show, StringComparison.OrdinalIgnoreCase) &&
                            n.Titulo.Contains(bh, StringComparison.OrdinalIgnoreCase)
                        ))
                        ||
                        (n.Descricao != null && (
                            n.Descricao.Contains(show, StringComparison.OrdinalIgnoreCase) &&
                            n.Descricao.Contains(bh, StringComparison.OrdinalIgnoreCase)
                        ))
                        )
                    .ToList();

                noticias.Add(noticia);

                Console.WriteLine(noticia);

            }
            Console.ReadLine();
        }
    }
}
