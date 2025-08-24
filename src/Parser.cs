using System.Globalization;

public class Parser
{
    
    public static UserCommand? ParseCommand(string userInput)
    {
        if (userInput == string.Empty)
        {
            return null;
        }
        TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
        //todo quotes.
        var commandList = userInput.Split(' ');
        if(Enum.TryParse(textInfo.ToTitleCase(commandList[0]), out Command userCommand))
        {
            return new UserCommand(userCommand, commandList[1..].ToList());
        }

        return new UserCommand(Command.None, commandList);
    }

}

