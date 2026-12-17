using System;
using System.Collections.Generic;
using System.Text;

namespace GymConnect
{
	public class DemoTrainingSessionCatalog : ITrainingSessionCatalog
	{
		public IReadOnlyList<TrainingSessionSummary> GetUpcoming(DateTime from)
		{
			TrainingSessionSummary known = new TrainingSessionSummary(
				99, "testträningspass", "Test", new DateTime(2027, 1, 20, 12, 0, 0));

				if (known.StartsAt >= from)
				{
				return new List<TrainingSessionSummary> { known };
				}

			return new List<TrainingSessionSummary>();
		}
	}
}
