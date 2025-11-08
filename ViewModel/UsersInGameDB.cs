using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UsersInGameDB : BaseDB
    {
        public UsersInGameList SelectAll()
        {
            command.CommandText = $"SELECT * FROM UsersInGameTBL";
            UsersInGameList usersInGameList = new UsersInGameList(base.Select());
            return usersInGameList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            UsersInGame p = entity as UsersInGame;
            p.GameId = GamesDB.SelectById((int)reader["GameId"]);
            p.UserId = UserDB.SelectById((int)reader["UserId"]);
            p.RoleId = RoleDB.SelectById((int)reader["RoleId"]);
            base.CreateModel(entity);
            return p;
        }
        public override BaseEntity NewEntity()
        {
            return new UsersInGame();
        }
        static private UsersInGameList list = new UsersInGameList();

        public static UsersInGame SelectById(int id)
        {
            UsersInGameDB db = new UsersInGameDB();
            list = db.SelectAll();

            UsersInGame g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            UsersInGame u = entity as UsersInGame;
            if (u != null)
            {
                string sqlStr = $"DELETE FROM UsersInGameTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", u.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            UsersInGame u = entity as UsersInGame;
            if (u != null)
            {
                string sqlStr = $"Insert INTO UsersInGameTBL (GameId,UserId,RoleId) VALUES " +
                    $"(@uGameId,@uUserId,@uRoleId)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@uGameId", u.GameId.Id));
                command.Parameters.Add(new OleDbParameter("@uUserId", u.UserId.Id));
                command.Parameters.Add(new OleDbParameter("@uRoleId", u.RoleId.Id));
            }
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            UsersInGame u = entity as UsersInGame;
            if (u != null)
            {
                string sqlStr = $"UPDATE UsersInGameTBL SET GameId=@uGameId, " +
                    $"UserId=@uUserId, RoleId=@uRoleId WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@uGameId", u.GameId.Id));
                command.Parameters.Add(new OleDbParameter("@uUserId", u.UserId.Id));
                command.Parameters.Add(new OleDbParameter("@uRoleId", u.RoleId.Id));
                command.Parameters.Add(new OleDbParameter("@id", u.Id));
            }
        }
    }
}
