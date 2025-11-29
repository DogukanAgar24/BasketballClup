using BasketballClup.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballClup.Concretes
{
	public class Coach: Person, IEmployee
	{
		public string Role { get; set; }

		public Coach(string FullName,int BirthYear,int ExpYear,int Salary,int TeamlessTime,string Role)
			:base(FullName,BirthYear,ExpYear,Salary,TeamlessTime)
		{
			this.Role = Role;
		}

		protected override string Type => "Coach";

		public override string GetAll()
		{
			return $"{Type} -> Name and Surname: {FullName}, BirthYear: {BirthYear}, Experiment: {ExpYear}, Salary: {Salary}, Contract will be finished in: {TeamlessTime}, Role:{Role}";

		}

		public int DayOff()
		{
			return 7;
		}
	}
}
