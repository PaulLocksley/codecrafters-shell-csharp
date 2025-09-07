
using System.Text;

public class BaseCommand
{
   public UserCommand UserCommandInput;
   public FileStream? standardOut;
   public FileStream? standardIn;
   public FileStream? StandardError;
   public virtual Task Run()
   {
      throw new NotImplementedException("Command not implemented.");
   }

   public BaseCommand(UserCommand command)
   {
      UserCommandInput = command;
      if (UserCommandInput.stdout is not null)
      {
         var output_file = Path.GetFullPath(UserCommandInput.stdout);
         if (!File.Exists(output_file))
         {
            standardOut = File.Create(output_file);
         }
         else
         {
            if (UserCommandInput.stdoutMode == FileMode.CreateNew)
               File.Delete(output_file);
            standardOut = File.OpenWrite(output_file);
         }
      }
      if (UserCommandInput.stderr is not null)
      {
         var error_file = Path.GetFullPath(UserCommandInput.stderr);
         if (!File.Exists(error_file))
         {
            StandardError = File.Create(error_file);
         }
         else
         {
            if (UserCommandInput.stdErrMode == FileMode.CreateNew)
               File.Delete(error_file);
            StandardError = File.OpenWrite(error_file);
         }
      }
      if (UserCommandInput.stdin is not null)
      {
         var input_file = Path.GetFullPath(UserCommandInput.stdin);
         standardIn = File.OpenRead(input_file);
      }
   }
   public void WriteToStdOut(string output)
   {
      if (standardOut is not null)
      {
         standardOut.Write(Encoding.ASCII.GetBytes(output));
         return;
      }
      Console.WriteLine(output);
   }
   public void WriteToStdErr(string output)
   {
      if (StandardError is not null)
      {
         StandardError.Write(Encoding.ASCII.GetBytes(output));
         return;
      }
      Console.Error.WriteLine(output);
   }
   public void CloseFiles()
   {
      standardIn?.Close();
      StandardError?.Close();
      standardOut?.Close();
   }

}