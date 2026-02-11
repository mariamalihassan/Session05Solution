using Session05.Enumexample;
using Session05.Enums;

namespace Session05
{
    internal class Program
    {
        static void Main(string[] args)
        {
			#region Part 01 Enum

			#region  Enum

			#region Example 01
			//Priority P01 = Priority.Medium;
			//Console.WriteLine($"First Pir= {P01}");

			//Priority P02 = default;
			//Console.WriteLine(P02);

			#endregion

			#region Example 02
			//Task task = new Task();
			//task.Id = 1;
			//task.Title = "First Task";
			//task.Priority = Priority.High;



			#endregion

			#region Example 03
			//int[] PropValue = (int[]) Enum.GetValues(typeof(Priority));
			//foreach(var item in PropValue)
			//	Console.WriteLine(item);


			//string[] PropNames= Enum.GetNames(typeof(Priority));
			//foreach(var item in PropNames)
			//	Console.WriteLine(item);

			#endregion

			#endregion

			#region Using Enum [if , Switch]

			Season season = Season.Summer;
			Priority priority = Priority.High;

			#region if
			//if(season ==Season.Summer)
			//	Console.WriteLine($"CurrentSeason is Summer");
			//else
			//	Console.WriteLine($"Current Season is not summer");

			//if(priority == Priority.High)
			//	Console.WriteLine("Urgent Task");




			#endregion

			#region switch 

			//switch (season)
			//{
			//	case Season.Spring:
			//		Console.WriteLine("Spring");
			//		break;
			//	case Season.Winter:
			//		Console.WriteLine("Winter");
			//		break;
			//	case Season.Autumn:
			//		Console.WriteLine("Autumn");
			//		break;
			//	case Season.Summer:
			//		Console.WriteLine("Summer");
			//		break;

			//}

			//string task = priority switch
			//{
			//	Priority.Low => "Can Wait",
			//	Priority.Medium => "Soon ",
			//	Priority.High => "Immediate",
			//	_ => "Unknown"
			//};
			//Console.WriteLine(task);

			#endregion

			#endregion

			#region Enum Casting & Conversion

			#region Enum <-> Int

			//Season season01 = Season.Winter;
			//int seasonValue =(int) season01;
			//Console.WriteLine(seasonValue);//3

			//int numValue = 1;
			//Season season1 =(Season) numValue;
			//Console.WriteLine(season1);

			//int numValue = 1;
			////Season season1 = (Season)numValue;//invalis Season
			////Console.WriteLine(season1);

			//bool isDefined= Enum.IsDefined(typeof(Season),numValue);
			//Console.WriteLine(isDefined);

			//int numValue = 2;
			//Season seasonForNumber;
			//if (Enum.IsDefined(typeof(Season), numValue))
			//{
			//	seasonForNumber = (Season)numValue;
			//	Console.WriteLine($"Seson For Number={seasonForNumber}");
			//}
			//else
			//{
			//	seasonForNumber = Season.Winter;
			//	Console.WriteLine($"Invalid Season For Number={numValue} , Default Season={seasonForNumber}");
			//}


			#endregion

			#region Enum <-> String

			#region Enum To String 
			//Season mySeason = Season.Spring;
			//string seasonstring= mySeason.ToString();
			//Console.WriteLine(seasonstring);

			#endregion

			#region String To Enum 
			#region Parse ()
			//string ValidInput = "Summere";
			////Season ParsedSeason=(Season) Enum.Parse(typeof(Season), ValidInput);
			////Console.WriteLine(ParsedSeason);

			//try
			//{
			//	Season ParsedSeason = (Season)Enum.Parse(typeof(Season), ValidInput);


			//}
			//catch(Exception ex)
			//{
			//	Console.WriteLine($"Argument Execption {ex.Message}");
			//}

			#endregion

			#region TryParse()

			//string input01 = "Winter";
			//if(Enum.TryParse<Season>(input01,out Season result01))
			//{
			//	Console.WriteLine(result01);
			//}

			//string input02 = "Invalid";
			//if (!Enum.TryParse<Season>(input02, out Season result02))
			//{
			//	Console.WriteLine(result02);

			//}
			//if(Enum.TryParse<Season>("SUMMER",true,out Season CaseResult))
			//{
			//	Console.WriteLine(CaseResult);

			//}



			#endregion
			#endregion

			#endregion

			#endregion

			#region Enum Example 
			//Student student =new Student();
			//Console.WriteLine("Please Enter Student Data");
			//int Id;
			//bool isParsed;
			//do
			//{
			//	Console.Write("ID : ");
			//	isParsed= int.TryParse(Console.ReadLine(), out Id);
			//} while (!isParsed);
			//student.Id = Id;

			//Console.Write("Name : ");
			//student.Name= Console.ReadLine();

			//Gender stdGender;
			//do
			//{
			//	Console.Write("Gender:");
			//	isParsed=Enum.TryParse(Console.ReadLine(), out stdGender);
			//}while(!isParsed ||!Enum.IsDefined(stdGender));
			//student.Gender = stdGender;

			//Branch stdBranch;
			//do
			//{
			//	Console.Write("Branch :");
			//	isParsed= Enum.TryParse<Branch>(Console.ReadLine(), out stdBranch);


			//}
			//while (!isParsed || !Enum.IsDefined(stdBranch));
			//student.Branch = stdBranch;
			//Console.Clear();

			//Console.WriteLine($"Hello {student.Name} , Welcom  to Route \n Your Branch is {student.Branch}");

			#endregion


			#endregion

			#region Part 02 Array 

			#region 1D Array

			#region Declaration
			//int[] arr01; //DEclaration
			//arr01 = new int[3]; //Initialization
			//arr01[0] = 10;
			//arr01[1] = 20;
			//arr01[2] = 30;//assign valuesint[]
			//int[] arr02 = new int[5];
			//int[] arr03 =  { 10, 20, 30 };


			#endregion

			#region Example 01
			//int[] scores = { 10, 50, 30, 25, 40 };
			//int Max = scores[0];
			//for(int i = 1; i < scores.Length; i++)
			//{
			//	if (scores[i]>Max)
			//		Max = scores[i];
			//}
			//Console.WriteLine($"MaxValue= {Max}");


			#endregion

			#region Example 02

			//const int size = 3;
			//int[] numbers = new int[size];
			//for(int i=0; i< numbers.Length; i++)
			//{
			//	Console.WriteLine($"Entry {i+1} of {numbers.Length}");
			//	while (true)
			//	{
			//		Console.WriteLine("Please enter postive number");
			//		if(int.TryParse(Console.ReadLine(), out int num)&& num >= 0)
			//		{
			//			numbers[i] = num;
			//			break;
			//		}
			//		Console.ForegroundColor = ConsoleColor.Red;
			//		Console.WriteLine("Invalid input , Please enter postive number");
			//		Console.ResetColor();
			//	}
			//}
			//Console.Clear();
			//for(int i=0; i< numbers.Length; i++)
			//{
			//	Console.WriteLine($"Numbers[{i}]= {numbers[i]}");
			//}

			#endregion

			#endregion

			#region 2D Array 



			#region Nested For
			int[,] marks = { {50,60,90 } ,{85,70,60 },{ 95,80,90} };

			//for(int row=0; row < marks.GetLength(0); row++)
			//{
			//	Console.WriteLine($"Mark of Student {row+1}");
			//	for (int col = 0; col < marks.GetLength(1); col++)
			//	{
			//		Console.WriteLine($"Sub {col+1}  : {marks[row,col]}");
			//	}
			//	Console.WriteLine();
			//}


			#endregion

			#region flat iteration

			//for(int i=0; i< marks.Length; i++)
			//{
			//	Console.WriteLine(marks[i/marks.GetLength(1),i%marks.GetLength(1)]);
			//}


			//foreach(var item in marks)
			//{
			//	Console.WriteLine(item);
			//}

			#endregion

			#region Sum Of Values
			//int total = 0;
			//foreach(var item in marks)
			//{
			//	total += item;
			//}
			//Console.WriteLine(total);


			//for(int row =0; row < marks.GetLength(0); row++)
			//{
			//	int rowsum = 0;
			//	for(int col=0;col < marks.GetLength(1); col++)
			//	{
			//		rowsum+= marks[row, col];

			//	}
			//	Console.WriteLine($"Row{row} Sum : {rowsum}");
			//}


			#endregion

			#endregion

			#endregion

			#region Part 03 User-Defined Functions


			#region Function Prototype
			//PrintMessage("Mariam");
			//PrintMessage(null);

			//int result = Add(10, 20);
			//Console.WriteLine(result);
			int[] numbers = { 10, 20, 30 };
			double result= CalcAvg(numbers);
			Console.WriteLine($"Avg= {result}");

			#endregion

			#region Function Parameters Passing By Value

			#region Value Type 

			#endregion

			#region Reference Type

			#endregion

			#endregion

			#region Function Parameters Passing By Ref

			#region Value Type 

			#endregion

			#region Reference Type

			#endregion

			#endregion

			#region Function Parameters [Reference Type] Example 02 

			#region Passing By Value 


			#endregion

			#region Passing By Ref 


			#endregion

			#endregion

			#region Function Parameters [Passing By out]

			#endregion

			#region Function Parameters Optional & Named Parameters


			#endregion

			#region Function Parameters [Params]


			#endregion

			#endregion
		}

		#region Method
		//method
		//1.1 Static member method [class member method]
		//1.2 Instamce method [object meber method]

		static void PrintMessage(string? Name)
		{
			if(string.IsNullOrWhiteSpace(Name))
				Console.WriteLine("Hello World");
			else
				Console.WriteLine($"Hello {Name}");

		}

		static int Add(int x, int y)
		{
			return x + y;
		}

		static double CalcAvg(int[] numbers)
		{
			int sum = 0;
			foreach(var item in numbers)
				sum += item;
			return sum / numbers.Length;
		}

		#endregion
	}
}
