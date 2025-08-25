using System;
using SQLite;

namespace BooksApp.Models
{
    public class Autor
    {
        [PrimaryKey, AutoIncrement]
        public int AutId { get; set; }

        [MaxLength(100), NotNull]
        public string AutNome { get; set; }

        [MaxLength(100)]
        public string AutPseudonimo { get; set; }

        public string AutObservacoes { get; set; }
    }
}
