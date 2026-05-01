using ProjectFritidscenter.Classes;

namespace ProjectFritidscenter
{
    // Main Program
    internal class Program
    {
        static List<Member> members { get; set; } = new List<Member>();
        static List<Activity> activities { get; set; } = new List<Activity>();
        static List<Booking> bookings { get; set; } = new List<Booking>();
        static void Main(string[] args)
        {
            AddDefault();
            var running = true;
            string? errorMessage = null;
            while (running) {
                Console.Clear();
                if (!string.IsNullOrEmpty(errorMessage)) { Console.WriteLine(errorMessage); errorMessage = null; }
                Console.WriteLine("Choose an action: ");
                Console.WriteLine("-------------------");
                Console.WriteLine("1. Add Member");
                Console.WriteLine("2. Add Activity");
                Console.WriteLine("3. Show Members");
                Console.WriteLine("4. Show Activities");
                Console.WriteLine("5. Create Booking");
                Console.WriteLine("X. Exit");
                Console.WriteLine("-------------------");
                Console.Write("Enter your selection: ");
                var choice = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(choice)) { errorMessage = "Invalid Input"; continue; }
                choice = choice.ToUpper();

                switch (choice)
                {
                    case "1":
                        AddMember();
                        break;
                    case "2":
                        AddActivity();
                        break;
                    case "3":
                        Show("Members");
                        break;
                    case "4":
                        Show("Activities");
                        break;
                    case "5":
                        AddBooking();
                        break;
                    case "X":
                        running = false;
                        break;
                    default:
                        errorMessage = "Invalid Input";
                        break;

                }
            }
        }

        static void AddMember()
        {
            var running = true;
            var runningPart2 = true;
            string? errorMessage = null;
            var member = new Member();
            while (running)
            {
                Console.Clear();
                if (!string.IsNullOrEmpty(errorMessage)) { Console.WriteLine(errorMessage); errorMessage = null; }
                Console.Write("New member name: ");
                var name = Console.ReadLine();
                if (string.IsNullOrEmpty(name))
                {
                    errorMessage = "Name must not be empty! ";
                    continue;
                }
                member.SetName(name);
                runningPart2 = true;
                while (runningPart2)
                {
                    Console.Clear();
                    if (!string.IsNullOrEmpty(errorMessage)) { Console.WriteLine(errorMessage); errorMessage = null; }
                    Console.Write("New member age: ");
                    var ageString = Console.ReadLine();
                    if (string.IsNullOrEmpty(ageString))
                    {
                        errorMessage = "Age must not be 0 or less! ";
                        continue;
                    }
                    int age = 0;
                    if (!Int32.TryParse(ageString, out age))
                    {
                        errorMessage = "Use a valid number";
                        continue;
                    }
                    member.SetAge(age);
                    while (runningPart2)
                    {
                        Console.Clear();
                        if (!string.IsNullOrEmpty(errorMessage)) { Console.WriteLine(errorMessage); errorMessage = null; }
                        Console.Write("New member email: ");
                        var email = Console.ReadLine();
                        if (string.IsNullOrEmpty(email))
                        {
                            errorMessage = "Email must not be empty! ";
                            continue;
                        }
                        member.SetEmail(email);
                        members.Add(member);
                        Console.WriteLine($"{member.ToString()} has been added.");
                        Console.ReadKey();
                        while (runningPart2)
                        {
                            Console.Clear();
                            Console.Write("Do you want to add another user? y or n: ");
                            var choice = Console.ReadLine();
                            choice = choice?.ToUpper();
                            if (string.IsNullOrEmpty(choice) || choice != "Y" && choice != "N") { errorMessage = "Try again! "; continue; }
                            if (choice == "Y")
                            {
                                runningPart2 = false;
                            }
                            else if (choice == "N")
                            {
                                return;
                            }
                        }
                    }
                }
            }
        }

        static void AddActivity()
        {
            string? errorMessage = null;
            bool runningPart1 = true;
            bool runningPart2 = true;
            bool isChoosing = true;
            Activity newActivity = new Activity();
            while (runningPart1)
            {
                while(isChoosing) 
                {
                    Console.Clear();
                    Console.Write("What activity type do you want?");
                    Console.WriteLine("-------------------");
                    Console.WriteLine("1. Swimming Activity");
                    Console.WriteLine("2. Yoga Activity");
                    Console.WriteLine("3. Custom Activity");
                    Console.WriteLine("-------------------");
                    Console.Write("Choose your answer: ");
                    var choiceIni = Console.ReadLine();
                    if (!string.IsNullOrEmpty(choiceIni))
                    {
                        choiceIni.ToUpper();
                        switch (choiceIni)
                        {
                            case "1":
                                newActivity = new SwimmingActivity();
                                isChoosing = false;
                                break;
                            case "2":
                                newActivity = new YogaActivity();
                                isChoosing = false;
                                break;
                            case "3":
                                newActivity = new Activity();
                                isChoosing = false;
                                break;
                            default:
                                break;
                        }

                    }
                }
                Console.Clear();
                if (!string.IsNullOrEmpty(errorMessage)) { Console.Write(errorMessage); errorMessage = null; }
                Console.Write("Choose activity name: ");
                var name = Console.ReadLine();
                if (string.IsNullOrEmpty(name) || name.Length == 0) { errorMessage = "Activity name must not be empty! "; continue; }
                newActivity.SetName(name);
                runningPart2 = true;
                while (runningPart2)
                {
                    Console.Clear();
                    if (!string.IsNullOrEmpty(errorMessage)) { Console.Write(errorMessage); errorMessage = null; }
                    Console.Write("Activity max attendees: ");
                    var maxAttString = Console.ReadLine();
                    if (string.IsNullOrEmpty(maxAttString))
                    {
                        errorMessage = "Max attendees must not be 0 or less! ";
                        continue;
                    }
                    int maxAtt = 0;
                    if (!Int32.TryParse(maxAttString, out maxAtt))
                    {
                        errorMessage = "Use a valid number! ";
                        continue;
                    }
                    newActivity.SetMaxAtt(maxAtt);
                    activities.Add(newActivity);
                    Console.WriteLine(newActivity.ToString());
                    Console.ReadKey();
                    while (runningPart2)
                    {
                        Console.Write("Do you want to add another activity? y or n: ");
                        var choice = Console.ReadLine();
                        choice = choice?.ToUpper();
                        if (string.IsNullOrEmpty(choice) || choice != "Y" && choice != "N") { errorMessage = "Try again! "; continue; }
                        if (choice == "Y")
                        {
                            runningPart2 = false;
                            isChoosing = true;
                        }
                        else if (choice == "N")
                        {
                            return;
                        }
                    }
                }
            }
        }

