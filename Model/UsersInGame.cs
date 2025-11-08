using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Model
{
    public class UsersInGame : BaseEntity
    {
        private Games gameId;
        private User userId;
        private Role roleId;
        public Games GameId { get => gameId; set => gameId = value; }
        public User UserId { get => userId; set => userId = value; }
        public Role RoleId { get => roleId; set => roleId = value; }
    }
}
