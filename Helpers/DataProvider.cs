using Dapper;
using DemoExam.Models;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Text;

namespace DemoExam.Helpers
{
    class DataProvider
    {
        static string connectionString = "Server = localhost; User ID = root; Password = rootpass; Database = demodb";

        public User? getUserByLogin(string login)
        {
            using (MySqlConnection db = new MySqlConnection(connectionString)) {
                return db.QueryFirstOrDefault<User>(
                    "SELECT * FROM User WHERE User.Login = @login", new { login }); 
            }
        }

        public void udateUserFailLoginsCounter(int userID, int newCounter)
        {
            using (MySqlConnection db = new MySqlConnection(connectionString))
            {
                db.Execute(
                    "UPDATE User SET FailedLoginsCounter = @newCounter WHERE User.ID = @userID",
                    new { newCounter, userID }
                );
            }
        }

        public IEnumerable<User>? getAllUsers()
        {
            using(MySqlConnection db = new MySqlConnection(connectionString))
            {
                return db.Query<User>(
                    "SELECT * FROM User");
            }
        }

        public void updateUser(User user)
        {
            using(MySqlConnection db = new MySqlConnection(connectionString))
            {
                db.Execute(
                    "UPDATE User SET Name = @Name, Login = @Login, Password = @Password, Blocked = @Blocked, FailedLoginsCounter = @FailedLoginsCounter, IsAdmin = @IsAdmin WHERE ID = @ID",
                    user
                );
            }
        }
        public void addUser(User user)
        {
            using (MySqlConnection db = new MySqlConnection(connectionString))
            {
                db.Execute(
                    "INSERT INTO User Name, Login, Password, Blocked, FailedLoginsCounter, IsAdmin VALUES (@Name, @Login, @Password, @Blocked, @FailedLoginsCounter, @IsAdmin)",
                    user
                );
            }
        }
    }
}
