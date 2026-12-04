namespace y26 {
    public class D4: AoCDay {

        public D4(): base(26, 4) {
            _DebugPrinting = true;
        }
        
        public override string P1()
        {
            var lines = InputAsLines().Select( l => l.ToCharArray().ToList()).ToList();
            PrintLn($"Total: {lines.Count}");
            PrintLn($"AllWild: {lines.Where(allWild).Count()}");
            PrintLn($"OneChar: {lines.Where(oneChar).Count()}");
            
            var result = 0L;
            foreach (var l in lines) {
                result += solve(l);
            }
            return $"result {result}";
        }

        private bool allWild(List<char> line) {
            return line.All(c => c == '?');
        }

        private bool oneChar(List<char> line) {
            var onlyChars = line.Where(c => c != '?').ToList();
            return onlyChars.Count > 0 && onlyChars.All(c => c == onlyChars.First());
        }

        private bool hasWild(List<char> line) {
            return line.Any(c => c == '?');
        }

        private int uniqCharsCount(List<char> line) {
            var set = new Dictionary<char, int>();
            foreach (var c in line) {
                set[c] = 1;
            }

            return set.Keys.Count;
        }
        
        private List<char> uniqChars(List<char> line) {
            var set = new Dictionary<char, int>();
            foreach (var c in line.Where(c => c != '?')) {
                set[c] = 1;
            }

            return set.Keys.ToList();
        }
        
        private int solve(List<char> line) {
            if (allWild(line))
                return 1;
            if (oneChar(line))
                return 1;
            
            return allPermutations(line);
        }

        private int allPermutations(List<char> line) {
            PrintLn($"Trying {string.Join("", line)}");
            var allChars = uniqChars(line);
            PrintLn($"uniq {string.Join(",", allChars)}");
            var toTry = new Queue<List<char>>();
            toTry.Enqueue(line);
            bool anyUpdate = true;
            while (anyUpdate) {
                anyUpdate = false;
                var nextQueue = new Queue<List<char>>();
                while (toTry.Any()) {
                    var next = toTry.Dequeue();
                    if (hasWild(next)) {
                        PrintLn($"has wild {string.Join(",", next)}");
                        anyUpdate = true;
                        var firstWildPos = next.FindIndex(c => c == '?');
                        foreach (var c in allChars) {
                            var dupe = next.ToList();
                            dupe[firstWildPos] = c;
                            PrintLn($"adding {string.Join(",", dupe)}");
                            nextQueue.Enqueue(dupe);
                        }
                    } else {
                        PrintLn($"does not have wild {string.Join(",", next)}");
                        nextQueue.Enqueue(next);
                    }
                }
                PrintLn($"New Round: size {nextQueue.Count}");
                toTry = nextQueue;
            }

            PrintLn($"Permutations found: {toTry.Count}");
            int min = line.Count;
            foreach (var permuation in toTry) {
                var shortest = findMinPatternLenth(permuation);
                if (shortest < min) {
                    min = shortest;
                }
            }
            
            return min;
        }

        private int findMinPatternLenth(List<char> lineNoWilds) {
            for (int l = 1; l < lineNoWilds.Count; l++) {
                var pattern = lineNoWilds.Take(l).ToList();
                bool found = true;
                for (int i = 0; i < lineNoWilds.Count; i++) {
                    if (pattern[i % pattern.Count] != lineNoWilds[i]) {
                        found = false;
                        break;
                    }
                }

                if (found) {
                    return l;
                }
            }

            return lineNoWilds.Count;
        }
        
        public override string P2()
        {
            var lines = InputAsLines();
            var result = 1;
            return $"result {result}";
        }

    }
}