using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class GamesDB : BaseDB
    {
        public GamesList SelectAll()
        {
            command.CommandText = $"SELECT * FROM GamesTBL";
            GamesList gamesList = new GamesList(base.Select());
            return gamesList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Games p = entity as Games;
            p.LevelsId = LevelsDB.SelectById((int)reader["LevelsId"]);
            p.DateOfPlay = (DateTime)reader["DateOfPlay"];
            p.WhoOpened = UserDB.SelectById((int)reader["WhoOpened"]);
            base.CreateModel(entity);
            return p;
        }
        public override BaseEntity NewEntity()
        {
            return new Games();
        }
        static private GamesList list = new GamesList();

        public static Games SelectById(int id)
        {
            GamesDB db = new GamesDB();
            list = db.SelectAll();

            Games g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Games g = entity as Games;
            if (g != null)
            {
                string sqlStr = $"DELETE FROM GamesTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", g.Id));
            }
        }


        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Games g = entity as Games;
            if (g != null)
            {
                string sqlStr = $"UPDATE GamesTBL SET LevelsId=@gLevelsId, " +
                    $"DateOfPlay=@gDateOfPlay, WhoOpened=@gWhoOpened WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@gLevelsId", g.LevelsId.Id));
                command.Parameters.Add(new OleDbParameter("@gDateOfPlay", g.DateOfPlay));
                command.Parameters.Add(new OleDbParameter("@gWhoOpened", g.WhoOpened.Id));
                command.Parameters.Add(new OleDbParameter("@id", g.Id));

            }
        }
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Games g = entity as Games;
            if (g != null)
            {
                string sqlStr = $"Insert INTO GamesTBL (DateOfPlay,WhoOpened,LevelsId) " +
                    $"VALUES (@gDateOfPlay,@gWhoOpened,@gLevelsId)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@gDateOfPlay", g.DateOfPlay));
                command.Parameters.Add(new OleDbParameter("@gWhoOpened", g.WhoOpened.Id));
                command.Parameters.Add(new OleDbParameter("@gLevelsId", g.LevelsId.Id));
            }
        }

    }
}
