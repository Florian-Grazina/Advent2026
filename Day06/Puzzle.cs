using Common;

namespace Day06
{
    public class Puzzle : DayPuzzle
    {
        private Dictionary<int, Paul> pauls = [];

        public override object SolvePart1()
        {
            CreateDico();

            while (pauls.Count > 1)
            {
                Shrink();
            }

            return pauls.First().Key;
        }

        public override object SolvePart2()
        {
            CreateDico();

            SetCoordsToPauls();

            PrintMap();

            return $"{pauls[2026].X + 20},{pauls[2026].Y + 26}";
        }

        private void CreateDico()
        {
            pauls = [];

            foreach (string line in _input)
            {
                HashSet<int> paulIds = [];
                var splittedLines = line.Split('-');

                int poleId = int.Parse(splittedLines[0]);

                if (!pauls.TryGetValue(poleId, out Paul? paul))
                {
                    paul = new(poleId);
                    pauls.Add(poleId, paul);
                }

                HashSet<int> polesToLinkId = splittedLines[1].Split(',').Select(int.Parse).ToHashSet();
                HashSet<Paul> polesToLink = polesToLinkId.Select(x =>
                {
                    if (!pauls.TryGetValue(x, out Paul? paul))
                    {
                        paul = new(x);
                        pauls.Add(x, paul);
                    }
                    return paul;
                })
                    .ToHashSet();

                paul.Link(polesToLink);
            }
        }

        private void Shrink()
        {
            List<int> idToRemove = pauls
                .Where(p => p.Value.NumberOfLinks <= 3)
                .Select(p => p.Value.Id)
                .ToList();

            foreach (int id in idToRemove)
                pauls.Remove(id);

            foreach (Paul paul in pauls.Values)
                paul.Unlink(idToRemove);
        }

        private void SetCoordsToPauls()
        {
            // 0 - first - last
            // 1 - first - last
            // 2 - first - last
            // 3 - first

            Coords startingCoords = new(0, 0);

            Paul firstCorner = pauls
                .Where(p => p.Value.NumberOfLinks == 2)
                .Select(x => x.Value).ToArray()[2];

            firstCorner.Coords = startingCoords;

            Paul lastPieceSet = firstCorner.LinkedPauls.Values.First();
            //Paul lastPieceSet = firstCorner.LinkedPauls.Values.Last();
            lastPieceSet.Coords = CoordsSetter.CreateNextCoord(firstCorner.Coords);

            Paul beforeLastPieceSet = firstCorner;
            Paul beforeBeforeLastPieceSet = firstCorner;
            bool hasRotatedLastCheck = false;

            while (pauls.Any(p => p.Value.NumberOfLinksCoord > 0))
            {
                List<Paul> availablePaules = lastPieceSet.GetAvailablePaules().ToList();

                if (availablePaules.Count == 1)
                {
                    CoordsSetter.Rotate();
                    hasRotatedLastCheck = true;
                    Paul availablePaul = availablePaules.First();
                    availablePaul.Coords = CoordsSetter.CreateNextCoord(lastPieceSet.Coords);

                    beforeBeforeLastPieceSet = beforeLastPieceSet;
                    beforeLastPieceSet = lastPieceSet;
                    lastPieceSet = availablePaul;
                }

                else
                {
                    if (hasRotatedLastCheck)
                    {
                        foreach (Paul paul in beforeBeforeLastPieceSet.GetAvailablePaules())
                            availablePaules.Remove(paul);
                        hasRotatedLastCheck = false;
                    }


                    foreach (Paul paul in availablePaules)
                    {
                        if (paul.NumberOfLinksCoord > 2)
                            continue;
                        else
                        {
                            paul.Coords = CoordsSetter.CreateNextCoord(lastPieceSet.Coords);

                            beforeBeforeLastPieceSet = beforeLastPieceSet;
                            beforeLastPieceSet = lastPieceSet;
                            lastPieceSet = paul;

                            break;
                        }
                    }
                }
            }
        }

        private void PrintMap()
        {
            int nbCol = (int)Math.Sqrt(pauls.Count);
            int middle = nbCol / 2;
            string[,] map = new string[nbCol, nbCol];

            foreach (Paul paul in pauls.Values)
            {
                string toPrint = "#";
                if (paul.Id is 1 or 2 or 3)
                    toPrint = paul.Id.ToString();

                //int newXFlipped = paul.X + ((middle - paul.X) * 2);
                //paul.Coords!.X = newXFlipped;
                map[paul.Y, paul.X] = toPrint;
            }

            Paul paul2026 = pauls[2026];
        }
    }
}
