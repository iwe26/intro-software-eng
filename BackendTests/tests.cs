using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using IntroSE.Kanban.Backend.ServiceLayer;
using Microsoft.VisualBasic;

namespace BackendTests
{
    internal class tests
    {
        public static void Main(String[] args)
        {
            //create a new instance of the service factory\
            ServiceFactory sf = new ServiceFactory();
            sf._bs.loadData();
            testRegister(sf);
            testLogout(sf);
            testLogin(sf);
            testCreateBoard(sf);
            testDeleteBoard(sf);
            testCreateTask(sf);
            testSetLimit(sf);
            testSetLimit2(sf);
            testCreateTask(sf);
            testCreateTask2(sf);
            testUpdateTitle(sf);
            testUpdateTitle2(sf);
            testUpdateDescription(sf);
            testUpdateDescription2(sf);
            testUpdateDueDate(sf);
            testUpdateDueDate2(sf);
            testInProgress(sf);
            testGetUserBoards(sf);
            testGetBoardColumns(sf);
            testLeaveBoard(sf);
            testAssignTask(sf);
            testTransferOwnership(sf);
        }
        public static void testRegister(ServiceFactory sf)
        {
            sf._us.Register("mike@ninja.com", "1234567891Oii"); //good
            sf._us.Register("mike@ninja.com", "2467abcD"); //user email already exists dont matter the password
            sf._us.Register("roe@gmail.com", "1234567891Oii"); //good
            sf._us.Register("roe@gmail.com", "1234567891Oii"); //user already exists
            sf._us.Register("amittopG@gmail.com", "roieMid123"); //good
            sf._us.Register("orthek@post.bgu.ac.il", "Ab12"); //password too short
            sf._us.Register("almogthek@post.bgu.ac.il", "Abc123456789101112341"); //password too long
            sf._us.Register("asafthek@post.bgu.ac.il", "A123456"); //password dont have small letter
            sf._us.Register("keinanthek@post.bgu.ac.il", "Abcdefgh"); //password dont have digit
            sf._us.Register("talthek@post.bgu.ac.il", "b12567656"); //password dont have capital letter
            sf._us.Register("jon@gmail.com", "123456789");//password dont have capital letter and small letter
            sf._us.Register("roegmail.com", "1234567891Oii"); //email dont have @
            sf._us.Register("roe @gmail.com", "1234567891Oii"); //email have space
            sf._us.Register("", "1234567891Oii"); //email is empty
            sf._us.Register(null, "1234567891Oii"); //email is null
            sf._us.Register("abumohamad@gmail.com", null); //password is null
            sf._us.Register("abujamal@gmail.com", ""); //password is empty
        }
        public static void testLogin(ServiceFactory sf)
        {
            sf._us.Login("mike@ninja.com", "1234567891Oii");//good
            sf._us.Login("mike@ninja.com", "1234567891Oii"); //user already logged in
            sf._us.Login("roe@gmail.com", "1234567891Oi"); //wrong password
            sf._us.Login("roe@gmail.com", "1234567891Oii"); //good
            sf._us.Login("amittopG@gmail.com", "roieMid123"); //good
            sf._us.Login("speed@gmail.com", "gulpGulp2000"); //user dont exists
            testLogin2(sf);
        }
        //test login with user that has just registered
        public static void testLogin2(ServiceFactory sf)
        {
            sf._us.Register("beni@ninja.com", "Tsadik10");
            sf._us.Login("beni@ninja.com", "Tsadik10");
        }
        public static void testLogout(ServiceFactory sf)
        {
            sf._us.Logout("mike@ninja.com"); //good
            sf._us.Logout("amittopG@gmail.com"); //good
            sf._us.Logout("roe@gmail.com"); //good
            testLogout2(sf);
            testLogout3(sf);
            testLogout4(sf);

        }
        //test logout with user that is not logged in
        public static void testLogout2(ServiceFactory sf)
        {
            sf._us.Register("jon@gmail.com", "1234Jon");
            sf._us.Logout("jon@gmail.com");
            sf._us.Logout("jon@gmail.com");
        }
        //test logout with user that hasnt logged in yet and only registered
        public static void testLogout3(ServiceFactory sf)
        {
            sf._us.Register("jon@gmail.com", "1234Jon");
            sf._us.Logout("jon@gmail.com");
        }
        //test logout with user that is not registered
        public static void testLogout4(ServiceFactory sf)
        {
            sf._us.Logout("elad@gmail.com");
        }
        public static void testCreateBoard(ServiceFactory sf)
        {
            sf._bs.CreateBoard("amittopG@gmail.com", "supreme leader"); //good
            sf._bs.CreateBoard("amittopG@gmail.com", "myBoard"); //good
            sf._bs.CreateBoard("amittopG@gmail.com", "myBoard"); //board already exists
            sf._bs.CreateBoard("amittopG@gmail.com", ""); //board name is empty
            sf._bs.CreateBoard("amittopG@gmail.com", "    "); //board name is only spaces
            sf._bs.CreateBoard("amittopG@gmail.com", "roeisBoard"); //good
            sf._bs.CreateBoard("amittopG@gmail.com", null); //board name is null
            sf._bs.CreateBoard("amittopG@gmail.com", "11122005"); //good
            sf._bs.CreateBoard("elad@gmail.com", "supreme leader"); //user dont exists
        }
        public static void testDeleteBoard(ServiceFactory sf)
        {
            sf._bs.DeleteBoard("roe@gmail.com", "myBoard"); //user dont have this board
            sf._bs.DeleteBoard("amittopG@gmail.com", "bomboBoard"); //board dont exists
            sf._bs.DeleteBoard("amittopG@gmail.com", "roeisBoard"); //good
            sf._bs.DeleteBoard("amittopG@gmail.com", "roeisBoard"); //board dont exists
        }
        public static void testSetLimit(ServiceFactory sf)
        {
            sf._bs.SetLimit("amittopG@gmail.com", "myBoard", 0, 2);
            sf._bs.SetLimit("amittopG@gmail.com", "supreme leader", 1, 0); //cant be 0
            sf._ts.CreateTask("amittopG@gmail.com", "myBoard", "sit on chair", "must sit on the chair", new DateTime(2024, 7, 12, 16, 34, 12)); //good
            sf._ts.CreateTask("amittopG@gmail.com", "myBoard", "make roie happy", "give roie things that will make him smile", new DateTime(2035, 7, 12, 16, 34, 12)); //good full column
            sf._ts.CreateTask("amittopG@gmail.com", "myBoard", "order new corvete v8 engine", "go on ebay and try to find a cheap and good engine", new DateTime(2026, 12, 12, 16, 34, 12)); //Over limit 
            sf._ts.CreateTask("amittopG@gmail.com", "supreme leader", "get bomb", "ask nadal to make pointy scary bomb", new DateTime(2024, 7, 12, 16, 34, 12)); //good
            sf._bs.SetLimit("amittopG@gmail.com", "supreme leader", 1, 2); //good
            sf._ts.MoveColumn("amittopG@gmail.com", "supreme leader", 1,1); //good
            sf._bs.SetLimit("amittopG@gmail.com", "supreme leader", 1, 2); //good
            sf._bs.SetLimit("amittopG@gmail.com", "supreme leader", 2, 2); //good
            sf._ts.MoveColumn("amittopG@gmail.com", "supreme leader", 2,1); //good
            testSetLimit2(sf);
        }
        //test set limit to a limit smaller than the amount of tasks in the column
        public static void testSetLimit2(ServiceFactory sf)
        {
            sf._bs.CreateBoard("amittopG@gmail.com", "testBoard2"); 
            sf._ts.CreateTask("amittopG@gmail.com","testBoard2","go home","get on train and go home",new DateTime(2024, 7, 12, 16, 34, 12));
            sf._ts.CreateTask("amittopG@gmail.com", "testBoard2", "go on zoom", "join zoom meeting", new DateTime(2024, 7, 12, 16, 34, 12));
            sf._bs.SetLimit("amittopG@gmail.com", "testBoard2", 0, 1);
        }
        

