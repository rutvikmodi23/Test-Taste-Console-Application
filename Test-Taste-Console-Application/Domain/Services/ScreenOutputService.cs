using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Test_Taste_Console_Application.Constants;
using Test_Taste_Console_Application.Domain.Objects;
using Test_Taste_Console_Application.Domain.Services.Interfaces;
using Test_Taste_Console_Application.Utilities;

namespace Test_Taste_Console_Application.Domain.Services
{
    /// <inheritdoc />
    public class ScreenOutputService : IOutputService
    {
        private readonly IPlanetService _planetService;

        private readonly IMoonService _moonService;

        public ScreenOutputService(IPlanetService planetService, IMoonService moonService)
        {
            _planetService = planetService;
            _moonService = moonService;
        }

        public async Task OutputAllPlanetsAndTheirMoonsToConsole()
        {
            //The service gets all the planets from the API.
            var planets = (await _planetService.GetAllPlanetsAsync()).ToArray();

            //If the planets aren't found, then the function stops and tells that to the user via the console.
            if (!planets.Any())
            {
                Console.WriteLine(OutputString.NoPlanetsFound);
                return;
            }

            //The column sizes and labels for the planets are configured here. 
            var columnSizesForPlanets = new[] { 20, 20, 30, 20 };
            var columnLabelsForPlanets = new[]
            {
                OutputString.PlanetNumber, OutputString.PlanetId, OutputString.PlanetSemiMajorAxis,
                OutputString.TotalMoons
            };

            //The column sizes and labels for the moons are configured here.
            //The second moon's column needs the 2 extra '-' characters so that it's aligned with the planet's column.
            var columnSizesForMoons = new[] { 20, 70 + 2 };
            var columnLabelsForMoons = new[]
            {
                OutputString.MoonNumber, OutputString.MoonId
            };

            //The for loop creates the correct output.
            for (int i = 0, j = 1; i < planets.Length; i++, j++)
            {
                //First the line is created.
                ConsoleWriter.CreateLine(columnSizesForPlanets);

                //Under the line the header is created.
                ConsoleWriter.CreateText(columnLabelsForPlanets, columnSizesForPlanets);

                //Under the header the planet data is shown.
                ConsoleWriter.CreateText(
                    new[]
                    {
                        j.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(planets[i].Id),
                        planets[i].SemiMajorAxis.ToString(),
                        planets[i].Moons.Count.ToString()
                    },
                    columnSizesForPlanets);

                //Under the planet data the header for the moons is created.
                ConsoleWriter.CreateLine(columnSizesForPlanets);
                ConsoleWriter.CreateText(columnLabelsForMoons, columnSizesForMoons);

                //The for loop creates the correct output.
                for (int k = 0, l = 1; k < planets[i].Moons.Count; k++, l++)
                {
                    ConsoleWriter.CreateText(
                        new[]
                        {
                            l.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(planets[i].Moons.ElementAt(k).Id)
                        },
                        columnSizesForMoons);
                }

                //Under the data the footer is created.
                ConsoleWriter.CreateLine(columnSizesForMoons);
                ConsoleWriter.CreateEmptyLines(2);

                /*
                    This is an example of the output for the planet Earth:
                    --------------------+--------------------+------------------------------+--------------------
                    Planet's Number     |Planet's Id         |Planet's Semi-Major Axis      |Total Moons
                    10                  |Terre               |0                             |1
                    --------------------+--------------------+------------------------------+--------------------
                    Moon's Number       |Moon's Id
                    1                   |La Lune
                    --------------------+------------------------------------------------------------------------
                */
            }
        }

