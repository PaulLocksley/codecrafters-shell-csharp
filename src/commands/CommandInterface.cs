
using System.ComponentModel.DataAnnotations;
using System.Reflection;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Serialization;
using System.Text;

public class BaseCommand
{
   public UserCommand UserCommandInput;
   public Stream? standardOut;
   public Stream? standardIn;
   public SemaphoreSlim writingToInput = new SemaphoreSlim(1);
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
         if (UserCommandInput.stdout == "*!)@")
         {
            standardOut = new MemoryStream();
         }
         else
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
      if (UserCommandInput.targetChild is not null)
      {
         targetCommand = UserCommandInput.targetChild.Command switch
         {
            Command.Exit => new Exit(UserCommandInput.targetChild, this),
            Command.Echo => new Echo(UserCommandInput.targetChild, this),
            Command.Type => new Type(UserCommandInput.targetChild, this),
            Command.Pwd => new Pwd(UserCommandInput.targetChild, this),
            Command.Cd => new Cd(UserCommandInput.targetChild, this),
            _ => new RunExe(UserCommandInput.targetChild, this),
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
      if (targetCommand is not null)
      {
         await targetCommand.writingToInput.WaitAsync();
      }
      await Task.Run(async () =>
         {
            while (output.CanRead)
            {
               ReadByte = output.ReadByte();
               if (ReadByte == -1) { break; }
               if (targetCommand is not null)
               {
                  if (targetCommand.standardIn is null) { throw new Exception("Target child has stdin not set;"); }
                  while (!targetCommand.standardIn!.CanWrite)
                  {
                     await Task.Delay(10);
                  }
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
      //todo: There should be some shared locking here.
      targetCommand?.standardIn?.Seek(0, 0);
      targetCommand?.writingToInput.Release();
      await Task.Delay(250); //give everything time to read last bytes.
      targetCommand?.standardIn?.Close();
      output.Close();
   }

   public void CloseFiles()
   {
      standardIn?.Close();
      StandardError?.Close();
      standardOut?.Close();
   }

}