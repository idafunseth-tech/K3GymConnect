using System.Linq;
namespace GymConnect;

class Program
{
    static void Main(string[] args)
    {
        Member member = new Member(1, "Alex Kim"); //Skapar ett memberobjekt. Med hjälp av new Member() tas värderna emot från den konstruktorn.

        List<TrainingSession> sessions = new List<TrainingSession>
        {
           new TrainingSession(1, "Yoga", new DateTime(2027, 1, 15, 17, 0, 0), "Rörlighet"), //Listans objekt. Här hämtas konstruktorn TrainingSessions värden.
           new TrainingSession(2, "Styrka", new DateTime(2027, 1, 13, 18, 0, 0), "Styrka")
        };

        Console.WriteLine($"Välkommen {member.FullName}!"); //Skriver ut i consolen. $=Stränginterpolering.
        Console.WriteLine("Träningspass: ");

        //foreach (TrainingSession session in sessions) // foreach loop används för att gå igenom varje objekt i listan TrainingSession EN i taget. 
        //{
        //    Console.WriteLine(session.GetDescription()); //För varje objekt skrivs varje objekts metod ut. GetDescription hämtar en string vi har skrivit medan console.WriteLine skriver ut en rad.
        //}

        Console.WriteLine("Pass via den generiska metoden:");
        PrintItems(sessions);

        List<string> messages = new List<string>
        {
            "Välkommen till GymConnect",
            "Komihåg vattenflaskan"
        };

        //Tillfälligt typfel för att testa kompilatorn
        //messages.Add(42);

        Console.WriteLine("Meddelanden:");
        PrintItems(messages);

        TrainingSession blankTest = new TrainingSession(3, "    ", new DateTime(2027, 1, 14, 12, 0, 0));
        Console.WriteLine(blankTest.DisplaySessionName);

        List<string> emptyMessages = new List<string>();
        Console.WriteLine("Tom lista:");
        PrintItems(emptyMessages);
        Console.WriteLine("Klar med den tomma listan.");

        Dictionary<int, TrainingSession> sessionsById = new Dictionary<int, TrainingSession>();
        foreach (TrainingSession session in sessions)
        {
            bool added = sessionsById.TryAdd(session.TrainingSessionId, session);
            if (!added)
            {
                Console.WriteLine($"Dubbelt pass-id: {session.TrainingSessionId}");
            }
        }

        int existingId = 1;
        if (sessionsById.TryGetValue(existingId, out TrainingSession? foundSession))
        {
            Console.WriteLine($"Hittat: {foundSession.GetDescription()}");
        }
        else
        {
            Console.WriteLine($"Pass {existingId} saknas");
        }

        int missingId = 99;
        if (sessionsById.TryGetValue(missingId, out TrainingSession? missingSession))
        {
            Console.WriteLine($"Hittat: {missingSession.GetDescription()}");
        }
        else
        {
            Console.WriteLine($"Pass {missingId} saknas");
        }

		TrainingSession duplicate = new TrainingSession(1, "Dans", new DateTime(2027, 1, 15, 16, 0, 0));
		bool duplicateAdded = sessionsById.TryAdd(duplicate.TrainingSessionId, duplicate);
		Console.WriteLine($"Dublett tillagd: {duplicateAdded}");

		HashSet<int> memberIds = new HashSet<int>();
		Console.WriteLine($"Lägg till 101: {memberIds.Add(101)}");
		Console.WriteLine($"Lägg till 102: {memberIds.Add(102)}");
        Console.WriteLine($"Lägg till 101 igen: {memberIds.Add(101)}");
		Console.WriteLine($"Antal unika ID:n : {memberIds.Count}");
		Console.WriteLine($"Finns 102? {memberIds.Contains(102)}");


        // LINQ
        DateTime referenceTime = new DateTime(2027, 1, 13, 0, 0, 0);

        Console.WriteLine("Loop- träningspass från referenstiden:");
        foreach (TrainingSession session in sessions)
        {
            if (session.StartsAt >= referenceTime)
            {
                Console.WriteLine($"{session.SessionName} | {session.Category} | {session.StartsAt:yyyy-MM-dd HH:mm}");
            }
        }

        var sessionQuery = sessions
                .Where(session => session.StartsAt >= referenceTime)
                .OrderBy(session => session.StartsAt)
                .Select(session => $"{session.SessionName} | {session.Category} | {session.StartsAt: yyyy-MM-dd HH:mm}");

        Console.WriteLine("LINQ - träningspass sorterade efter starttid");
        foreach (string line in sessionQuery)
        {
            Console.WriteLine(line);
        }

        sessions.Add(new TrainingSession(3, "Pilates", new DateTime(2027, 1, 14, 17, 0, 0), "Rörlighet"));
        Console.WriteLine("Efter första tillägget - ny uppräkning");

        foreach (string line in sessionQuery)
        {
            Console.WriteLine(line);
        }

        List<string> snapshot = sessionQuery.ToList();
        Console.WriteLine($"Antal i snapshot före nästa tillägg: {snapshot.Count}");
        sessions.Add(new TrainingSession(4, "Cirkelträning", new DateTime(2027, 1, 16, 18, 0, 0), "Styrka"));

        Console.WriteLine($"Antal i snapshot efter tillägg: {snapshot.Count}");
        Console.WriteLine($"Antal vid ny uppräknming av frågan: {sessionQuery.Count()}");

        Console.WriteLine("Snapshot:");
        PrintItems(snapshot);

        Console.WriteLine("Frågan uppräknad igen:");
        PrintItems(sessionQuery);

        // Gruppera pass efter kategori
        var sessionsByCategory = sessions.GroupBy(session => session.Category);

        Console.WriteLine("Antal pass per kategori:");
        foreach (var group in sessionsByCategory)
        {
            Console.WriteLine($"{group.Key}: {group.Count()}");
        }

        List<TrainingSessionSummary> summaries = sessions
        .Where(session => session.StartsAt >= referenceTime)
        .OrderBy(session => session.StartsAt)
        .Select(session => new TrainingSessionSummary(
            session.TrainingSessionId,
            session.SessionName,
            session.Category,
            session.StartsAt))
        .ToList();

        Console.WriteLine("Träningspassöversikt med records:");
        foreach (TrainingSessionSummary summary in summaries)
        {
            Console.WriteLine($"{summary.Id}: {summary.SessionName} | {summary.Category} | {summary.StartsAt:g}");
        }

        TrainingSessionSummary first = new TrainingSessionSummary(
            1, "Yoga", "Rörlighet", new DateTime(2027, 1, 15, 17, 0, 0));
        TrainingSessionSummary second = new TrainingSessionSummary(
            1, "Yoga", "Rörlighet", new DateTime(2027, 1, 15, 17, 0, 0));
        TrainingSessionSummary changed = second with { SessionName = "Lugn yoga" };

        Console.WriteLine($"Samma värden: {first == second}");
        Console.WriteLine($"Ändrat namn: {first == changed}");

        //Konsolen skapar och visar, katalogen hämtar och projicerar, servicen använder kontraktet
        ITrainingSessionCatalog catalog = new InMemoryTrainingSessionCatalog(sessions);
        //ITrainingSessionCatalog catalog = new DemoTrainingSessionCatalog();
        TrainingSessionService service = new TrainingSessionService(catalog);
        IReadOnlyList<TrainingSessionSummary> serviceResults = service.GetUpcoming(referenceTime);

        Console.WriteLine("Träningspass via service och minneskatalog");
        foreach (TrainingSessionSummary summary in serviceResults)
        {
            Console.WriteLine($"{summary.Id}: {summary.SessionName} | {summary.Category} | {summary.StartsAt}:G");
        }

        static void PrintItems<T>(IEnumerable<T> items)
        {
            foreach (T item in items)
            {
                Console.WriteLine(item);
            }
        }

    }
}
