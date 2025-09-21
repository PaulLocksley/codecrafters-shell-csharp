
using System.Collections.Concurrent;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.VisualBasic;

public class BaseCommand
{
   public UserCommand UserCommandInput;
   public Stream? standardOut;
   public ConcurrentQueue<Byte>? standardIn;
   public bool standardInClosed = false;
   public Stream? StandardError;
   public BaseCommand? targetCommand = null;
   public int parent_count = 1;
   public virtual Task Run()
   {
      throw new NotImplementedException("Command not implemented.");
   }

   public BaseCommand(UserCommand command, BaseCommand? sourceCommand = null)
   {
      Console.WriteLine($"{command.Args[0]} - source {sourceCommand}");
      UserCommandInput = command;
      if (sourceCommand is not null)
      {
         standardIn = new ConcurrentQueue<byte>();
         parent_count = 1 + sourceCommand.parent_count;
         Console.WriteLine($"{command.Args[0]} insetup {standardIn}");
      }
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
      if (targetCommand is not null)
      {
         if (targetCommand.standardIn is null) { throw new Exception("Target child has stdin not set;"); }
         foreach (var b in Encoding.ASCII.GetBytes(output))
         {
            targetCommand.standardIn?.Enqueue(b);
         }
         return;
      }
      else if (standardOut is not null)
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
   public Task WriteToStdOut(StreamReader streamReader, Process parent)
   {
      return Task.Run(async () =>
      {
         try
         {
            Console.WriteLine($"Starting stdout for process {UserCommandInput.Args[0]}");
            int ReadByte = -1;
            int lastByte = 10;
            //await Task.Delay(25 * parent_count); //gross hack.
            while (!parent.HasExited || streamReader.Peek() >= 0)
            {
               if (streamReader.Peek() < 0)
               {
                  await Task.Delay(5);
                  continue;

               }
               ReadByte = streamReader.Read();
               if (targetCommand is not null)
               {
                  if (targetCommand.standardIn is null) { throw new Exception("Target child has stdin not set;"); }
                  targetCommand.standardIn?.Enqueue((byte)ReadByte);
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
            if (lastByte != 10)
            {
               if (standardOut is null) { Console.Write('\n'); }
               else { standardOut.WriteByte((byte)'\n'); }
            }
            if (targetCommand is not null)
               targetCommand.standardInClosed = true;
            standardOut?.Flush();
            streamReader.Close();
            return;
         }
         catch (Exception e)
         {
            Console.WriteLine($"failed to write to stdout of process {UserCommandInput.Args[0]} with error {e}");
         }
      });
   }

   public void CloseFiles()
   {
      standardInClosed = true;
      if (targetCommand is not null)
         targetCommand.standardInClosed = true;
      StandardError?.Close();
      standardOut?.Close();
   }

}