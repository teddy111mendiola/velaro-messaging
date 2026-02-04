using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Azure.Identity;
using Azure.ResourceManager;
using Azure.ResourceManager.Compute;
using Azure.ResourceManager.Compute.Models;
using Velaro.Messaging.Controllers;
using Velaro.Messaging.Extensions;
using System.Management.Automation;
using System.Management.Automation.Runspaces;
using System.Security;
using Azure;
using Azure.ResourceManager.Resources;
using Microsoft.AspNetCore.Http.HttpResults;
using Velaro.Shared;
using Exception = System.Exception;

namespace Velaro.Messaging.Services
{
    public interface IPythonService
    {
        Task<string> RunPythonScriptLocal(string pathToPythonScript, object paramObject = null);
        Task<string> RunPythonScriptOnAzureVMAsync(string scriptPath, object paramObject = null);
        WebCrawlingParameters FormatCrawlingParameters(WebCrawlingParameters webScrapingParameters);
        string RemoveMarkupTags(string content);
    }

    public class PythonService() : IPythonService
    {
        // Hey! Yes you, the one reading this, looks like you're on an adventure...A PYTHON RUNNIN' ADVENTURE!
        // Well that's great, because I'm gonna go on a Python Running adventure, with you, my friend dev! COME ON!!!
        // Have you properly setup your local environment to run python scripts?
        // No?, well what are you standing around for KnUcKlEhEaD, COME ON!!!
            // Steps
                // 1. Ensure you have Python installed locally
                    // Can Install Here: https://www.python.org/downloads/
                // 2. Create a folder for your python scripts and install any required libraries for your script
                    // Use "pip install" from command prompt after navigating to directory
                // 3. Set Environment Variable in rider for PYTHON_EXECUTABLE_LOCAL 
                    // Set to wherever Python is installed on your machine
                    // Can determine with "where python" in command prompt if unsure
                    // Environment Variable can be found in "Run -> Edit Configuration -> Environment Variables
                        // Find launchSettings.json to actually enter value
                        // *Wow!... that looks like a really good place to run a little python*
        // Make sure to test in your command prompt to see if it is working:
            // Testing in command prompt rather than in app can help show errors
        
        public async Task<string> RunPythonScriptLocal(string pathToPythonScript, object paramObject = null)
        {
            // Format Arguments for Script
            var parameters = ""; 
            if (paramObject != null)
            {
                parameters = ParseObjectsForPythonScript(paramObject);
            }
            
            // Create a new process to run the Python script
            ProcessStartInfo start = new ProcessStartInfo();
            start.FileName = Environment.GetEnvironmentVariable("PYTHON_EXECUTABLE_LOCAL") ?? string.Empty;
            start.Arguments = $"{pathToPythonScript} {parameters}";
            start.UseShellExecute = false;
            start.RedirectStandardOutput = true;
            start.RedirectStandardError = true;
            start.CreateNoWindow = false;
            
            // Initialize Output and Error Result
            string completeOutput;
            string completeError;
            
            // Run Process and Receive Data
            using (var process = new Process { StartInfo = start })
            {
                // Use a StringBuilder to collect output
                var outputBuilder = new StringBuilder();
                var errorBuilder = new StringBuilder();

                process.Start();

                // Create tasks for reading both streams asynchronously
                var readOutputTask = ReadStreamAsync(process.StandardOutput, outputBuilder, 
                    data => Console.WriteLine($"{data}"));
        
                var readErrorTask = ReadStreamAsync(process.StandardError, errorBuilder, 
                    data => Console.WriteLine($"{data}"));

                // Wait for the process to exit AND all output to be processed
                await Task.WhenAll(
                    Task.Run(() => process.WaitForExit()),
                    readOutputTask,
                    readErrorTask
                );

                Console.WriteLine("Process exited with code: " + process.ExitCode);
        
                // Access complete output if needed
                completeOutput = outputBuilder.ToString();
                completeError = errorBuilder.ToString();
            }
            
            return completeOutput;
        }

        public async Task<string> RunPythonScriptOnAzureVMAsync(string scriptPath, object paramObject = null)
        {
            // Format Arguments for Script
            var parameters = ""; 
            if (paramObject != null)
            {
                parameters = ParseObjectsForPythonScript(paramObject);
            }
            
            Console.WriteLine(parameters);
            
            // Get the VM Connection
            var vm = await GetVirtualMachineAsync("Velaro-Util-Av", "Default-Web-EastUS", AppSettings.CrawlerSubId);
            
            // Run Script on VM
            try
            {
                string pythonExe = AppSettings.CrawlerPythonDir;
                string psLine =
                    $"& \"{pythonExe}\" \"{scriptPath}\" {parameters} ";
                
                Console.WriteLine(psLine);  
                
                var runCommandInput = new RunCommandInput("RunPowerShellScript")     
                {
                    Script = { psLine }
                };
                
                // Execute the run command
                var operation = await vm.RunCommandAsync(WaitUntil.Completed, runCommandInput);
        
                // Get the result
                var result = operation.Value;
                var output = new StringBuilder();
                var errors = new StringBuilder();
                if (result.Value?.Count > 0)
                {
                    foreach (var instanceView in result.Value)
                    {
                        if (instanceView.Code?.Contains("StdOut") == true)
                        {
                            output.AppendLine(instanceView.Message);
                        }
                        else if (instanceView.Code?.Contains("StdErr") == true)
                        {
                            errors.AppendLine(instanceView.Message);
                        }
                    }
                }

                return output.ToString();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to run Python script on VM: {ex.Message}", ex);
            }
        }

