using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class Levels : BaseEntity
    {
        private string difficulty;
        public string Difficulty { get => difficulty; set => difficulty = value; }
    }
}
