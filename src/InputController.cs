using System.Security.Cryptography.X509Certificates;
using System.Text;
using Gma.DataStructures.StringSearch;


public partial class InputController
{
    private Trie<string> trie;
    private string[] candidateList = [];
    private int candidateIdx = 0;
    private bool searchStringChanged = true;
    private StringBuilder input = new StringBuilder();
    private StringBuilder currentWord = new StringBuilder();
    private int StartOfWord = 2;
    public string CollectInput()
    {
        ConsoleKeyInfo keyIn;
        while (true)
        {
            keyIn = Console.ReadKey(intercept: true);
            //Console.WriteLine((int)keyIn.KeyChar);
            if (keyIn.KeyChar == 10 || keyIn.KeyChar == 13)//return
            {
                Console.Write("\n");
                input.Append(currentWord);
                break;
            }
            if (keyIn.KeyChar == 127)//backspace
            {
                if (currentWord.Length > 0) { currentWord.Length--; }
                Console.CursorLeft = Math.Max(2, Console.CursorLeft - 1);
                Console.Write(" ");
                Console.CursorLeft--;
            }
            if (keyIn.KeyChar == 9)//tab
            {
                Console.WriteLine("tab pressey presed");
                Console.WriteLine(currentWord.ToString());
                Console.WriteLine(currentWord.ToString().Trim());
                Console.WriteLine(currentWord.ToString().Trim());
                if (searchStringChanged)
                {
                    candidateList = [.. trie.Retrieve(currentWord.ToString())];
                    searchStringChanged = false;
                    candidateIdx = -1;
                    foreach (var candiadte in candidateList)
                    {
                        Console.WriteLine($"{candiadte} -cdt");
                    }
                }
                candidateIdx++;
                if (candidateIdx < candidateList.Length)
                {
                    Console.CursorLeft = StartOfWord;
                    Console.Write(' ' * 10);
                    Console.CursorLeft = StartOfWord;
                    Console.Write(candidateList[candidateIdx]);
                    currentWord.Clear();
                    currentWord.Append(candidateList[candidateIdx]);
                }
                continue;
            }
            searchStringChanged = true;
            currentWord.Append(keyIn.KeyChar);
            if (keyIn.KeyChar == 32)//space
            {
                input.Append(currentWord);
                StartOfWord = Console.CursorLeft;
                currentWord.Clear();
            }
            Console.Write(keyIn.KeyChar);
            //break;
        }
        var returnString = input.ToString();
        input.Clear();
        return returnString;
    }

    public InputController()
    {
        var commandList = new HashSet<string>();
        commandList.UnionWith(Enum.GetValues<Command>().Where(c => c != Command.None).Select(c => c.ToString().ToLower()));
        //search path.
        trie = new Trie<string>();
        foreach (var command in commandList)
        {
            trie.Add(command, command);
        }
    }

}

