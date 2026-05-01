using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectFritidscenter.Classes
{
    internal class Booking
    {
        private Member BookingMember { get; set; } = new Member();
        private Activity BookedActivity { get; set; } = new Activity();
        
        public Member GetMember()
        {  
            return BookingMember; 
        }
        public Activity GetActivity()
        {
            return BookedActivity;
        }
        public void SetMember(Member member)
        {
            BookingMember = member;
        }
        public void SetActivity(Activity activity)
        {
            BookedActivity = activity;
        }
    }
}
