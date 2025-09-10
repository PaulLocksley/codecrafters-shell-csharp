using System.Net.NetworkInformation;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using Gma.DataStructures.StringSearch;


public partial class InputController
{
    private Trie<string> trie;
    private string[] candidateList = [];
    private bool searchStringChanged = true;
    private List<string> input = new List<string>();
    private StringBuilder currentWord = new StringBuilder();
    private bool getBelledKid = false;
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
                input.Add(currentWord.ToString());
                break;
            }
            if (keyIn.KeyChar == 127)//backspace
            {
                if (currentWord.Length > 0) { currentWord.Length--; }
                else
                {
                    if (input.Count > 0)
                    {
                        currentWord.Append(input.Last());
                        input.RemoveAt(input.Count - 1);
                    }

                }
                Console.CursorLeft = Math.Max(2, Console.CursorLeft - 1);
                Console.Write(" ");
                Console.CursorLeft--;
                searchStringChanged = true;
                continue;
            }
            if (keyIn.KeyChar == 9)//tab
            {
                if (searchStringChanged)
                {
                    candidateList = [.. trie.Retrieve(currentWord.ToString())];
                    Array.Sort(candidateList);
                    searchStringChanged = false;
                    //Console.WriteLine($"\nPossible candidates are {string.Join(" ", candidateList)}");
                }
                if (candidateList.Length == 1 && currentWord.ToString().Trim() != candidateList[0])
                {
                    Console.Write(candidateList[0][currentWord.Length..] + ' ');
                    currentWord.Clear();
                    input.Add(candidateList[0] + ' ');
                }
                if (candidateList.Length == 0)
                {
                    Console.Write('\x07');
                }
                if (candidateList.Length > 1)
                {
                    var common_prefix = getCommonPrefix(candidateList);
                    if (common_prefix is not null)
                    {
                        Console.Write(common_prefix[currentWord.Length..]);
                        currentWord.Clear();
                        input.Add(common_prefix);
                        continue;
                    }
                    if (!getBelledKid)
                    {
                        getBelledKid = true;
                        Console.Write('\x07');
                        continue;
                    }
                    Console.Write('\n');
                    Console.WriteLine(string.Join("  ", candidateList));
                    Console.Write($"$ {input.Aggregate("", (x, y) => x + y)}{currentWord}");
                    //list of args ie:
                    //paull@pauls-gaming-pc:~/proj/tmp/codecrafters/codecrafters-shell-csharp$ code
                    // code             code.cmd         codecrafters     code-tunnel.exe
                    // paull@pauls-gaming-pc:~/proj/tmp/codecrafters/codecrafters-shell-csharp$ code
                    // code             code.cmd         codecrafters     code-tunnel.exe
                    // paull@pauls-gaming-pc:~/proj/tmp/codecrafters/codecrafters-shell-csharp$ code
                    // code             code.cmd         codecrafters     code-tunnel.exe
                }
                getBelledKid = false;
                continue;
            }
            searchStringChanged = true;
            currentWord.Append(keyIn.KeyChar);
            if (keyIn.KeyChar == 32)//space
            {
                input.Add(currentWord.ToString());
                currentWord.Clear();
            }
            Console.Write(keyIn.KeyChar);
            getBelledKid = false;
        }
        var returnString = string.Join("", input);
        input.Clear();
        currentWord.Clear();
        return returnString;
    }

    public InputController()
    {
        var commandList = new HashSet<string>();
        commandList.UnionWith(Enum.GetValues<Command>().Where(c => c != Command.None).Select(c => c.ToString().ToLower()));
        //search path.
        var paths = Environment.GetEnvironmentVariable("PATH")?.Split(":") ?? [];
        foreach (var path in paths)
        {
            if (!Path.IsPathFullyQualified(path) || !Path.Exists(path))
            {
                continue;
            }
            var directoryInfo = new DirectoryInfo(path);
            commandList.UnionWith(directoryInfo.EnumerateFiles().Select(di => di.Name));
        }
        trie = new Trie<string>();
        foreach (var command in commandList)
        {
            trie.Add(command, command);
        }
    }
    private string? getCommonPrefix(string[] candidates)
    {
        var smallestElement = candidateList.Aggregate((x, y) => x.Length < y.Length ? x : y);
        if (candidateList.All(x => x.StartsWith(smallestElement)))
        {
            return smallestElement;
        }
        return null;
    }
}

