Console.WriteLine("Type in first number");

int firstNum = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Type in Second number");

int secondNum = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Type in Third Number");


int thirdNum = Convert.ToInt32(Console.ReadLine());


if (firstNum >= secondNum && firstNum >= thirdNum)
{


    Console.WriteLine("The first number is the greatest among the numbers");
}

else if (secondNum >= firstNum && secondNum >= thirdNum)
{
    Console.WriteLine("The second number is the greatest among the numbers");

}


else

    Console.WriteLine("The third number is the greatest among the numbers");