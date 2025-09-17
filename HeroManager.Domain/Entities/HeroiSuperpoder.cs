using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HeroManager.Domain.Entities
{
    public class HeroiSuperpoder
    {
        public int HeroiId { get; set; }
        public Heroi Heroi { get; set; } = default!;
        public int SuperpoderId { get; set; }
        public Superpoder Superpoder { get; set; } = default!;
    }
}
