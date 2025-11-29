using BasketballClup.Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballClup.Concretes
{
	public class Worker : Person
	{
		public int FieldNum { get; set; }
		public Worker(string FullName, int BirthYear, int ExpYear, int Salary, int TeamlessTime,int FieldNum)
			: base(FullName, BirthYear, ExpYear, Salary, TeamlessTime)
		{
			this.FieldNum = FieldNum;
		}

		protected override string Type => "Worker";
		public override string GetAll()
		{
			return $"{Type} -> Name and Surname: {FullName}, BirthYear: {BirthYear}, Experiment: {ExpYear}, Salary: {Salary}, Contract will be finished in: {TeamlessTime}, FieldNum:{FieldNum}";
		}
	}
}
