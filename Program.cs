namespace clubMemberIndexer
{
    internal class Program
    {
        public const int Size = 15;  // global variable
        class ClubMembers
        {
            private string[] Members = new string[Size];
            public string ClubType { get; set; }
            public string ClubLocation { get; set; }
            public string MeetingDate { get; set; }

            // constructor
            public ClubMembers()
            {
                for (int i = 0; i < Size; i++)
                {
                    Members[i] = string.Empty;
                }
                ClubType = string.Empty;
                ClubLocation = string.Empty;
                MeetingDate = string.Empty;
            }

            //indexer get and set methods
            public string this[int index]
            {
                get
                {
                    string s = "";
                    if(index >= 0 && index < Members.Length)
                    {
                        s = Members[index];
                    }
                    return s;
                }
                set
                {
                    if(index >= 0 && index < Members.Length)
                    {
                        Members[index] = value;
                    }
                }
            }
        }

        static void Main(string[] args)
        {
            ClubMembers clubMembers = new ClubMembers();
            clubMembers[0] = "Ken";
            clubMembers[1] = "Linda";
            clubMembers[2] = "Connor";
            clubMembers[3] = "Rose";
            clubMembers[4] = "Eleanor";

            clubMembers.ClubType = "Book Club";
            clubMembers.ClubLocation = "101 1st St, New York, NY";
            clubMembers.MeetingDate = "2/28/2026";

            Console.WriteLine($"Type: {clubMembers.ClubType}\nAddress: {clubMembers.ClubLocation}\nNext Meeting: {clubMembers.MeetingDate}");
            Console.WriteLine("Members: ");
            for(int i = 0; i < Size; i++)
            {
                if (clubMembers[i] == "")
                {
                    break;
                }
                else
                {
                    Console.WriteLine(clubMembers[i]);
                }
            }
        }
    }
}