        static void AddBooking()
        {
            bool runningPart1 = true;
            bool runningPart2 = true;
            string? errorMessage = null;
            Booking newBooking = new Booking();
            while (runningPart1)
            {
                Console.Clear();
                if (!string.IsNullOrEmpty(errorMessage)) { Console.Write(errorMessage); errorMessage = null; }
                Console.Write("Choose your Activity (Name): ");
                var query = Console.ReadLine();
                if (string.IsNullOrEmpty(query)) { continue; }
                var activity = activities.Where(a => a.GetName().Contains(query)).FirstOrDefault();
                if (activity == null) { errorMessage = "No activity found! "; continue; }
                bool isChoosing1 = true;
                while (isChoosing1)
                {
                    Console.Write($"Is '{activity?.GetName()}' the right activity? y or n: ");
                    var choice = Console.ReadLine();
                    choice = choice?.ToUpper();
                    if (string.IsNullOrEmpty(choice) || choice != "Y" && choice != "N") { errorMessage = "Try again! "; continue; }
                    if (choice == "Y")
                    {
                        var bookingCount = bookings.Where(c => c.GetActivity() == activity).Count();
                        if (bookingCount >= activity?.GetMaxAtt()) { errorMessage = "Max Attendees has been reached for this activity unforturnately you cannot book it. "; continue; }
                        isChoosing1 = false;
                        newBooking.SetActivity(activity!);
                    }
                    else if (choice == "N")
                    {
                        isChoosing1 = false;
                        errorMessage = "Try again! ";
                        continue;
                    }
                }
                while (runningPart2)
                {
                    if (!string.IsNullOrEmpty(errorMessage)) { Console.Write(errorMessage); errorMessage = null; }
                    Console.Write("Choose your Member (Name): ");
                    var queryMember = Console.ReadLine();
                    if (string.IsNullOrEmpty(queryMember)) { continue; }
                    var member = members.Where(a => a.GetName().Contains(query)).FirstOrDefault();
                    if (member == null) { errorMessage = "No member found! "; continue; }
                    bool isChoosing2 = true;
                    while (isChoosing2)
                    {
                        Console.Write($"Is '{member?.GetName()}' the right member? y or n: ");
                        var choice2 = Console.ReadLine();
                        choice2 = choice2?.ToUpper();
                        if (string.IsNullOrEmpty(choice2) || choice2 != "Y" && choice2 != "N") { errorMessage = "Try again! "; continue; }
                        if (choice2 == "Y")
                        {
                            var check = bookings.Where(c => c.GetActivity() == activity && c.GetMember() == member);
                            if (check.Any()) { errorMessage = "A booking with this member and activity already exists. "; continue; }
                            newBooking.SetMember(member!);
                            bookings.Add(newBooking);
                            isChoosing2 = false;
                        }
                        else if (choice2 == "N")
                        {
                            isChoosing2 = false;
                            errorMessage = "Try again! ";
                            continue;
                        }
                    }

                }
            }
        }
        static void Show(string type)
        {
            Console.Clear();
            if (type == null)
                return;
            if (type == "Members")
            {
                if (members.Count() <= 0)
                {
                    Console.WriteLine("No Members found.");
                    Console.ReadKey();
                    return;
                }
                foreach (var member in members)
                {
                    Console.WriteLine(member.ToString());
                }
                Console.ReadKey();
            }
            else if (type == "Activities")
            {
                if (activities.Count() <= 0)
                {
                    Console.WriteLine("No Activities found.");
                    Console.ReadKey();
                    return;
                }
                foreach (var activity in activities)
                {
                    Console.WriteLine(activity.ToString());
                }
                Console.ReadKey();
            }
        }

        static void AddDefault()
        {
            Member member1 = new Member("Hans Nieman", 42, "HansNieman@gmail.com");
            Member member2 = new Member("Levi Rossman", 34, "LeviRossman@gmail.com");
            members.Add(member1);
            members.Add(member2);
            SwimmingActivity swimActivity = new SwimmingActivity("FunSwim", 20);
            YogaActivity yogaActivity = new YogaActivity("FunYoga", 12);
            activities.Add(swimActivity);
            activities.Add(yogaActivity);
        }
    }
}
