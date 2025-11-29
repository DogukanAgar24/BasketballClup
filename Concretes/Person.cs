using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballClup.Concretes
{
	//base class
	public class Person
	{
		public string FullName { get; set; }
		public int BirthYear { get; set; }
		public int ExpYear { get; set; }
		public int Salary { get; set; }
		public int TeamlessTime { get; set; }

		public Person(string FullName, int BirthYear, int ExpYear, int Salary, int TeamlessTime)
		{
			this.FullName = FullName;
			this.BirthYear = BirthYear;
			this.ExpYear = ExpYear;
			this.Salary = Salary;
			this.TeamlessTime = TeamlessTime;
		}
		protected virtual string Type => "Person";
		public virtual string GetAll()
		{
			return ($"{Type} -> Name and Surname: {FullName}, BirthYear: {BirthYear}, Experiment: {ExpYear}, Salary: {Salary}, Contract will be finished in: {TeamlessTime}");
		}
	}
}
