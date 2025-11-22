using System.Reflection;
using static Program;

internal class Program
{
    public class TextEditor
    {
        public TextStack mainStack;
        public TextStack otherStack;

        public TextEditor()
        {
            mainStack = new TextStack();
            otherStack = new TextStack();
        }

        public void write(string s)
        {
            mainStack.push(s);
            otherStack.clear();
        }

        public void undo()
        {
            if (mainStack.Count>0)
            {
                otherStack.push(mainStack.pop());
            }
            else
            {
                Console.WriteLine("Invalid Operation");
            }
        }

        public void redo()
        {
            if (otherStack.Count > 0)
            {
                mainStack.push(otherStack.pop());
            }
            else
            {
                Console.WriteLine("Invalid Operation");
            }
        }

        public void show()
        {
            foreach (string item in mainStack.stack)
            {
                Console.Write(item + " ");
            }
            Console.WriteLine();
        }

        public void readCommand(string command)
        {
            CommandQ commandQ = new CommandQ();
            TextEditor textStack = new TextEditor();
            string CommandPart = "";

            for (int i = 0; i < command.Length; i++)
            {
                if (command[i] == ' ')
                {
                    commandQ.Enqueue(CommandPart);
                    CommandPart = "";
                }
                else if (i == command.Length - 1)
                {
                    commandQ.Enqueue(command[i].ToString());
                }
                else
                {
                    CommandPart += command[i];
                }
            }

            while (commandQ.commandQ.Count != 0)
            {
                CommandPart = commandQ.Dequeue();
                switch (CommandPart)
                {
                    case ("w"):
                        textStack.write(commandQ.Dequeue());
                        break;
                    case ("u"):
                        textStack.undo();
                        break;
                    case ("r"):
                        textStack.redo();
                        break;
                    case ("s"):
                        textStack.show();
                        break;
                }
            }
        }
    }    
    public class TextStack
    {
        public List<string> stack;
        public int Count;

        public TextStack()
        {
            stack = new List<string>();
            Count = 0;
        }

        public void push(string s)
        {
            stack.Add(s);
            Count++;
        }

        public string pop()
        {
            if (!isEmpty())
            {
                string temp=stack[stack.Count-1];
                stack.RemoveAt(stack.Count-1);
                Count--;
                return temp;
            }
            else
            {
                return null;
            }
        }

        public void clear()
        {
            stack.Clear();
            Count = 0;  
        }

        public bool isEmpty()
        {
            return stack.Count == 0;
        }
    }
    public class CommandQ
    {
        public List<string> commandQ;
        
        public CommandQ()
        {
            commandQ = new List<string>();
        }

        public void Enqueue(string item)
        {
            commandQ.Add(item);
        }

        public string Dequeue()
        {
            if (commandQ.Count != 0)
            {
                string temp = commandQ[0];
                commandQ.RemoveAt(0);
                return temp;
            }
            else
            {
                return null;
            }
        }
    }
    
    private static void Main(string[] args)
    {
        TextEditor textEditor = new TextEditor();
        textEditor.readCommand("w Data w MINING u w Structures s");
    }
}