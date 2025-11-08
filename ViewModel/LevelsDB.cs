using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class LevelsDB : BaseDB
    {
        public LevelsList SelectAll()
        {
            command.CommandText = $"SELECT * FROM LevelsTBL";
            LevelsList levelsList = new LevelsList(base.Select());
            return levelsList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            Levels l = entity as Levels;
            l.Difficulty = reader["Difficulty"].ToString();
            base.CreateModel(entity);
            return l;
        }
        public override BaseEntity NewEntity()
        {
            return new Levels();
        }
        static private LevelsList list = new LevelsList();

        public static Levels SelectById(int id)
        {
            LevelsDB db = new LevelsDB();
            list = db.SelectAll();

            Levels g = list.Find(item => item.Id == id);
            return g;
        }

        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Levels l = entity as Levels;
            if (l != null)
            {
                string sqlStr = $"UPDATE LevelsTBL SET Difficulty=@lDifficulty WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@lDifficulty", l.Difficulty));
                command.Parameters.Add(new OleDbParameter("@id", l.Id));
            }
        }

        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Levels l = entity as Levels;
            if (l != null)
            {
                string sqlStr = $"Insert INTO LevelsTBL (Difficulty) VALUES (@lDifficulty)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@lDifficulty", l.Difficulty));
            }
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            Levels l = entity as Levels;
            if (l != null)
            {
                string sqlStr = $"DELETE FROM LevelsTBL WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", l.Id));
            }
        }
    }
}
