using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeroManager.Domain.Entities
{
    public class Heroi
    {
        public int Id { get; set; }
        public string Nome { get; set; } = default!;
        public string NomeHeroi { get; set; } = default!;
        public DateTime DataNascimento { get; set; }
        public double Altura { get; set; }
        public double Peso { get; set; }

        public ICollection<HeroiSuperpoder> HeroisSuperpoderes { get; set; } = new List<HeroiSuperpoder>();
    }
}
