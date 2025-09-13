
using System.ComponentModel.DataAnnotations;
using System.Runtime.InteropServices.Marshalling;
using System.Text;

public class BaseCommand
{
   public UserCommand UserCommandInput;
   public Stream? standardOut;
   public Stream? standardIn;
   public Stream? StandardError;
   public BaseCommand? targetCommand = null;
   public virtual Task Run()
   {
      throw new NotImplementedException("Command not implemented.");
   }

   public BaseCommand(UserCommand command, BaseCommand? sourceCommand = null)
   {
      UserCommandInput = command;
      standardIn = sourceCommand?.standardOut;
      if (UserCommandInput.stdout is not null)
      {
         var output_file = Path.GetFullPath(UserCommandInput.stdout);
         if (!File.Exists(output_file))
         {
            standardOut = File.Create(output_file);
         }
         else
         {
            standardOut = File.Open(output_file, UserCommandInput.stdoutMode, FileAccess.Write);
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
            StandardError = File.Open(error_file, UserCommandInput.stdErrMode, FileAccess.Write);
         }
      }
      if (UserCommandInput.stdin is not null)
      {
         var input_file = Path.GetFullPath(UserCommandInput.stdin);
         standardIn = File.OpenRead(input_file);
      }
      if (UserCommandInput.targetChild is not null)
      {
         targetCommand = UserCommandInput.targetChild.Command switch
         {
            Command.Exit => new Exit(UserCommandInput.targetChild),
            Command.Echo => new Echo(UserCommandInput.targetChild),
            Command.Type => new Type(UserCommandInput.targetChild),
            Command.Pwd => new Pwd(UserCommandInput.targetChild),
            Command.Cd => new Cd(UserCommandInput.targetChild),
            _ => new RunExe(UserCommandInput.targetChild),
         };
      }
   }
   public void WriteToStdOut(string output)
   {
      if (standardOut is not null)
      {
         standardOut.Write(Encoding.ASCII.GetBytes(output));
         return;
      }
      Console.Write(output);
   }
   public void WriteToStdErr(string output)
   {
      if (StandardError is not null)
      {
         StandardError.Write(Encoding.ASCII.GetBytes(output));
         return;
      }
      Console.Error.Write(output);
   }
   public async Task WriteToStdErr(StreamReader streamReader)
   {
      var output = streamReader.BaseStream;
      await Task.Run(() =>
      {

         while (output.CanRead)
         {
            var ReadByte = output.ReadByte();
            if (ReadByte == -1) { break; }
            if (StandardError is not null)
            {
               StandardError.WriteByte((byte)ReadByte);
            }
            else
            {
               Console.Error.Write((char)ReadByte);
            }
         }
      });
      output.Close();
   }
   public async Task WriteToStdOut(StreamReader streamReader)
   {
      var output = streamReader.BaseStream;
      int ReadByte = -1;
      int lastByte = 10;
      await Task.Run(() =>
      {
         while (output.CanRead)
         {
            ReadByte = output.ReadByte();
            if (ReadByte == -1) { break; }
            if (targetCommand is not null)
            {
               targetCommand.standardIn?.WriteByte((byte)ReadByte);
            }
            else if (standardOut is not null)
            {
               standardOut.WriteByte((byte)ReadByte);
            }
            else
            {
               Console.Write((char)ReadByte);
            }
            lastByte = ReadByte;
         }
      });
      if (lastByte != 10)
      {
         if (standardOut is null) { Console.Write('\n'); }
         else { standardOut.WriteByte((byte)'\n'); }
      }
      output.Close();
   }

   public void CloseFiles()
   {
      standardIn?.Close();
      StandardError?.Close();
      standardOut?.Close();
   }

}