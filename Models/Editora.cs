using System;
using SQLite;

namespace BooksApp.Models
{
    public class Editora
    {
        [PrimaryKey, AutoIncrement]
        public int EdiId { get; set; }

        [MaxLength(100), NotNull]
        public string Nome { get; set; }

        [MaxLength(10)]
        public string Sigla { get; set; }

        public string Observacoes { get; set; }

        // Alias para manter compatibilidade com o uso de .Id no restante do código
        [Ignore]
        public int Id => EdiId;
    }
}
