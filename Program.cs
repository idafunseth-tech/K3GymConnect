namespace GymConnect;

class Program
{
    static void Main(string[] args)
    {
        Member member = new Member(1, "Alex Kim"); //Skapar ett memberobjekt. Med hjälp av new Member() tas värderna emot från den konstruktorn.

        List<TrainingSession> sessions = new List<TrainingSession>
        {
           new TrainingSession(1, "Yoga", new DateTime(2027, 1, 12, 17, 0, 0)), //Listans objekt. Här hämtas konstruktorn TrainingSessions värden.
           new TrainingSession(2, "Styrka", new DateTime(2027, 1, 13, 18, 0, 0))
        };

        Console.WriteLine($"Välkommen {member.FullName}!"); //Skriver ut i consolen. $=Stränginterpolering.
        Console.WriteLine("Träningspass: ");
        foreach (TrainingSession session in sessions) // foreach loop används för att gå igenom varje objekt i listan TrainingSession EN i taget. 
        {
            Console.WriteLine(session.GetDescription()); //För varje objekt skrivs varje objekts metod ut. GetDescription hämtar en string vi har skrivit medan console.WriteLine skriver ut en rad.
        }
    }
}
