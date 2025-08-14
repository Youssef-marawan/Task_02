List<int> numbers = new List<int>();
char key = 'Q';
int len = 0;
int value = 0;
int meanValue = 0;
int sumValue = 0;
int smallValue = 1000000000;
int largeValue = 0;
bool findValue = false;
int searchValue = 0;
int indexValue = -1;
int temp = 0;
int index_1 = -1;
int index_2 = -1;
int value_1 = 0;
int value_2 = 0;



do {
    Console.WriteLine("\nP - Print numbers");
    Console.WriteLine("A - Add a number");
    Console.WriteLine("M - Display mean of the numbers");
    Console.WriteLine("S - Display the smallest number");
    Console.WriteLine("L - Display the largest number");
    Console.WriteLine("F - Find a number");
    Console.WriteLine("T - Sorting in ascending order");
    Console.WriteLine("W - Sorting in Descending order");
    Console.WriteLine("H - Swap by index");
    Console.WriteLine("D - Swap by values");
    Console.WriteLine("C - Clear the whole list");
    Console.WriteLine("Q - Quit\n");

    //get key from the user
    key = Convert.ToChar(Console.ReadLine().ToUpper());

    //calc the length of the list
    len = numbers.Count;

    if (key == 'P') {
        if(len == 0)
        {
            Console.WriteLine("\n=============================\n");
            Console.WriteLine("[] - the list is empty");
            Console.WriteLine("\n=============================");
        }
        else
        {
            Console.WriteLine("\n=============================\n");
            Console.Write(" [ ");
            for (int i = 0; i < len; i++)
            {
                Console.Write($"{numbers[i]} ");
            }
            Console.Write("]");
            Console.WriteLine("\n\n=============================");
        }
    }
    else if (key == 'A') {
        Console.WriteLine("\n=============================\n");
        Console.Write("Enter the number to add ==> ");
        value = Convert.ToInt32(Console.ReadLine());
        findValue = false;
        //Checking for duplicates
        for (int i = 0; i < len; i++)
        {
            if (numbers[i] == value)
            {
                findValue = true;
            }
        }
        if (findValue)
        {
            Console.WriteLine($"\nFound {value} in list");
        }
        else
        {
            numbers.Add(value);
            Console.WriteLine($"\n{value} added");
        }
        Console.WriteLine("\n=============================");
    }
    else if (key == 'M') {
        //to avoid runtime error if len == 0
        if (len > 0)
        {
            sumValue = 0;
            meanValue = 0;
            for (int i = 0; i < len; i++)
            {
                sumValue += numbers[i];
            }
            meanValue = sumValue / len;
            Console.WriteLine("\n=============================\n");
            Console.WriteLine($"Mean = {meanValue}");
            Console.WriteLine("\n=============================\n");
        }
        else
        {
            Console.WriteLine("\n=============================\n");
            Console.WriteLine("[] - the list is empty");
            Console.WriteLine("\n=============================");
        }
    }
    else if (key == 'S') {
        if (len > 0)
        {
            smallValue = 1000000000;
            for (int i = 0; i < len; i++)
            {
                if (numbers[i] < smallValue)
                {
                    smallValue = numbers[i];
                }
            }
            Console.WriteLine("\n=============================\n");
            Console.WriteLine($"The smallest number is  = {smallValue}");
            Console.WriteLine("\n=============================\n");
        }
        else
        {
            Console.WriteLine("\n=============================\n");
            Console.WriteLine("[] - the list is empty");
            Console.WriteLine("\n=============================");
        }
    }
    else if (key == 'L') {
        if (len > 0)
        {
            largeValue = 0;
            for (int i = 0; i < len; i++)
            {
                if (numbers[i] > largeValue)
                {
                    largeValue = numbers[i];
                }
            }
            Console.WriteLine("\n=============================\n");
            Console.WriteLine($"The largest number is  = {largeValue}");
            Console.WriteLine("\n=============================\n");
        }
        else
        {
            Console.WriteLine("\n=============================\n");
            Console.WriteLine("[] - the list is empty");
            Console.WriteLine("\n=============================");
        }
    }
    else if (key == 'F') {
        Console.WriteLine("\n=============================\n");
        Console.Write("Enter the number to search ==> ");
        searchValue = Convert.ToInt32(Console.ReadLine());
        findValue = false;
        indexValue = -1;
        for (int i = 0; i < len; i++)
        {
            if(numbers[i] == searchValue){
                findValue = true;
                indexValue = i;
                break;
            }
        }
        if (findValue)
        {
            Console.WriteLine($"\nNeeded number in index {indexValue} ");
        }
        else
        {
            Console.WriteLine("\nNeeded number not in the list");
        }
        Console.WriteLine("\n=============================\n");
    }
    else if (key == 'T') {
        if (len > 1)
        {
            for (int i = 0; i < len - 1; i++)
            {
                for (int j = i + 1; j < len; j++)
                {
                    if (numbers[i] > numbers[j])
                    {
                        temp = numbers[i];
                        numbers[i] = numbers[j];
                        numbers[j] = temp;
                    }
                }
            }
            Console.WriteLine("\n=============================\n");
            Console.WriteLine("List sorted successed");
            Console.WriteLine("\n=============================\n");
        }
        else
        {
            Console.WriteLine("\n=============================\n");
            Console.WriteLine($"The List has {len} Items");
            Console.WriteLine("\n=============================\n");
        }
    }
    else if (key == 'W') {
        if (len > 1)
        {
            for (int i = 0; i < len - 1; i++)
            {
                for (int j = i + 1; j < len; j++)
                {
                    if (numbers[i] < numbers[j])
                    {
                        temp = numbers[i];
                        numbers[i] = numbers[j];
                        numbers[j] = temp;
                    }
                }
            }
            Console.WriteLine("\n=============================\n");
            Console.WriteLine("List sorted successed");
            Console.WriteLine("\n=============================\n");
        }
        else
        {
            Console.WriteLine("\n=============================\n");
            Console.WriteLine($"The List has {len} Items");
            Console.WriteLine("\n=============================\n");
        }
    }
    else if(key == 'H')
    {
        Console.WriteLine("\n=============================\n");
        Console.Write("Enter the first index ==> ");
        index_1 = Convert.ToInt32( Console.ReadLine() );
        Console.Write("Enter the second index ==> ");
        index_2 = Convert.ToInt32(Console.ReadLine());

        if ((index_1 > len -1) || (index_2 > len - 1))
        {
            Console.WriteLine("\n=============================\n");
            Console.WriteLine($"The List has {len} Items");
            Console.WriteLine("\n=============================\n");
        }
        else
        {
            temp = numbers[index_1];
            numbers[index_1] = numbers[index_2];
            numbers[index_2] = temp;
            Console.WriteLine("\n=============================\n");
            Console.WriteLine("Items have been swapped");
            Console.WriteLine("\n=============================\n");
        }

    }
    else if(key == 'D')
    {
        Console.WriteLine("\n=============================\n");
        Console.Write("Enter the first value ==> ");
        value_1 = Convert.ToInt32(Console.ReadLine());
        Console.Write("Enter the second value ==> ");
        value_2 = Convert.ToInt32(Console.ReadLine());

        for(int i = 0; i < len; i++)
        {
            if (numbers[i] == value_1)
            {
                index_1 = i; break;
            }
        }
        for (int i = 0; i < len; i++)
        {
            if (numbers[i] == value_2)
            {
                index_2 = i; break;
            }
        }

        temp = numbers[index_1];
        numbers[index_1] = numbers[index_2];
        numbers[index_2] = temp;
        Console.WriteLine("\n=============================\n");
        Console.WriteLine("Items have been swapped");
        Console.WriteLine("\n=============================\n");


    }
    else if (key == 'C') {
        numbers.Clear();
        Console.WriteLine("\n=============================\n");
        Console.WriteLine("List clear successed");
        Console.WriteLine("\n=============================\n");

    }
    else if (key == 'Q') {
        continue;
    }
    else
    {
        Console.WriteLine("\nInvalid Input...");
    }

        
} while (key != 'Q');