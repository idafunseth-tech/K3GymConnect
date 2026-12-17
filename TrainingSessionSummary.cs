using System;
using System.Collections.Generic;
using System.Text;

namespace GymConnect
{
	public record TrainingSessionSummary(
		int Id,
		string SessionName,
		string Category,
		DateTime StartsAt
	);
}