        public static void testCreateTask(ServiceFactory sf)
        {
            sf._bs.CreateBoard("amittopG@gmail.com", "taskTestBoard");
            sf._ts.CreateTask("amittopG@gmail.com,","taskTestBoard","sit on chair","must sit on the chair",new DateTime(2024, 7, 12, 16, 34, 12)); //good
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard", "make roie happy", "give roie things that will make him smile", new DateTime(2035, 7, 12, 16, 34, 12)); //good
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard", "order new corvete v8 engine", "go on ebay and try to find a cheap and good engine", new DateTime(2026, 12, 12, 16, 34, 12)); //good
            
        }

        //test create task with incorrect input
        public static void testCreateTask2(ServiceFactory sf){
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard", "", "must sit on the chair", new DateTime(2024, 7, 12, 16, 34, 12)); //Title is illegal
            sf._ts.CreateTask("amittopG@gmail.com", "boardThatDoesntExist", "Sit on chair", "must sit on the chair", new DateTime(2024, 7, 12, 16, 34, 12)); //Board doesn't exist
            sf._ts.CreateTask("amitbottomG@gmail.com", "taskTestBoard", "Sit on chair", "must sit on the chair", new DateTime(2024, 7, 12, 16, 34, 12)); //Email doesn't exist
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard", "Sit on chair", "must sit on the chair", new DateTime(2020, 7, 12, 16, 34, 12)); //Date is in the past
            sf._bs.SetLimit("amittopG@gmail.com", "taskTestBoard", 0, 3);
            sf._ts.CreateTask("amittopG@gmail.com,","taskTestBoard","Finish run goal","run 10KM",new DateTime(2024, 7, 12, 16, 34, 12)); //Limit reached
        }
        