        public async Task OutputAllMoonsAndTheirMassToConsole()
        {
            Console.WriteLine("Loading data from Solar System API for moons");
            ConsoleWriter.CreateEmptyLines(1);
            //The function works the same way as the PrintAllPlanetsAndTheirMoonsToConsole function. You can find more comments there.
            var moons = (await _moonService.GetAllMoonsAsync()).ToArray();

            Console.WriteLine("Writing results to console and file...");
            ConsoleWriter.CreateEmptyLines(1);
            if (!moons.Any())
            {
                Console.WriteLine(OutputString.NoMoonsFound);
                return;
            }

            var columnSizesForMoons = new[] { 20, 20, 30, 20 };
            var columnLabelsForMoons = new[]
            {
                OutputString.MoonNumber, OutputString.MoonId, OutputString.MoonMassExponent, OutputString.MoonMassValue
            };

            ConsoleWriter.CreateHeader(columnLabelsForMoons, columnSizesForMoons);

            for (int i = 0, j = 1; i < moons.Length; i++, j++)
            {
                ConsoleWriter.CreateText(
                    new[]
                    {
                        j.ToString(), CultureInfoUtility.TextInfo.ToTitleCase(moons[i].Id),
                        moons[i].MassExponent.ToString(), moons[i].MassValue.ToString()
                    },
                    columnSizesForMoons);
            }

            ConsoleWriter.CreateLine(columnSizesForMoons);
            ConsoleWriter.CreateEmptyLines(2);

            WriteMoons(moons);
            /*
                This is an example of the output for the moon around the earth:
                --------------------+--------------------+------------------------------+--------------------
                Moon's Number       |Moon's Id           |Moon's Mass Exponent          |Moon's Mass Value
                --------------------+--------------------+------------------------------+--------------------
                1                   |Lune                |22                            |7,346             
                ...more data...
                --------------------+--------------------+------------------------------+--------------------
             */
        }

        public async Task OutputAllPlanetsAndTheirAverageMoonGravityToConsole()
        {
            Console.WriteLine("Loading data from Solar System API for planets and moons");
            ConsoleWriter.CreateEmptyLines(1);
            //The function works the same way as the PrintAllPlanetsAndTheirMoonsToConsole function. You can find more comments there.
            var planets = (await _planetService.GetAllPlanetsAsync()).ToArray();

            Console.WriteLine("Writing results to console and file...");
            ConsoleWriter.CreateEmptyLines(1);
            if (!planets.Any())
            {
                Console.WriteLine(OutputString.NoMoonsFound);
                return;
            }

            var columnSizes = new[] { 20, 40 };
            var columnLabels = new[]
            {
                OutputString.PlanetId, OutputString.PlanetMoonAverageTemperature
            };


            ConsoleWriter.CreateHeader(columnLabels, columnSizes);

            foreach (Planet planet in planets.Where(p => p.HasMoons()))
            {
                ConsoleWriter.CreateText(
                        new[]
                        {
                            planet.Id, planet.AverageTemperature + " K"
                        },
                        columnSizes);
            }

            ConsoleWriter.CreateLine(columnSizes);
            ConsoleWriter.CreateEmptyLines(2);
            
            WritePlanets(planets.Where(p => p.HasMoons()));
            /*
                --------------------+--------------------------------------------------
                Planet's Number     |Planet's Average Moon Gravity
                --------------------+--------------------------------------------------
                1                   |0.0f
                --------------------+--------------------------------------------------
            */
        }

        public void WritePlanets(IEnumerable<Planet> planets)
        {
            StringBuilder sb = new();

            sb.AppendLine(
                $"{OutputString.PlanetId}," +
                $"{OutputString.PlanetMoonAverageGravity}");

            if (!planets.Any())
            {
                sb.AppendLine(OutputString.NoPlanetsFound);
            }
            else
            {
                foreach (var planet in planets)
                {
                    sb.AppendLine(
                        $"{planet.Id}," +
                        $"{planet.AverageTemperature} K");
                }
            }

            FileWriter.Write(
                PathName.AllPlanetsAndTheirAverageMoonTemperatureFile,
                sb.ToString(),
                append: false);
        }

        public void WriteMoons(IEnumerable<Moon> moons)
        {
            StringBuilder sb = new();
            int index = 1;

            if (!moons.Any())
            {
                sb.AppendLine(OutputString.NoMoonsFound);
            }
            else
            {
                // CSV header (write once if needed)
                sb.AppendLine(
                    $"{OutputString.MoonNumber}," +
                    $"{OutputString.MoonId}," +
                    $"{OutputString.MoonMassExponent}," +
                    $"{OutputString.MoonMassValue}");

                foreach (var moon in moons)
                {
                    sb.AppendLine(
                        $"{index}," +
                        $"{CultureInfoUtility.TextInfo.ToTitleCase(moon.Id)}," +
                        $"{moon.MassExponent.ToString(CultureInfo.InvariantCulture)}," +
                        $"{moon.MassValue.ToString(CultureInfo.InvariantCulture)}");

                    index++;
                }
            }

            FileWriter.Write(
                PathName.AllMoonsAndTheirMassFile,
                sb.ToString(),
                append: true);
        }
    }
}
