using Common;

namespace Day07_02
{
    internal static class CalculGenerator
    {
        internal static Calcul GenerateIsFromCalcul(string line)
        {
            // A is +17,-161 from B

            string[] data = line.Split(" is ");
            string[] data2 = data[1].Split(" from ");

            string isPoint = data[0];
            string fromPoint = data2[1];

            string[] coordsRaw = data2[0].Split(",");
            Coords coords = new(coordsRaw[0], coordsRaw[1]);

            string query = $"[{isPoint}]=[{fromPoint}]+coords";
            return new Calcul(query, [isPoint, fromPoint], coords);
        }

        internal static Calcul GenerateBetweenCalcul(string line)
        {
            // D is between E and B
            return null;
        }

        internal static void UpdatePoints(IEnumerable<Calcul> calculs, Dictionary<string, Coords> points)
        {
            foreach(Calcul calcul in calculs.Where(c => c.MissingCoords.Count > 1))
            {
                foreach(string missingCoord in calcul.MissingCoords)
                {
                    if (points.TryGetValue(missingCoord, out Coords? coords))
                        calcul.UpdateParameters(missingCoord, coords);
                }
            }
        }
    }
}
