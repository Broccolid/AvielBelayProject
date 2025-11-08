using Model;
using ViewModel;
namespace Test1
{
    public class Program
    {
        static void Main(string[] args)
        {

            PersonDB pdb = new();
            PersonList pList = pdb.SelectAll();

            ////select
            //foreach (Person p in pList)
            //    Console.WriteLine(p.FirstName);

            Person newPerson = new Person
            {
                FirstName = "idan",
                LastName = "cohen",
                Pass = "idancoco",
                Mail = "idan@gmail.com",
                DateOfBirth = new DateTime(2008, 01, 10),
            };
            ////insert
            //pdb.Insert(newPerson);
            //int x = pdb.SaveChanges();
            //Console.WriteLine($"{x} rows were inserted");


            Person p = pList[pList.Count - 1];
            ////update
            //p.FirstName += "אאא";
            //pdb.Update(p);
            //int y = pdb.SaveChanges();
            //Console.WriteLine($"{y} rows were updated");

            ////delete
            //pdb.Delete(p);
            //int z = pdb.SaveChanges();
            //Console.WriteLine($"{z} rows were deleted");

            /*-------------------------------------------------------------------------------------------*/

            UserDB udb = new();
            UserList uList = udb.SelectAll();

            ////select
            //foreach (User u in uList)
            //    Console.WriteLine(u.UserName);

            User newUser = new User
            {
                FirstName = "netanel",
                LastName = "belay",
                Pass = "natan321",
                Mail = "nat@gmail.com",
                DateOfBirth = new DateTime(2005, 01, 10),
                UserName = "nati",
                Score = 0
            };

            ////insert
            //udb.Insert(newUser);
            //int x = udb.SaveChanges();
            //Console.WriteLine($"{x} rows were inserted");

            User u = uList[uList.Count - 1];
            ////update
            //u.UserName += "aaa";
            //udb.Update(u);
            //int y = udb.SaveChanges();
            //Console.WriteLine($"{y} rows were updated");

            ////delete
            //udb.Delete(u);
            //int z = udb.SaveChanges();
            //Console.WriteLine($"{z} rows were deleted");

            /*-------------------------------------------------------------------------------------------*/

            AdminDB adb = new();
            AdminList aList = adb.SelectAll();

            ////select
            //foreach (Admin a in aList)
            //    Console.WriteLine(a.FirstName);

            Admin newAdmin = new Admin
            {
                FirstName = "harel",
                LastName = "belay",
                Pass = "h123",
                Mail = "h@gmail.com",
                DateOfBirth = new DateTime(2005, 01, 10)
            };

            ////insert
            //adb.Insert(newAdmin);
            //int x = adb.SaveChanges();
            //Console.WriteLine($"{x} rows were inserted");

            Admin a = aList[aList.Count-1];
            ////update
            //a.FirstName += "aaa";
            //adb.Update(a);
            //int y = adb.SaveChanges();
            //Console.WriteLine($"{y} rows were updated");

            ////delete
            //adb.Delete(a);
            //int z = adb.SaveChanges();
            //Console.WriteLine($"{z} rows were deleted");

            /*-------------------------------------------------------------------------------------------*/
            LevelsDB ldb = new();
            LevelsList lList = ldb.SelectAll();

            ////select
            //foreach (Levels l in lList)
            //    Console.WriteLine(l.Difficulty);

            Levels newLevel = new Levels
            {
                Difficulty = "Impossible"
            };

            ////insert
            //ldb.Insert(newLevel);
            //int x = ldb.SaveChanges();
            //Console.WriteLine($"{x} rows were inserted");

            Levels l = lList[lList.Count - 1];
            ////update
            //l.Difficulty += "aaa";
            //ldb.Update(l);
            //int y = ldb.SaveChanges();
            //Console.WriteLine($"{y} rows were updated");

            ////delete
            //ldb.Delete(l);
            //int z = ldb.SaveChanges();
            //Console.WriteLine($"{z} rows were deleted");

            /*-------------------------------------------------------------------------------------------*/

            GamesDB gdb = new();
            GamesList gList = gdb.SelectAll();

            ////select
            //foreach (Games g in gList)
            //    Console.WriteLine(g.WhoOpened);

            Games newGame = new Games
            {
                LevelsId = lList[2],
                WhoOpened = uList[3],
                DateOfPlay = new DateTime(2025, 10, 05)
            };

            ////insert
            //gdb.Insert(newGame);
            //int x = gdb.SaveChanges();
            //Console.WriteLine($"{x} rows were inserted");

            Games g = gList[gList.Count - 1];
            ////update
            //g.LevelsId = lList[0];
            //gdb.Update(g);
            //int y = gdb.SaveChanges();
            //Console.WriteLine($"{y} rows were updated");

            ////delete
            //gdb.Delete(g);
            //int z = gdb.SaveChanges();
            //Console.WriteLine($"{z} rows were deleted");

            /*-------------------------------------------------------------------------------------------*/


            RoleDB rdb = new();
            RoleList rList = rdb.SelectAll();

            ////select
            //foreach (Role r in rList)
            //    Console.WriteLine(r.Type);

            Role newRole = new Role
            {
                Type = "Spectator"
            };

            ////insert
            //rdb.Insert(newRole);
            //int x = rdb.SaveChanges();
            //Console.WriteLine($"{x} rows were inserted");

            Role r = rList[rList.Count-1];
            ////update
            //r.Type += "aaa";
            //rdb.Update(r);
            //int y = rdb.SaveChanges();
            //Console.WriteLine($"{y} rows were updated");

            ////delete
            //rdb.Delete(r);
            //int z = rdb.SaveChanges();
            //Console.WriteLine($"{z} rows were deleted");


            /*-------------------------------------------------------------------------------------------*/

            UsersInGameDB uigdb = new();
            UsersInGameList uigList = uigdb.SelectAll();

            ////select
            //foreach (UsersInGame uig in uigList)
            //    Console.WriteLine(uig.Id);

            UsersInGame newUserInGame = new UsersInGame
            {
                GameId = gList[0],
                RoleId = rList[0],
                UserId = uList[4]
            };

            ////insert
            //uigdb.Insert(newUserInGame);
            //int x = uigdb.SaveChanges();
            //Console.WriteLine($"{x} rows were inserted");

            UsersInGame uig = uigList[uigList.Count - 1];
            ////update
            //uig.UserId = uList[0];
            //uigdb.Update(uig);
            //int y = uigdb.SaveChanges();
            //Console.WriteLine($"{y} rows were updated");

            ////delete
            //uigdb.Delete(uig);
            //int z = uigdb.SaveChanges();
            //Console.WriteLine($"{z} rows were deleted");

        }
    }
}
