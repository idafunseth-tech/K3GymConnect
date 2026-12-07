using System;
using System.Collections.Generic;
using System.Text;

namespace GymConnect
{
	public class Member //Publik menar att vi kommer åt den och kan använda den från main. Class är en beskrivnign av ett objekt.
	{
		public int MemberId { get; } //Public så andra delar kan komma åt kodblocket, int för att Id är heltal. Döpt till MemberId. get används för att inte använda en publik åtkomst. Används för att väredrna ska kunna läsas.
		public string FullName { get; }

		public Member(int memberId, string fullName) //Konstruktorn har samma namn som klassen. Är en metod som används när ett objekt skapas. Den som ska kunna anropas från andra delar i programmet för att skapa objekt. I konstruktorn hämtas värden som står i paranteserna.
		{
			MemberId = memberId; //Kommer in ett memberId via konstruktorn som sparas här i memberId.
			FullName = fullName;
		}
	}
}
