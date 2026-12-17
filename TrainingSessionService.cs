using System;
using System.Collections.Generic;
using System.Text;

namespace GymConnect
{
	public class TrainingSessionService
	{
		private readonly ITrainingSessionCatalog catalog;

		public TrainingSessionService(ITrainingSessionCatalog catalog)
		{
			this.catalog = catalog;
		}

		public IReadOnlyList<TrainingSessionSummary> GetUpcoming(DateTime from)
		{
			return catalog.GetUpcoming(from);
		}
	}
}
