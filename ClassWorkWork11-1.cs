using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1
{
    internal class ClassWorkWork11_1
    {

       static void Main(string[] args)
       {
            LinkedList<Book> Library = new LinkedList<Book>();

            int chosenAction1 = -1;
            int chosenAction2 = -1;
            while (chosenAction1 != 0)
            {
                Console.WriteLine("Actions: 1 - add book, 2 - delete book, 3 - search book by parameter, 4 - Print all");
                chosenAction1 = int.Parse(Console.ReadLine());
                switch (chosenAction1)
                {
                    case 1:
                        Book temp = new Book();
                        Console.WriteLine("Name:");
                        temp.Name = Console.ReadLine();
                        Console.WriteLine("Author:");
                        temp.AuthorName = Console.ReadLine();
                        Console.WriteLine("Genre:");
                        temp.Genre = Console.ReadLine();
                        Console.WriteLine("Release Date:");
                        temp.DateOfRelease = Console.ReadLine();

                        Console.WriteLine("Actions: 1 - add at beginning, 2 - add at end, 3 - add after index");
                        chosenAction2 = int.Parse(Console.ReadLine());

                        switch (chosenAction2)
                        {
                            case 1:
                                Library.AddFirst(temp);
                                break;
                            case 2:
                                Library.AddLast(temp);
                                break;
                            case 3:
                                Console.WriteLine("Index: ");
                                int tempInt = Library.Count();
                                while (tempInt >= Library.Count)
                                {
                                    tempInt = int.Parse(Console.ReadLine());
                                }

                                LinkedListNode<Book> tempNode1 = Library.First;
                                for (int i = 0; i < tempInt; i++)
                                {
                                    tempNode1 = tempNode1.Next;
                                }

                                Library.AddAfter(tempNode1, temp);

                                break;
                        }
                        break;
                    case 2:
                        Console.WriteLine("Actions: 1 - delete at beginning, 2 - delete at end, 3 - delete after index");
                        chosenAction2 = int.Parse(Console.ReadLine());
                        switch (chosenAction2)
                        {
                            case 1:
                                Library.RemoveFirst();
                                break;
                            case 2:
                                Library.RemoveLast();
                                break;
                            case 3:
                                Console.WriteLine("Index: ");
                                int tempInt = Library.Count();
                                while (tempInt >= Library.Count)
                                {
                                    tempInt = int.Parse(Console.ReadLine());
                                }

                                LinkedListNode<Book> tempNode1 = Library.First;
                                for (int i = 0; i < tempInt; i++)
                                {
                                    tempNode1 = tempNode1.Next;
                                }

                                Library.Remove(tempNode1);
                                break;
                        }
                        break;
                    case 3:
                        Console.WriteLine("Search: 1 - by book name, 2 - by author name, 3 - by genre, 4 - by release date");
                        chosenAction2 = int.Parse(Console.ReadLine());

                        Console.WriteLine("Enter Value:");
                        string tempString = Console.ReadLine();

                        LinkedListNode<Book> tempNode2 = Library.First;
                        for (int i = 0; i < Library.Count(); i++)
                        {
                            switch (chosenAction2)
                            {
                                case 1:
                                    if (tempNode2.Value.Name == tempString)
                                    {
                                        Console.WriteLine(tempNode2.Value);
                                    }
                                    break;
                                case 2:
                                    if (tempNode2.Value.AuthorName == tempString)
                                    {
                                        Console.WriteLine(tempNode2.Value);
                                    }
                                    break;
                                case 3:
                                    if (tempNode2.Value.Genre == tempString)
                                    {
                                        Console.WriteLine(tempNode2.Value);
                                    }
                                    break;
                                case 4:
                                    if (tempNode2.Value.DateOfRelease == tempString)
                                    {
                                        Console.WriteLine(tempNode2.Value);
                                    }
                                    break;
                            }
                            tempNode2 = tempNode2.Next;
                        }
                        break;
                    case 4:
                        LinkedListNode<Book> tempNode3 = Library.First;
                        for (int i = 0; i < Library.Count; i++)
                        {
                            Console.WriteLine(tempNode3.Value);
                            tempNode3 = tempNode3.Next;
                        }
                        break;
                }
            }
       }
    }
    public class Book
    {
        public string Name { get; set; }
        public string AuthorName { get; set; }
        public string Genre { get; set; }
        public string DateOfRelease { get; set; }

        public override string ToString()
        {
            return Name + " , " + AuthorName + " , " + Genre + " , " + DateOfRelease;
        }

    }
}
