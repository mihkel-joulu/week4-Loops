

Random rnd = new Random();


int myRandom;


for (int i = 0; i < 100; i++)
{
    myRandom = rnd.Next(1, 11);
    Console.WriteLine($"{i + 1}. {myRandom}");
}

//for(int i = 0; i < 4; i++)
//{
//    Console.WriteLine($"{i+1}. I will not skip zoom classes.");
//}
