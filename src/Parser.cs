using System.Globalization;
using System.Security.AccessControl;
using System.Text;

public class Parser
{
    public static UserCommand? ParseCommand(string userInput)
    {
        char[] _splitChars = ['"', '\''];

        if (userInput == string.Empty)
        {
            return null;
        }
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        //todo quotes.
        var splitUserInput = userInput.Split(' ', 2);
        var argumentList = new List<string>();
        var tmp = new StringBuilder();
        char splitingChar = ' ';
        var inputCommand = Command.None;
        if (Enum.TryParse(textInfo.ToTitleCase(splitUserInput[0]), out Command userCommand))
        {
            inputCommand = userCommand;
        }
        if (splitUserInput.Length == 1 || splitUserInput[1] == string.Empty)
        {
            return new UserCommand(inputCommand, argumentList);
        }

        splitingChar = splitUserInput[1][0] switch
        {
            '\'' => '\'',
            '"' => '"',
            _ => ' ',

        };
        for (int i = splitingChar == ' ' ? 0 : 1; i < splitUserInput[1].Length; i++)
        {
            char consideration = splitUserInput[1][i];
            if (consideration == splitingChar)
            {
                argumentList.Add(parseString(tmp.ToString(), splitingChar));
                tmp.Clear();
                i++;
                if (i >= splitUserInput[1].Length) { break; }
                consideration = splitUserInput[1][i];
            }
            if (_splitChars.Contains(consideration))
            {
                splitingChar = consideration;
                continue;
            }
            tmp.Append(consideration);
        }
        if (tmp.Length > 0) { argumentList.Add(parseString(tmp.ToString(), splitingChar)); }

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

