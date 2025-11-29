using BasketballClup.Business;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BasketballClup.Concretes
{
	public class Player : Person,IPlayer
	{
		public int JerseyNumber { get; set; }
		public int ShootingSkill { get; set; }
		public int DefenceSkill { get; set; }
		public Player(string FullName, int BirthYear, int ExpYear, int Salary, int TeamlessTime, int JerseyNumber,int ShootingSkill,int DefenceSkill)
			:base(FullName, BirthYear, ExpYear, Salary, TeamlessTime)
		{
			this.JerseyNumber = JerseyNumber;
			this.ShootingSkill = ShootingSkill;
			this.DefenceSkill = DefenceSkill;
		}
		public List<double> matchPoints { get; set; } = new List<double>();
		public List<double> playedTime { get; set; } = new List<double>();

		public double TotalPoint
		{
			get { return (double)matchPoints.Sum(); }
		}

		public double AvgPoint
		{
			get 
			{
				double gameNumber = matchPoints.Count;
				double avg;

				if (gameNumber==0)
				{
					avg=0.00;
				}
				avg = TotalPoint / gameNumber;
				return avg;
			}

		}

		protected override string Type => "Player";

		public override string GetAll()
		{
			return ($"{Type} -> Name and Surname: {FullName}, BirthYear: {BirthYear}, Experiment: {ExpYear}, Salary: {Salary}, Contract will be finished in: {TeamlessTime}, JerseyNumber:{JerseyNumber}");
		}

		public int Condition(double playedTime,int games)
		{

			int cond = 10; ;

			if (playedTime/games>=0 && playedTime/games<=5)
			{
				cond = 10;
			}
			else if (playedTime / games >5  && playedTime / games <=10)
			{
				cond = 8;
			}
			else if (playedTime / games >10 && playedTime / games <= 15)
			{
				cond = 7;
			}
			else if (playedTime / games > 15 && playedTime / games <= 20)
			{
				cond = 5;
			}
			else if (playedTime / games > 20 && playedTime / games <= 25)
			{
				cond = 3;
			}
			else if (playedTime / games > 25 && playedTime / games <= 40)
			{
				cond = 1;
			}
			return cond;
		}

		public bool Shooting(int shoot,int defence)
		{

			if (defence != 0)
			{
				int hit = ((shoot / defence) * 2) % 10;

				bool[] arr = new bool[10];

				for (int i = 0; i < hit; i++)
				{
					arr[i] = true;
				}
				for (int i = arr.Length - hit; i < arr.Length - 1; i++)
				{
					arr[i] = false;
				}
				Console.WriteLine($"Shooting power: {shoot} / Defence power: {defence} => Success prob: {hit}");

				int success = new Random().Next(0, arr.Length);
				return arr[success];
			}
			else
			{
				int hit = shoot % 10;
				bool[] arr = new bool[10];
				for (int i = 0; i < hit; i++)
				{
					arr[i] = true;
				}
				for (int i = hit; i < arr.Length - 1; i++)
				{
					arr[i] = false;
				}
				int success = new Random().Next(0, arr.Length);

				return arr[success];
			}

		}

	}
}
