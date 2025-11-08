using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class LevelsList : List<Levels>
    {
        public LevelsList() { }
        public LevelsList(IEnumerable<Levels> list) : base(list) { }
        public LevelsList(IEnumerable<BaseEntity> list) : base(list.Cast<Levels>().ToList()) { }
    }
}
