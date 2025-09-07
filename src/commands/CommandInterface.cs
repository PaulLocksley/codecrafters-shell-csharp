
using System.ComponentModel.DataAnnotations;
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
            if (standardOut is not null)
            {
               standardOut.WriteByte((byte)ReadByte);
               lastByte = ReadByte;
            }
            else
            {
               Console.Write((char)ReadByte);
               lastByte = ReadByte;
            }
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