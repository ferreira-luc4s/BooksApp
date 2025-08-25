using System;
using SQLite;

namespace BooksApp.Models
{
    public class Livro
    {
        [PrimaryKey, AutoIncrement]
        public int LivId { get; set; }

        [MaxLength(150), NotNull]
        public string LivNome { get; set; }

        public int LivAnoPublicacao { get; set; }

        [MaxLength(20), NotNull]
        public string LivISBN { get; set; }

        
        public string LivObservacoes { get; set; }

        // Relacionamentos
        [NotNull]
        public int AutId { get; set; }  // FK para Autor

        [NotNull]
        public int EdiId { get; set; }  // FK para Editora

        // Propriedades auxiliares (não mapeadas no banco)
        [Ignore]
        public string NomeAutor { get; set; }

        [Ignore]
        public string NomeEditora { get; set; }
    }
}
