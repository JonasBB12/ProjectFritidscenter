using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFritidscenter.Classes
{
    public class YogaActivity : Activity
    {
        public override string Start()
        {
            return $"Started yoga activity {GetName()}";
        }
        public YogaActivity() { }
        public YogaActivity(string name, int maxAttendees) { SetName(name); SetMaxAtt(maxAttendees); }
    }
}
