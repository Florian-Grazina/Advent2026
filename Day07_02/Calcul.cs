using Common;

namespace Day07_02
{
    internal class Calcul
    {
        private Coords _coords;
        public string CalculQuery { get; set; }
        public Dictionary<string, Coords> Parameters { get; }
        public HashSet<string> MissingCoords;

        public Calcul(string calculQuery, List<string> parametersId, Coords coords)
        {
            CalculQuery = calculQuery;
            Parameters = parametersId.ToDictionary(x => x, x => new Coords(0, 0));
            MissingCoords = [.. parametersId];
            _coords = coords;
        }

        internal void UpdateParameters(string missingCoord, Coords coords)
        {
            Parameters[missingCoord] = coords;
            MissingCoords.Remove(missingCoord);
        }
    }
}
