using System;
using System.Collections.Generic;
using System.Text;

namespace GymConnect
{
	public class InMemoryTrainingSessionCatalog : ITrainingSessionCatalog //Implementera i kontraktet, arv.
	{
		private readonly List<TrainingSession> sessions; //private begränsar åtkomsten till klassen och gör att readonly bara kan tilldelas vid initiering eller i konstruktorn.
	
		public InMemoryTrainingSessionCatalog(List<TrainingSession> sessions) //konstruktor. Deklarerar parametern sessions av typen list trainingsession. Den som skapar katalogen väljer vilken lista den ska använda.
		{
			this.sessions = sessions; //Skilja fältet från parametern. fältet är private readonly.... this är det som skiljer
		}

		public IReadOnlyList<TrainingSessionSummary> GetUpcoming(DateTime from) //Implementerar kontraktets metod.
			{
			return sessions //Deklarerar hur metodens resultat tas fram. 
			.Where(session => session.StartsAt >= from) //Filtrera. punkten kopplar where till källan. källan är sessions som är kopplad till konstruktorn.
			.OrderBy(session => session.StartsAt) //Sortera efter tid enl. kontraktet.
			.Select(session => new TrainingSessionSummary( //Formar varje pass till ett nytt resultat. Tar emot parameter och skapar uttrycket.
				session.TrainingSessionId,
				session.SessionName,
				session.Category,
				session.StartsAt))
			.ToList(); 
		}
	}
}
