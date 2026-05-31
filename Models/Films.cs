using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cinema.Models
{
    public class Films
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Genre { get; set; }
        public int Duration { get; set; }      // в минутах
        public string AgeRestriction { get; set; }  // 6+, 12+, 16+, 18+
        public string Description { get; set; }
        public int Rating { get; set; }  // рейтинг от 1 до 10
    }
}
