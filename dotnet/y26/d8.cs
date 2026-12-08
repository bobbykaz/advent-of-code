using Range = RangeUtils.Range;

namespace y26 {
    public class D8 : AoCDay {

        public D8() : base(26, 8) {
            _DebugPrinting = true;
            _UseSample = false;
        }

        public override string P1() {
            var lines = InputAsLines();
            var seed = lines[0].Split(": ")[1];
            var start = int.Parse(lines[1].Split(": ")[1]);
            var length = int.Parse(lines[2].Split(": ")[1]);
            var pass = $" {seed}"; // pad for 1-indexing-easiness
            for (int n = 1; pass.Length < start + length + 2; n++) {
                var addl = pass.Substring(n, n);
                pass += string.Join("",addl.Reverse());
            }
            var answer = pass.Substring(start, length);
            return $"answer= {answer}";
        }


        private record IndexRangeSource(Range Indicies, Range ReverseSourceIndices);

        private char findLetter(List<IndexRangeSource> map, long startIndex, string pass) {
            long currentIndex = startIndex;
            int irsi = map.Count - 1;
            while (currentIndex >= pass.Length) {
                var targetIrs = map[irsi];
                while (!targetIrs.Indicies.ContainsPoint(currentIndex)) {
                    irsi--;
                    targetIrs = map[irsi];
                }

                var deltaOfIndexFromRangeStart = targetIrs.Indicies.PointIndexInRange(currentIndex);
                var nextIndex = targetIrs.ReverseSourceIndices.ValueAtReverseIndex(deltaOfIndexFromRangeStart);
                currentIndex = nextIndex;
            }
            
            return pass[(int)currentIndex];
        }
        
        public override string P2() {
            var lines = InputAsLines();
            var seed = lines[0].Split(": ")[1];
            var start = long.Parse(lines[1].Split(": ")[1]);
            var length = long.Parse(lines[2].Split(": ")[1]);
            start += 100000000000000L;
            //        59558936745450;
            
            // each round, the string grows by  1, 2, 3, 4, 5
            // round 0 - indices are 1 - 8
            // 1 - index 9 comes from 1
            // 2 - index 10, 11 from 2,3 (reversed)
            // 3 - index 12,13,14, from 4,5,6 (reversed)
            var pass = $" {seed}"; // pad for 1-indexing-easiness
            long count = pass.Length;
            long n = 1;
            List<IndexRangeSource> map = [];
            long rounds = 1;
            while (count < start + length + 2) {
                
                var nextIndexRange = new Range(count, count + n - 1);
                var sourceIndexRange = new Range(n, n + n - 1);
                var newSir = new IndexRangeSource(nextIndexRange, sourceIndexRange);
                map.Add(newSir);

                if (rounds % 100000 == 0) {
                    PrintLn($"Count (length of pass) {count}; N {n}; round {rounds}");
                    PrintLn($"  Added {newSir}");
                }
                
                count += n;
                n++;
                rounds++;
            }
            PrintLn($"Count (length of pass) {count}; N {n}; round {rounds}");
            var answer = "";
            for (var x = start; x < start + length; x++) {
                var letter = findLetter(map, x, pass);
                answer += letter;
                PrintLn($"index: {x} = {letter}");
            }
            
            return $"answer= {answer}";
        }
    }
}