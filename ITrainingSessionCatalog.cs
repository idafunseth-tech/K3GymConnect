using System;
using System.Collections.Generic;
using System.Text;

namespace GymConnect
{
	public interface ITrainingSessionCatalog //Ett kontrakt.
	{
		IReadOnlyList<TrainingSessionSummary> GetUpcoming(DateTime from); //GetUpcoming är metodnamnet. DateTime from är parametern för gränstiden.
	}
}
