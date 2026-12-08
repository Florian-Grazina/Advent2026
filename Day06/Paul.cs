using Common;

namespace Day06
{
    internal class Paul
    {
        public int Id { get; set; }
        public Dictionary<int, Paul> LinkedPauls = [];
        public int NumberOfLinks => LinkedPauls.Count;

        public int NumberOfLinksCoord => LinkedPauls.Count(p => p.Value.Coords == null);

        public IEnumerable<Paul> GetAvailablePaules() => LinkedPauls.Where(p => p.Value.Coords == null).Select(p => p.Value);

        public Coords? Coords { get; set; }

        public int X => Coords?.X ?? 0;
        public int Y => Coords?.Y ?? 0;

        public Paul(int id)
        {
            Id = id;
        }

        public void Link(HashSet<Paul> pauls)
        {
            foreach(Paul paul in pauls)
            {
                if (paul == this)
                    continue;

                LinkedPauls.Add(paul.Id, paul);
                paul.Link(this);
            }
        }

        public void Link(Paul paul)
        {
            LinkedPauls.Add(paul.Id, paul);
        }

        internal void Unlink(IEnumerable<int> idToRemove)
        {
            foreach (int id in idToRemove)
                LinkedPauls.Remove(id);
        }
    }
}
