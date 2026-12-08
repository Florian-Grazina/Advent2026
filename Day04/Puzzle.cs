using Common;

namespace Day04
{
    public class Puzzle : DayPuzzle
    {
        public override object SolvePart1()
        {
            int result = 0;
            //foreach (string line in _input)
            //{
            //    int letterToAdd = 14 - line.Length;
            //    string barcode = line + new string('?', letterToAdd);

            //    result += GetMinimumInstruction(barcode, line.Length);
            //}
            return result;
        }

        public override object SolvePart2()
        {
            string line = string.Empty;
            foreach (string l in _input)
                line += l;

            string barcode = line + new string('?', 10000);

            int result = GetMinimumInstruction(barcode, line.Length);

            return result;
        }

        private int GetMinimumInstruction(string barcode, int barcodeOriginalSize)
        {
            bool match = false;
            int chunkSize = 0;

            while (!match)
            {
                chunkSize++;

                // creation of the sub chunks
                List<string> subChunks = [];
                for (int i = 0; i < barcodeOriginalSize; i += chunkSize)
                {
                    string subChuckToTest = barcode.Substring(i, chunkSize);
                    subChunks.Add(subChuckToTest);
                }

                // test chunks
                match = ChunksMatches(subChunks);
            }
            return chunkSize;
        }

        private bool ChunksMatches(List<string> subChunks)
        {
            int iteration = subChunks[0].Length;

            for(int i = 0; i < iteration; i++)
            {
                char firstLetter = 'x';
                foreach(string subChunk in subChunks)
                {
                    if (subChunk[i] != firstLetter)
                    {
                        if (subChunk[i] == '?')
                            continue;

                        if (firstLetter == 'x')
                        {
                            firstLetter = subChunk[i];
                            continue;
                        }

                        return false;
                    }
                }
            }

            return true;
        }
    }
}
