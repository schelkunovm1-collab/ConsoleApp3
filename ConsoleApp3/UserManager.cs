using System.Collections.Generic;

namespace ConsoleApp3
{
    public class UserManager
    {
        private List<string> _users = new List<string>();
        private int _count;
        private string _lastUser;

        public void AddUser(string username)
        {
            _users.Add(username);
            _count++;
        }

        public bool RemoveUser(string username)
        {
            bool result = _users.Remove(username);
            if (result) _count--;
            return result;
        }
    }
}