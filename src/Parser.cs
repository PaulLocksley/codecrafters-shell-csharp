using System.Globalization;
using System.Security.AccessControl;
using System.Text;

public class Parser
{
    public static UserCommand? ParseCommand(string userInput)
    {
        char[] _splitChars = [' ', '"', '\''];

        if (userInput == string.Empty)
        {
            return null;
        }
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        //todo quotes.
        var splitUserInput = userInput.Split(' ', 2);
        var argumentList = new List<string>();
        var tmp = new StringBuilder();
        var inputCommand = Command.None;
        var tmp_word = "";
        if (Enum.TryParse(textInfo.ToTitleCase(splitUserInput[0]), out Command userCommand))
        {
            inputCommand = userCommand;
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
        var inword = true;
        for (int i = splitingChar == ' ' ? 0 : 1; i < splitUserInput[1].Length; i++)
        {   //this is disgusting.
            char consideration = splitUserInput[1][i];
            if (consideration == splitingChar)
            {
                if (splitingChar == '\'' && i + 1 < splitUserInput[1].Length && splitUserInput[1][i + 1] == splitingChar)
                {
                    i += 1;
                    continue;
                }
                inword = false;
                tmp_word = parseString(tmp.ToString(), splitingChar);
                if (tmp_word.Length > 0) { argumentList.Add(tmp_word); }
                tmp.Clear();
                i++;
                if (i >= splitUserInput[1].Length) { break; }
                consideration = splitUserInput[1][i];

            }
            if (_splitChars.Contains(consideration) && (!inword || splitingChar == ' '))
            {
                splitingChar = consideration;
                inword = true;
                continue;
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

