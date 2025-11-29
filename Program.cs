
using BasketballClup.Concretes;
using System.Diagnostics.Contracts;
using System.Linq.Expressions;
using System.Reflection.Metadata.Ecma335;

Player player1 = new Player("Doğukan Ağar", 2004, 16, 160000, 2028, 24,95,54);
Player player2 = new Player("Ahmet Ağar", 2004, 12, 100000, 2027, 7, 99, 30);

Coach coach1 = new Coach("Zeljko Obradovic",1960,25,800000,2035,"HeadCoach");

Worker worker1 = new Worker("Ben ar*ap", 2016, 2, 1000, 2027, 3);

List<Person> persons = new List<Person>();
persons.Add(player1);
persons.Add(player2);
persons.Add(coach1);
persons.Add(worker1);

foreach (Person item in persons)
{
	Console.WriteLine(item.GetAll());
}


double[] playerPoint = new double []{ 20.00, 25.00, 8.00, 5.00, 40.00 };
double[] playerMunite = new double[] { 25.00, 30.23, 12.12, 10.45, 37.32 };

int gameNum = playerMunite.Length;

for (int i = 0; i < gameNum; i++)
{
	player1.matchPoints.Add(playerPoint[i]);
	player1.playedTime.Add(playerMunite[i]);
}

Console.WriteLine($"Avg: {player1.AvgPoint}");


double totalTime = 0;

for (int i = 0; i < gameNum; i++)
{
	totalTime += playerMunite[i];
}
Console.WriteLine($"Player's Condition: {player1.Condition(totalTime, gameNum)}/10");

bool ShootingSuccess = player1.Shooting(player1.ShootingSkill, player2.DefenceSkill);
string hittedOrNot = ShootingSuccess ? "Succeed" : "Missed";

Console.WriteLine($"{player1.FullName} made a shoot while defending by {player2.FullName} and it {hittedOrNot} ");