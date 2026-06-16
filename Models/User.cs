using System;
using System.Collections.Generic;
using System.Text;

namespace DemoExam.Models
{
    public class User
    {
        public int ID { get; set; } = 0;
        public string Login { get; set; }
        public string Password { get; set; }
        public string Name { get; set; }
        public int FailedLoginsCounter { get; set;} = 0;
        public int Blocked { get; set; } = 0;
        public int IsAdmin { get; set; } = 0;

        public string RoleName
        {
            get
            {
                return IsAdmin == 1 ? "Администраор" : "Пользователь";
            }
        }
    }
}
