    using Model;
using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    public class UserDB : PersonDB
    {
        public UserList SelectAll()
        {
            command.CommandText = $"SELECT " +
                $"PersonTBL.*, UserTBL.UserName, UserTBL.Score\r\nFROM " +
                $"(PersonTBL INNER JOIN\r\nUserTBL ON PersonTBL.Id = UserTBL.Id)";
            UserList uList = new UserList(base.Select());
            return uList;
        }

        protected override BaseEntity CreateModel(BaseEntity entity)
        {
            User u = entity as User;
            u.UserName = reader["UserName"].ToString();
            u.Score = (int)reader["Score"];
            base.CreateModel(entity);
            return u;
        }
        public override BaseEntity NewEntity()
        {
            return new User();
        }
        static private UserList list = new UserList();

        public static User SelectById(int id)
        {
            UserDB db = new UserDB();
            list = db.SelectAll();

            User u = list.Find(item => item.Id == id);
            return u;
        }
        protected override void CreateUpdatedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            User u = entity as User;
            if (u != null)
            {
                string sqlStr = $"UPDATE UserTBL SET UserName=@uUserName, " +
                    $"Score=@uScore WHERE ID=@id";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@uUserName", u.UserName));
                command.Parameters.Add(new OleDbParameter("@uScore", u.Score));
                command.Parameters.Add(new OleDbParameter("@id", u.Id));
            }
        }
        public override void Update(BaseEntity entity)
        {
            User user = entity as User;
            if (user != null)
            {
                updated.Add(new ChangeEntity(base.CreateUpdatedSQL, entity));
                updated.Add(new ChangeEntity(this.CreateUpdatedSQL, entity));
            }
        }
        protected override void CreateInsertdSQL(BaseEntity entity, OleDbCommand cmd)
        {
            User u = entity as User;
            if (u != null)
            {
                string sqlStr = $"Insert INTO UserTBL (id,UserName,Score) VALUES " +
                    $"(@id,@uUserName,@uScore)";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@id", u.Id));
                command.Parameters.Add(new OleDbParameter("@uUserName", u.UserName));
                command.Parameters.Add(new OleDbParameter("@uScore", u.Score));

            }
        }
        public override void Insert(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null & entity.GetType() == reqEntity.GetType())
            {
                inserted.Add(new ChangeEntity(base.CreateInsertdSQL, entity));
                inserted.Add(new ChangeEntity(this.CreateInsertdSQL, entity));              
            }
        }

        protected override void CreateDeletedSQL(BaseEntity entity, OleDbCommand cmd)
        {
            User u = entity as User;
            if (u != null)
            {
                string sqlStr = $"DELETE FROM UserTBL where id=@pid";

                command.CommandText = sqlStr;
                command.Parameters.Add(new OleDbParameter("@pid", u.Id));
            }
        }
        public override void Delete(BaseEntity entity)
        {
            BaseEntity reqEntity = this.NewEntity();
            if (entity != null & entity.GetType() == reqEntity.GetType())
            {
                deleted.Add(new ChangeEntity(base.CreateDeletedSQL, entity));
                deleted.Add(new ChangeEntity(this.CreateDeletedSQL, entity));
            }
        }
    }
}
