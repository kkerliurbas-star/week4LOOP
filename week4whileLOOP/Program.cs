Random rnd = new Random();
int cpuRandom = rnd.Next(1, 4);

bool loopActive = true;

int numberOfTRias = 0;

while (numberOfTRias < 3)
{
	Console.WriteLine("Try to gess the cpu number:");
	int userGess = Convert.ToInt32(Console.ReadLine());
	numberOfTRias++;

	if(userGess == cpuRandom)
	{
		Console.WriteLine("You won!");
		loopActive = false;
	}

}
Console.WriteLine($"The number of tries: {numberOfTRias}");
Console.WriteLine("Have a nice day!");