using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Diagnostics;
using System.Security.Cryptography;

namespace KSPOTHelper.License
{
    /// <summary>
    /// PC 고유번호 Helper
    /// </summary>
    public class MachineCodeHelper
    {
        /// <summary>
        /// Computes a machine code for Windows using SHA-256.
        /// </summary>
        /// <param name="v">Version of the method. If set to 2, computes machine code using UUID.</param>
        /// <returns>A string representation of the machine code.</returns>
        public static string GetMachineCodePI(int v = 1)
        {
            if (v == 2)
            {
                // Get the system UUID and compute its SHA-256 hash
                string uuid = GetSystemUUID();
                return ComputeSHA256Hash(uuid);
            }
            else
            {
                throw new ArgumentException("Version can either be 1 or 2.");
            }
        }

        /// <summary>
        /// Gets the system UUID using WMIC command.
        /// </summary>
        /// <returns>A string representing the system UUID.</returns>
        private static string GetSystemUUID()
        {
            string output = ExecCommand("cmd.exe", "/C wmic csproduct get uuid");
            // UUID line may contain extra spaces or text; extract the UUID part
            return output.Trim().Replace("UUID", "").Trim();
        }

        /// <summary>
        /// Executes a command and returns the output.
        /// </summary>
        /// <param name="fileName">The name of the executable to run.</param>
        /// <param name="args">The arguments to pass to the executable.</param>
        /// <returns>The output of the command.</returns>
        private static string ExecCommand(string fileName, string args)
        {
            using (var proc = new Process
            {
                StartInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = args,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true,
                    StandardOutputEncoding = Encoding.UTF8
                }
            })
            {
                proc.Start();
                string output = proc.StandardOutput.ReadToEnd();
                proc.WaitForExit();
                return output;
            }
        }

        /// <summary>
        /// Computes the SHA-256 hash of the input string.
        /// </summary>
        /// <param name="input">The input string to hash.</param>
        /// <returns>A string representation of the SHA-256 hash.</returns>
        private static string ComputeSHA256Hash(string input)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = Encoding.UTF8.GetBytes(input);
                byte[] hash = sha256.ComputeHash(bytes);
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }
    }
}