        public static void testMoveColumn(ServiceFactory sf)
        {
            sf._bs.CreateBoard("amittopG@gmail.com", "taskTestBoard2");//test move on board with 7 tasks
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard2", "Review Code", "Review the code for the latest feature", new DateTime(2025, 11, 1, 10, 0, 0));
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard2", "Write Documentation", "Write documentation for the new API", new DateTime(2028, 11, 12, 14, 0, 0));
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard2", "Refactor Module", "Refactor the user authentication module", new DateTime(2030, 12, 13, 16, 0, 0));
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard2", "Fix Bugs", "Fix reported bugs in the issue tracker", new DateTime(2025, 3, 4, 9, 0, 0));
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard2", "Update Dependencies", "Update the project dependencies to their latest versions", new DateTime(2026, 10, 5, 11, 0, 0));
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard2", "Design UI", "Design the UI for the new feature", new DateTime(2050, 1, 6, 13, 0, 0));
            sf._ts.CreateTask("amittopG@gmail.com", "taskTestBoard2", "Test Feature", "Test the new feature in different browsers", new DateTime(3100, 10, 24, 15, 0, 0));

            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 0, 0);//good
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 0,1);//good
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 1,0);//good
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 2,0);//good
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 3,0);//good
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 3,1);//good
            //end state: (0)backlog={4,5,6} (1)in-progress={1,2} (2)done={0,3}
        }

        //test move column with incorrect input
        public static void testMoveColumn2(ServiceFactory sf)
        {
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 0, 2);//cannot move out of done
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 8,0);//task doesnt exist
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 4,1);//no task with such ID in the column
            sf._ts.MoveColumn("amittopG@gmail.com", "boardThatDoesntExist", 4,0);//board doesnt exist
            sf._ts.MoveColumn("amitbottomG@gmail.com", "taskTestBoard2", 5,0);//email doesnt exist
            sf._bs.SetLimit("amittopG@gmail.com", "taskTestBoard", 1, 2);
            sf._ts.MoveColumn("amittopG@gmail.com", "taskTestBoard2", 4,0);//limit reached in column

        }

        
        public static void testUpdateTitle(ServiceFactory sf){
            sf._ts.UpdateTitle("amittopG@gmail.com", "tastTestBoard", 0, 0, "sit on THE chair");//good
            sf._ts.UpdateTitle("amittopG@gmail.com", "tastTestBoard", 1, 0, "make ROEI happy");//good
            sf._ts.UpdateTitle("amittopG@gmail.com", "tastTestBoard", 2, 0, "order A new Corvete v8 engine");//good
        }
        //test update title with incorrect input
        public static void testUpdateTitle2(ServiceFactory sf){
            sf._ts.UpdateTitle("amittopG@gmail.com", "tastTestBoard", 1, 0, "");//title is illegal
            sf._ts.UpdateTitle("amittopG@gmail.com", "tastTestBoard", 3, 0, "sit on THE chair");//ID doesnt exist
            sf._ts.UpdateTitle("amittopG@gmail.com", "tastTestBoard", 2, 2, "order A new Corvete v8 engine");//no task with such ID in the column
            sf._ts.UpdateTitle("amittopG@gmail.com", "boardThatDoesntExist", 0, 0, "sit on THE chair");//board doesnt exist
            sf._ts.UpdateTitle("amitbottomG@gmail.com", "tastTestBoard", 1, 0, "make ROEI happy");//email doesnt exist
        }


        public static void testUpdateDescription(ServiceFactory sf){
            sf._ts.UpdateDescription("amittopG@gmail.com", "tastTestBoard", 0, 0, "must sit on the chair ASAP");//good
            sf._ts.UpdateDescription("amittopG@gmail.com", "tastTestBoard", 1, 0, "give ROEI things that will make him smile");//good
            sf._ts.UpdateDescription("amittopG@gmail.com", "tastTestBoard", 2, 0, "go on ebay and try to find a GOOD and CHEAP engine");//good
        }
        //test update description with incorrect input
        public static void testUpdateDescription2(ServiceFactory sf){
            sf._ts.UpdateDescription("amittopG@gmail.com", "tastTestBoard", 3, 0, "must sit on the chair ASAP");//ID doesnt exist
            sf._ts.UpdateDescription("amittopG@gmail.com", "tastTestBoard", 2, 2, "go on ebay and try to find a GOOD and CHEAP engine");//no task with such ID in the column
            sf._ts.UpdateDescription("amittopG@gmail.com", "boardThatDoesntExist", 0, 0, "must sit on the chair ASAP");//board doesnt exist
            sf._ts.UpdateDescription("amitbottomG@gmail.com", "tastTestBoard", 1, 0, "give ROEI things that will make him smile");//email doesnt exist
        }

        
        public static void testUpdateDueDate(ServiceFactory sf){
            sf._ts.UpdateDueDate("amittopG@gmail.com", "tastTestBoard", 0, 0, new DateTime(2025, 1, 13, 14, 0, 0));//good
            sf._ts.UpdateDueDate("amittopG@gmail.com", "tastTestBoard", 1, 0, new DateTime(2034, 4, 23, 4, 32, 0));//good
            sf._ts.UpdateDueDate("amittopG@gmail.com", "tastTestBoard", 2, 0, new DateTime(2100, 12, 11, 1, 23, 45));//good
        }
        //test update due date with incorrect input
        public static void testUpdateDueDate2(ServiceFactory sf){
            sf._ts.UpdateDueDate("amittopG@gmail.com", "tastTestBoard", 3, 0, new DateTime(2000, 8, 26, 0, 0, 0));//Date is before creation date
            sf._ts.UpdateDueDate("amittopG@gmail.com", "tastTestBoard", 3, 0, new DateTime(2025, 1, 13, 14, 0, 0));//ID doesnt exist
            sf._ts.UpdateDueDate("amittopG@gmail.com", "tastTestBoard", 2, 2, new DateTime(2034, 4, 23, 4, 32, 0));//no task with such ID in the column
            sf._ts.UpdateDueDate("amittopG@gmail.com", "boardThatDoesntExist", 0, 0, new DateTime(2025, 1, 13, 14, 0, 0));//board doesnt exist
            sf._ts.UpdateDueDate("amitbottomG@gmail.com", "tastTestBoard", 1, 0, new DateTime(2100, 12, 11, 1, 23, 45));//email doesnt exist
        }
        public static void testInProgress(ServiceFactory sf)
        {
            sf._bs.GetAllInProgressTasks("amittopG@gmail.com");
            sf._bs.GetAllInProgressTasks("amitbottomG@gmail.com");
        }
        public static void testGetUserBoards(ServiceFactory sf)
        {
            Console.WriteLine(sf._bs.GetUserBoards("amittopG@gmail.com"));
            sf._bs.GetUserBoards("amitbottomG@gmail.com");
            sf._us.Register("ido@ninga.com", "bergay3823IS"); 
            sf._bs.GetUserBoards("ido@ninga.com");
        }
        public static void testGetBoardColumns(ServiceFactory sf)
        {
            sf._bs.JoinBoard("amittopG@gmail.com", 0);        
            sf._bs.JoinBoard("amittopG@gmail.com", 8);
            sf._bs.CreateBoard("ido@ninga.com", "royegaboards");
            sf._bs.CreateBoard("ido@ninga.com", "roydontknowfibershit");
            foreach (int id in sf._bs.GetUserBoards("ido@ninga.com"))
                {
                    sf._bs.JoinBoard("amittopG@gmail.com", id);
                }
        }
        public static void testLeaveBoard(ServiceFactory sf)
        {
            sf._bs.JoinBoard("ido@ninga.com", 0);
            sf._bs.LeaveBoard("ido@ninga.com", 0);
            sf._bs.LeaveBoard("ido@ninga.com", 0);
            sf._bs.LeaveBoard("amittopG@gmail.com", 0);
        }
        public static void testAssignTask(ServiceFactory sf)
        {
            sf._ts.AssignTask("amittopG@gmail.com", "supreme leader", 0,0, "ido@ninga.com");
            sf._ts.AssignTask("amittopG@gmail.com", "supreme leader", 0,20, "ido@ninga.com");
            sf._ts.AssignTask("amittopG@gmail.com", "shithead", 0,0, "ido@ninga.com");
        }
        public static void testTransferOwnership(ServiceFactory sf)
        {
            sf._bs.TransferOwnership("amittopG@gmail.com", "amittopG@gmail.com", "supreme leader");
            sf._bs.TransferOwnership("ido@ninga.com", "amittopG@gmail.com", "supreme leader");
            sf._bs.TransferOwnership("amittopG@gmail.com", "ido@ninga.com", "supreme leader");
            sf._bs.TransferOwnership("amittopG@gmail.com", "roe@gmail.com", "supreme leader");
        }
    }
}
