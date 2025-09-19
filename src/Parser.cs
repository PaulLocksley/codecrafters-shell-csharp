using System.ComponentModel;
using System.Globalization;
using System.Runtime.InteropServices.Swift;
using System.Security.AccessControl;
using System.Text;
using System.Text.RegularExpressions;

public partial class Parser
{
    [GeneratedRegex(@"^1?>>?$", RegexOptions.Compiled)]
    private static partial Regex RedirectStandardOutPattern();
    [GeneratedRegex(@"^2>>?$", RegexOptions.Compiled)]
    private static partial Regex RedirectStandardErrPattern();
    private bool nextArgIsOut = false;
    private bool nextArgIsIn = false;
    private bool nextArgIsErr = false;
    private bool isAppending = false;
    private char splitingChar = ' ';
    public UserCommand? ParseCommand(string userInput)
    {
        char[] _splitChars = [' ', '"', '\''];
        char[] concatChars = ['"', '\''];
        char[] quotedLiteralEscapeCandiates = ['"', '\\'];
        if (userInput == string.Empty)
        {
            return null;
        }
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        var splitUserInput = userInput.TrimStart().Split(' ', 2);
        if (splitUserInput.Length != 2) { splitUserInput = new string[] { splitUserInput[0], "" }; }
        var tmp = new StringBuilder();
        string tmp_word;

        var returnCommand = new UserCommand(Command.None, new List<string>());
        if (Enum.TryParse(textInfo.ToTitleCase(splitUserInput[0]), out Command userCommand))
        {
            returnCommand.Command = userCommand;
        }
        else
        {
            //if this isn't real we need to add it back to the arguments.
            splitUserInput[1] = $"{splitUserInput[0]} {splitUserInput[1]}";
        }
        if (splitUserInput.Length == 1 || splitUserInput[1] == string.Empty)
        {
            return returnCommand;
        }

        splitingChar = splitUserInput[1][0] switch
        {
            '\'' => '\'',
            '"' => '"',
            _ => ' ',

        };
        char consideration;
        for (int i = splitingChar == ' ' ? 0 : 1; i < splitUserInput[1].Length; i++)
        {
            consideration = splitUserInput[1][i];
            //Console.WriteLine($"Consideration is: {consideration}, split char is {splitingChar}");
            if (consideration == '|' && splitingChar == ' ')
            {
                returnCommand.stdout = "*!)@";
                returnCommand.targetChild = ParseCommand(splitUserInput[1][(i + 1)..]);
                //Console.WriteLine($"{returnCommand.Command} Returning with child {returnCommand.targetChild.Command}");
                return returnCommand;
            }
            //we have found the end of a word.
            if (consideration == splitingChar)
            {
                //there is definitely a better way to model this whole state machine type thing. I will never know.
                //check if the next word will be concatted with back to back quote characters..
                if (consideration != ' ' && i + 1 < splitUserInput[1].Length && concatChars.Contains(splitUserInput[1][i + 1]))
                {
                    splitingChar = splitUserInput[1][i + 1];
                    i++;
                    continue;
                }
                //we also need to concat if this character is a quote and the next on is not whitespace.
                if (consideration != ' ' && i + 1 < splitUserInput[1].Length && concatChars.Contains(consideration) && splitUserInput[1][i + 1] != ' ')
                {
                    splitingChar = consideration;
                    continue;
                }
                //if we find the end of the quote. or the end of the
                tmp_word = parseString(tmp.ToString());
                tmp.Clear();
                if (tmp_word.Length == 0) { continue; }
                //check for stdio redirection.
                if (splitingChar == ' ' && (tmp_word.Contains('>') || tmp_word.Contains('<')))
                {
                    if (RedirectStandardOutPattern().IsMatch(tmp_word))
                        nextArgIsOut = true;
                    if (RedirectStandardErrPattern().IsMatch(tmp_word))
                        nextArgIsErr = true;
                    if (tmp_word.Contains(">>"))
                        isAppending = true;
                    //fast forward to next split character
                    while (i < splitUserInput[1].Length && _splitChars.Contains(splitUserInput[1][i]))
                    {
                        i++;
                    }
                    i--;
                    splitingChar = splitUserInput[1][i];
                    continue;
                }
                if (nextArgIsIn || nextArgIsErr || nextArgIsOut)
                {
                    addIoRedirectsToCommand(ref returnCommand, tmp_word);
                    continue;
                }
                returnCommand.Args.Add(tmp_word);
                //fast forward to next split character
                while (i < splitUserInput[1].Length && _splitChars.Contains(splitUserInput[1][i]))
                {
                    i++;
                }
                i--;
                splitingChar = splitUserInput[1][i];
                continue;
            }
            //Special case to concat new string against whitespace separated string.
            if (splitingChar == ' ' && concatChars.Contains(consideration))
            {
                tmp_word = parseString(tmp.ToString());
                tmp.Clear();
                tmp.Append(tmp_word);
                splitingChar = consideration;
                i++;
                continue;
                //concat and update split char if ' or " found
            }
            if (consideration == '\\' && splitingChar == ' ')
            {
                i++;
                if (i >= splitUserInput[1].Length) { continue; }
                consideration = splitUserInput[1][i];
            }
            if (consideration == '\\' && splitingChar == '"')
            {
                if (i + 1 < splitUserInput[1].Length && quotedLiteralEscapeCandiates.Contains(splitUserInput[1][i + 1]))
                {
                    i++;
                    consideration = splitUserInput[1][i];
                }
            }
            tmp.Append(consideration);
        }
        tmp_word = parseString(tmp.ToString());
        if (tmp_word.Length > 0)
        {
            if (nextArgIsIn || nextArgIsErr || nextArgIsOut)
            {
                addIoRedirectsToCommand(ref returnCommand, tmp_word);
            }
            else
            {
                returnCommand.Args.Add(tmp_word);
            }
        }

        //echo 'example     world' 'shell''test' script''hello
        //example     world shelltest scripthello

        return returnCommand;
    }
    private void addIoRedirectsToCommand(ref UserCommand command, string word)
    {
        if (nextArgIsOut)
        {
            command.stdout = word;
            //Console.WriteLine($"Setting output to:  {word}");
            command.stdoutMode = isAppending ? FileMode.Append : FileMode.Create;
        }
        if (nextArgIsErr)
        {
            command.stderr = word;
            command.stdErrMode = isAppending ? FileMode.Append : FileMode.Create;
        }
        nextArgIsErr = false;
        nextArgIsIn = false;
        nextArgIsOut = false;
        isAppending = false;
    }
    private string parseString(string entry)
    {
        if (splitingChar == ' ')
        {
            return entry.Trim();
        }
        return entry;
    }

}

