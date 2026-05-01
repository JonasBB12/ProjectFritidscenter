using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFritidscenter.Classes
{
    public class Activity
    {
        private string? Name { get; set; }
        private int MaxAttendees { get; set; }
        public virtual string Start() { return "Started activity"; }
        public override string ToString() { return $"{Name} - ({MaxAttendees})"; }
        public string GetName() { return string.IsNullOrEmpty(Name) ? "No name found" : Name; }
        public int GetMaxAtt() { return MaxAttendees; }
        public void SetName(string name) { Name = name; }
        public void SetMaxAtt(int maxAttendees) { MaxAttendees = maxAttendees; }
        public Activity() { }
        public Activity(string name, int maxAttendees) { Name = name; MaxAttendees = maxAttendees; }
    }
}
