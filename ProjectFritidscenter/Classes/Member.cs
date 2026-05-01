using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFritidscenter.Classes
{
    public class Member
    {
        private string? Name { get; set; }
        private int Age { get; set; }
        private string? Email { get; set; }
        public override string ToString() { return $"{Name} ({Age} - {Email})"; }
        public string GetName() { return string.IsNullOrEmpty(Name) ? "No name found" : Name; }
        public int GetAge() { return Age; }
        public string GetEmail() { return string.IsNullOrEmpty(Email) ? "No email found" : Email; }
        public void SetName(string name) {  Name = name; }
        public void SetAge(int age) { Age = age; }
        public void SetEmail(string email) { Email = email; }
        public Member() { }
        public Member(string? name, int age, string? email)
        {
            Name = name;
            Age = age;
            Email = email;
        }
    }
}