        public WebCrawlingParameters FormatCrawlingParameters(WebCrawlingParameters webCrawlingParameters)
        {
            if (webCrawlingParameters.ExcludedCssSelector.IsNullOrEmpty())
            {
                webCrawlingParameters.ExcludedCssSelector = "none";
            }
            
            if (webCrawlingParameters.AICrawl == false)
            {
                webCrawlingParameters.AICrawlPrompt = "none";
            }
            
            if (webCrawlingParameters.CrawlUrlExclusion.IsNullOrEmpty())
            {
                webCrawlingParameters.CrawlUrlExclusion = "noexclusion";
            }

            if (webCrawlingParameters.CrawlUrlFilter.IsNullOrEmpty())
            {
                webCrawlingParameters.CrawlUrlFilter = "none";
            }

            return webCrawlingParameters;
        }

        private async Task<VirtualMachineResource> GetVirtualMachineAsync(string vmName, string resourceGroupName, string subscriptionId)
        {
            try
            {
                var credential = new ClientSecretCredential(AppSettings.CrawlerTenantId, AppSettings.CrawlerClientId, AppSettings.CrawlerClientSecret);
                var armClient = new ArmClient(credential);
                var subscriptionResource = armClient.GetSubscriptionResource(
                    SubscriptionResource.CreateResourceIdentifier(subscriptionId));

                var resourceGroupResource = await subscriptionResource.GetResourceGroupAsync(resourceGroupName);
                if (!resourceGroupResource.HasValue)
                {
                    throw new Exception($"Resource group '{resourceGroupName}' not found");
                }

                var virtualMachineResource = await resourceGroupResource.Value.GetVirtualMachineAsync(vmName);
                if (!virtualMachineResource.HasValue)
                {
                    throw new Exception($"Virtual machine '{vmName}' not found");
                }

                return virtualMachineResource.Value;
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to locate VM: {ex.Message}", ex);
            }
        }
        
        private string ParseObjectsForPythonScript(object obj)
        {
            var list = new List<string>();
            var argsSafe = true;
    
            if (obj == null)
            {
                return "";
            }

            // Handle String
            if (obj is string str)
            {
                return $"\"{str}\"";
            }
            
            // Handle Collections
            if (obj is IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                {
                    list.Add(item?.ToString() ?? "NULL");
                }
            }

            // Handle Objects
            foreach (PropertyInfo prop in obj.GetType().GetProperties())
            {
                object value = prop.GetValue(obj);
                if (value != null && value is IEnumerable listItem && !(value is string))
                {
                    var items = new List<string>();
                    foreach (var item in listItem)
                    {
                        list.Add(item?.ToString() ?? "NULL");
                        //items.Add(item?.ToString() ?? "NULL");
                    }
                    //list.Add($"{string.Join(" ", items)}");
                }
                else
                {
                    if (value == "")
                    {
                        continue;
                    }
                    list.Add($"{value?.ToString() ?? "NULL"}");
                }
            }
            
            // Validate that Arguments are Safe
            foreach (string arg in list)
            {
                var safe = IsSafeArgument(arg);
                if (!safe)
                {
                    argsSafe = false;
                    break;
                }
            }

            if (!argsSafe)
            {
                throw new Exception("Invalid parameters");
            }
            
            // Format Params
            string formattedParams = string.Join(" ", list.Select(arg => $"\"{arg}\""));
            
            return formattedParams;
        }
        
        private static bool IsSafeArgument(string argument)
        {
            if (string.IsNullOrEmpty(argument))
                return true;
            var regex = new Regex(
                @"^?!(?:.*?(?:[\|\&\;]|\.\.(?:[\/\\]|$)|%(?:\d\d|[\da-fA-F]{2})|\$(?:\{|\(|\w+)|(?<!\w)(?:rm|wget|curl|nc|bash|sh|cmd|powershell)(?!\w)|(?:echo|type|cat)\s+[^\s]+\s*[>\|]|(?:del|erase|rename|move|copy)\s+[^\s]+\s|(?:<|>)\s*[^\s]+|(?<!\w)(?:cmd|powershell|command\.com)(?:\s+|\/)|['""]\s*[^'\""]*(?:exec|system|eval)\b)).*$",
                RegexOptions.Compiled | RegexOptions.IgnoreCase | RegexOptions.Singleline);
            return !regex.IsMatch(argument);
        }
        
        private async Task ReadStreamAsync(StreamReader reader, StringBuilder builder, Action<string> callback)
        {
            // Create Buffer
            char[] buffer = new char[4096];
            int bytesRead;

            // Read Stream and Append Data to Output/Error 
            while ((bytesRead = await reader.ReadAsync(buffer, 0, buffer.Length)) > 0)
            {
                string data = new string(buffer, 0, bytesRead);
                if (data.Contains("Crawl4AI"))
                {
                    continue;
                }
                builder.Append(data);
                callback(data);
            }
        }

        private SecureString ConvertToSecureString(string password)
        {
            var secureString = new SecureString();
            foreach (char c in password)
            {
                secureString.AppendChar(c);
            }
            return secureString;
        }
        
        public string RemoveMarkupTags(string content)
        {
            var webScrapeInfo = content.TrimEnd('\r', '\n', ',');
            //webScrapeInfo = Regex.Replace(webScrapeInfo, @"[\r\n]+", "");
            webScrapeInfo = Regex.Replace(webScrapeInfo, @"\r", "");
            webScrapeInfo = Regex.Replace(webScrapeInfo, @"\n", "");
            webScrapeInfo = Regex.Replace(webScrapeInfo, @"\\u00a9", "");
            webScrapeInfo = Regex.Replace(webScrapeInfo, @"\\u201c", "");
            webScrapeInfo = Regex.Replace(webScrapeInfo, @"\\u201d", "");
            webScrapeInfo = "[" + webScrapeInfo + "]";
            return webScrapeInfo;
        }

    }
}

