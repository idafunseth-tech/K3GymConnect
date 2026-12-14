using System;
using System.Collections.Generic;
using System.Text;

namespace GymConnect
{
	public class TrainingSession //Återigen. Public för att komma åt denna klass från andra delar av programet.
	{
		public int TrainingSessionId { get; } //Ingen public set för vi vill inte kunna ändra den utan bara läsa den, därav enbart public get så andra delar i programet kan läsa den.
		public string SessionName { get; }
		public DateTime StartsAt { get; }
		public string Category { get; }

		public TrainingSession(int trainingSessionId, string sessionName, DateTime startsAt, string category = "Okänd") //Konstruktorn. Tar emot parametrar som skapar värden i varje objekts properties.
		{
			TrainingSessionId = trainingSessionId;  //Properties som tar emot värden.
			SessionName = sessionName;
			StartsAt = startsAt;
			Category = category;
		}

		//Gammalt sätt att skriva properties, längre. Här skickar get return tillbaka samma som pilen nedan.
		//public string DisplaySessionName 
		//{
		//	get { return SessionName };
		//}

		public string DisplaySessionName => SessionName; //Används idag för lättare att läsa och mindre kod. Pilen gör så den får samma värde som propertien SessionName.
		public string GetDescription() //Metod. Tar fram en beskrivning. Tom parantes menas att metoden inte tar emot några parametrar.
		{
			return $"{TrainingSessionId}: {DisplaySessionName} - {StartsAt:yyyy-MM-dd HH:mm}";//Skickar tillbaka en färdig string från det stället som anropade GetDescription. $ gör så man kan sätta in variablerna i stringen.
		}

		public override string ToString()
		{
			return GetDescription();
		}

	}
}
