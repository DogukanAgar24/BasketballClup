using BasketballClup.Concretes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballClup.Business
{
	public interface IPlayer
	{
		string GetAll();
		int Condition(double playedTime,int games);
		bool Shooting(int shoot,int defence);
	}
}
