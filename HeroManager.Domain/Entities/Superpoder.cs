using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeroManager.Domain.Entities
{
    public class Superpoder
    {
        public int Id { get; set; }
        public string? Descricao { get; set; }
        public string SuperpoderNome { get; set; } = default!;
        public ICollection<HeroiSuperpoder> HeroisSuperpoderes { get; set; } = new List<HeroiSuperpoder>();
    }
}
