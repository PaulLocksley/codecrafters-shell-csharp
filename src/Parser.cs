using System.Globalization;
using System.Security.AccessControl;
using System.Text;

public class Parser
{
    public static UserCommand? ParseCommand(string userInput)
    {
        char[] _splitChars = [' ', '"', '\''];
        char[] concatChars = ['"', '\''];
        char[] quotedLiteralEscapeCandiates = ['"', '\\'];
        if (userInput == string.Empty)
        {
            return null;
        }
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        //todo quotes.
        var splitUserInput = userInput.Split(' ', 2);
        if (splitUserInput.Length != 2) { splitUserInput = new string[] { splitUserInput[0], "" }; }
        var argumentList = new List<string>();
        var tmp = new StringBuilder();
        var inputCommand = Command.None;
        var tmp_word = "";
        if (Enum.TryParse(textInfo.ToTitleCase(splitUserInput[0]), out Command userCommand))
        {
            inputCommand = userCommand;
        }
        else
        {
            //if this isn't real we need to add it back to the arguments.
            splitUserInput[1] = $"{splitUserInput[0]} {splitUserInput[1]}";
        }
        if (splitUserInput.Length == 1 || splitUserInput[1] == string.Empty)
        {
            return new UserCommand(inputCommand, argumentList);
        }

        char splitingChar = splitUserInput[1][0] switch
        {
            '\'' => '\'',
            '"' => '"',
            _ => ' ',

        };
        char consideration = ' ';
        for (int i = splitingChar == ' ' ? 0 : 1; i < splitUserInput[1].Length; i++)
        {
            consideration = splitUserInput[1][i];
            if (consideration == splitingChar)
            {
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
                tmp_word = parseString(tmp.ToString(), splitingChar);
                tmp.Clear();
                if (tmp_word.Length == 0) { continue; }
                argumentList.Add(tmp_word);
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
                tmp_word = parseString(tmp.ToString(), splitingChar);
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
        tmp_word = parseString(tmp.ToString(), splitingChar);
        if (tmp_word.Length > 0) { argumentList.Add(tmp_word); }

        //echo 'example     world' 'shell''test' script''hello
        //example     world shelltest scripthello
        return new UserCommand(inputCommand, argumentList);
    }

    private static string parseString(string entry, char seperator)
    {
        if (seperator == ' ')
        {
            return entry.Trim();
        }
        return entry;
    }

}

