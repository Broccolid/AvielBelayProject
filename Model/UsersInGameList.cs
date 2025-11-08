using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UsersInGameList : List<UsersInGame>
    {
        public UsersInGameList() { }
        public UsersInGameList(IEnumerable<UsersInGame> list) : base(list) { }
        public UsersInGameList(IEnumerable<BaseEntity> list) : base(list.Cast<UsersInGame>().ToList()) { }
    }
}
