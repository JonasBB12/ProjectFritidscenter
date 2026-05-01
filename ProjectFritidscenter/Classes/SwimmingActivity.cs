using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace ProjectFritidscenter.Classes
{
    public class SwimmingActivity : Activity
    {
        public override string Start()
        {
            return $"Started swimming activity {GetName()}";
        }
        public SwimmingActivity() { }
        public SwimmingActivity(string name, int maxAttendees) { SetName(name); SetMaxAtt(maxAttendees); }
    }
}
