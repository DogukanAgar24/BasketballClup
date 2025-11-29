using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasketballClup.Concretes
{
	//Generic List
	public class Entities<T>
	{

		public List<T> entities = new List<T>();

		public void Add(T item)
		{
			entities.Add(item);
		}

		
		
	}
}
