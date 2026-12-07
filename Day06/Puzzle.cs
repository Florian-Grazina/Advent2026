using Common;

namespace Day06
{
    public class Puzzle : DayPuzzle
    {
        private Dictionary<int, Paul> pauls = [];

        public override long SolvePart1()
        {
            CreateDico();

            Print();

            while (pauls.Count > 1)
            {
                Shrink();
                Print();
            }

            return pauls.First().Key;
        }

        public override long SolvePart2()
        {
            CreateDico();

            SetCoordsToPauls();

            return 0;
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

        private void Print()
        {
            var ok = pauls.Values.OrderBy(x => x.NumberOfLinks).GroupBy(x => x.NumberOfLinks);

            foreach (var o in ok)
                Console.WriteLine($"{o.Key} links : " + o.Count());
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
            Coords startingCoords = new(0, 0);

            Paul firstCorner = pauls.First(p => p.Value.NumberOfLinks == 2).Value;
            firstCorner.Coords = startingCoords;

            Paul lastPieceSet = firstCorner.LinkedPauls.Values.First();
            lastPieceSet.Coords = CoordsSetter.CreateNextCoord(firstCorner.Coords);

            while (pauls.Any(p => p.Value.NumberOfLinksCoord > 0))
            {
                IEnumerable<Paul> availablePaules = lastPieceSet.GetAvailablePaules();

                if (availablePaules.Count() == 1)
                {
                    CoordsSetter.Rotate();
                    Paul availablePaul = availablePaules.First();
                    availablePaul.Coords = CoordsSetter.CreateNextCoord(lastPieceSet.Coords);
                    lastPieceSet = availablePaul;
                }
                else
                {
                    foreach(Paul paul in availablePaules)
                    {
                        if (paul.NumberOfLinksCoord > 2)
                            continue;
                        else
                        {
                            paul.Coords = CoordsSetter.CreateNextCoord(lastPieceSet.Coords);
                            lastPieceSet = paul;
                            break;
                        }
                    }
                }
            }
        }
    }
}
