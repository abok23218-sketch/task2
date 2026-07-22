

using System.Diagnostics.CodeAnalysis;

List<int> list = (new List<int>());


int sum = 0;
int choice;
double mean=0;



do
{
    Console.WriteLine("1.add an number to the list");
    Console.WriteLine("2.print the list");
    Console.WriteLine("3.calc the list");
    Console.WriteLine("4.mean of number");
    Console.WriteLine("5.clear the list");
    Console.WriteLine("6. minimum number");
    Console.WriteLine("7. max number ");
    Console.WriteLine("8.exit");

    Console.WriteLine(" ent your choice; ");

    choice = Convert.ToInt32(Console.ReadLine());

    switch (choice)
    {
        case 1:
            {
                for (int i = 0; i < 3; i++)
                {
                    Console.WriteLine("put your number: ");

                    int num = Convert.ToInt32(Console.ReadLine());
                    list.Add(num);

                    Console.WriteLine($"number {num} added");
                }
                break;
            }

        case 2:
            if (list.Count == 0)
            {
                Console.WriteLine("The list is Empty!!");

            }
            else
            {
                for (int i = 0; i < list.Count; i++)
                {
                    Console.Write($"[ {list[i]}");

                    Console.WriteLine(" ]");


                }

            }
            break;

            case 3:

        

             for (int i =0; i<list.Count;i++)
                
               sum+= list[i];

            {

                Console.WriteLine($"over all {sum}");


            }
{


}
               


 
            break;

        case 4:
            for(int i = 0;i<list.Count;i++)
            {
                mean += list[i];



            }

            Console.WriteLine($"mean of number = {mean/ list.Count}");



            break;

        case 5:
            

            list.Clear();

            Console.WriteLine("the list is clean");



            break;

        case 6:

            if (list.Count == 0)
            {
                Console.WriteLine("The list is Empty!!");
            }
            else
            {
             int min = list[0];
                for (int i = 1; i < list.Count; i++)
                {

                    if (list[i] < min)
                    {

                        min= list[i];
                    }

                }
                Console.WriteLine($"the small num is {min}");



            }
            break;
        case 7:

            if (list.Count == 0)
            {
                Console.WriteLine("The list is Empty!!");

            }
            else

            { int max = list[0];
                for(int i = 0;i < list.Count;i++)
                {
                    if (max < list[i])
                    {
                        max= list[i];

                    }



                }
            
                    Console.WriteLine($"the biggest number is {max}");
            
            }



            break;
    }  







} while (choice != 8);
Console.WriteLine(" Thank you! for using our app :)");