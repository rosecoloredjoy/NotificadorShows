using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NotificadorShows
{
    public class Noticia
    {
        public string Titulo { get; set; }
        public string Link { get; set; }
        public string DataPublicacao { get; set; }
        public string Descricao { get; set; }
        public override string ToString()
        {
            return $"Título: {Titulo}\n" +
                $"Link: " +  $"{Link}\n" +
                $"Data de Publicação: " + $"{DataPublicacao}\n" +
                $"Descrição: {Descricao}";
        }
    }
}
