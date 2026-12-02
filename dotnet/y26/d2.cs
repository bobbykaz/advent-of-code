namespace y26 {
    public class D2: AoCDay {

        public D2(): base(26, 2) {
            _DebugPrinting = true;
        }

        private List<char> track = "roygbv".ToCharArray().ToList();
        private (int, long) nextPtr(int cur, char c) {
            var d = 1L;
            cur++;
            cur %= 6;
            while (track[cur] != c) {
                cur++;
                cur %= 6;
                d++;
            }

            return (cur, d);
        }
        
        public override string P1()
        {
            var lines = InputAsLines();
            var prog = lines[0].ToCharArray().ToList();
            var ptr = 0;
            var dist = 0L;
            foreach (var c in prog) {
                var next = nextPtr(ptr, c);
                ptr = next.Item1;
                dist += next.Item2;
            }
            return $"result {dist}";
        }
        
        public override string P2()
        {
            var lines = InputAsLines();
            var prog = lines[0].ToCharArray().ToList();
            // longest path is to go to same letter as much as possible which is always 6.
            // then, target the letters just before the one you're on (reverse roygbv).
            // each time you switch letters, you lose 1 distance, so starting on R and ending on v you'll lose 5.
            // my input had no G, which doesn't affect this count (you travel through g from b->y), but if you're 
            // missing v or later letters it would affect this.
            var rS = prog.Count(c => c == 'r');
            var oS = prog.Count(c => c == 'o');
            var yS = prog.Count(c => c == 'y');
            var gS = prog.Count(c => c == 'g');
            var bS = prog.Count(c => c == 'b');
            var vS = prog.Count(c => c == 'v');
            var result = rS * 6 + oS * 6 + yS * 6 + bS * 6 + vS * 6 - 5;
            return $"result {result}";
        }

    }
}