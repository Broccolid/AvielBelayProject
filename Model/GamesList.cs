using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class GamesList : List<Games>
    {
        public GamesList() { }
        public GamesList(IEnumerable<Games> list) : base(list) { }
        public GamesList(IEnumerable<BaseEntity> list) : base(list.Cast<Games>().ToList()) { }
    }
}
