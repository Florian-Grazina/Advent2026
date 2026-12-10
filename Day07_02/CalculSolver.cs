using Common;

namespace Day07_02
{
    internal static class CalculSolver
    {
        internal static KeyValuePair<string, Coords>? CalculatePoint(Calcul calcul)
        {
            if (calcul.MissingCoords.Count == 0)
                return null;

            else if (calcul.MissingCoords.Count != 1)
                throw new Exception("wtf dude");

            string missingPoint = calcul.MissingCoords.First();
            ReorderCalculDependingOnMissingPoint(calcul.CalculQuery, missingPoint);

            return new KeyValuePair<string, Coords>(missingPoint, new(0, 0));
        }

        private static string ReorderCalculDependingOnMissingPoint(string calculQuery, string missingPoint)
        {
            // [A]=[B]+Coord
            string[] removeA = calculQuery.Split("=");

            if (removeA[0] == $"[{missingPoint}]")
                return calculQuery;

            // = [B]+Coord-[A]
            string addAToRightSide = removeA[1] += $"-{removeA[0]}";


            bool isMissingPointNegative = addAToRightSide == "-";
            return "";
        }
    }
}
