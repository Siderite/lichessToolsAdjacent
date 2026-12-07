using AssetGenerator.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace AssetGenerator.Implementations
{
    /// <summary>
    /// Generates the Lichess round tag/class CSS classes
    /// </summary>
    /// <param name="logger"></param>
    public class RoundConstantsGenerator(
          ILogger<RoundConstantsGenerator> logger
        ) : IRoundConstantsGenerator
    {
        private const string _constantsFileUrl= "https://raw.githubusercontent.com/lichess-org/lila/refs/heads/master/ui/round/css/_constants.scss";
        private const string constantsFile = "Output/constants.txt";

        /// <summary>
        /// Generates the Lichess round tag/class CSS classes in a text file to replace the one in lichessConstants tool
        /// </summary>
        /// <returns></returns>
        public async Task Generate()
        {
            using (var client = new HttpClient())
            {
                logger.LogInformation("Generating icon files...");
                var text = await client.GetStringAsync(_constantsFileUrl + "?x=" + new Random().Next());
                Directory.CreateDirectory("Output");

                File.Delete(constantsFile);
                File.AppendAllText(constantsFile, "/* generate this with RoundConstantsGenerator */\r\nlichessConstants = {\r\n");

                Regex.Matches(text, @"\$(?<name>[\w]+-(tag|class)): '(?<value>[^']+)';", RegexOptions.Singleline)
                    .Select(m => new
                    {
                        name = m.Groups["name"].Value,
                        value = m.Groups["value"].Value
                    })
                    .ToList()
                    .ForEach(a =>
                    {
                        File.AppendAllText(constantsFile, $"  '{a.name}': '{a.value}',\r\n");
                    });

                File.AppendAllText(constantsFile, "};\r\n");
                logger.LogInformation("Constants generated successfully.");

            }
        }
    }
}