namespace y26 {
    public class D6: AoCDay {

        public D6(): base(26, 6) {
            _DebugPrinting = true;
        }

        private class LN(long n) {
            public long Id { get; set; } = n;
            public HashSet<long> Neighbors = [];

            public bool NoConnections() {
                return Neighbors.Count == 0;
            }
            
            public bool IsCorner() {
                return Neighbors.Count == 2; 
            }
            
            public bool IsNonCornerEdge() {
                return Neighbors.Count == 3; 
            }

            public bool IsEdge() {
                return IsNonCornerEdge() || IsCorner();
            }
        }

        private Dictionary<long, LN> SeenMap = [];
        
        private void parse(string line) {
            var pts = line.Split(',');
            var pair = pts[0];
            var pairPts = pair.Split('-');
            var first = long.Parse(pairPts[0]);
            if (!SeenMap.ContainsKey(first)) {
                SeenMap[first] = new LN(first);
            }
            var second = long.Parse(pairPts[1]);
            if (!SeenMap.ContainsKey(second)) {
                SeenMap[second] = new LN(second);
            }
            
            AddLink(first, second);

            for (var i = 1; i < pts.Length; i++) {
                var next = long.Parse(pts[i]);
                if (!SeenMap.ContainsKey(next)) {
                    SeenMap[next] = new LN(next);
                }
                AddLink(first, next);
            }
        }

        public void AddLink(long first, long second) {
            var firstLN = SeenMap[first];
            var secondLN = SeenMap[second];
            
            firstLN.Neighbors.Add(secondLN.Id);
            secondLN.Neighbors.Add(firstLN.Id);
        }
        
        private void removeNode(LN node, Dictionary<long, LN> map) {
            foreach (var id in node.Neighbors) {
                var other = map[id];
                other.Neighbors.Remove(node.Id);
                PrintLn($"  Removing {id} from {other.Id} (remaining: {string.Join(",", other.Neighbors)})");
            }
            map.Remove(node.Id);
        }
        
        public override string P1()
        {
            var lines = InputAsLines();
            SeenMap = [];
            foreach (var line in lines) {
                parse(line);
            }

            PrintLn($"Parsing done; {SeenMap.Count} nodes");

            int shellsRm = 0;
            while (SeenMap.Count != 1) {
                var edges = SeenMap.Values.Where(n => n.IsEdge()).Select(n => n.Id).ToList();
                PrintLn($"{edges.Count} nodes to be removed from shell {shellsRm}");
                foreach (var toRemove in edges) {
                    var edge = SeenMap[toRemove];
                    PrintLn($"{edge.Id} removal; neighbors: {string.Join(",", edge.Neighbors)}");
                    removeNode(edge, SeenMap);
                }
                PrintLn($"{edges.Count()} nodes removed from shell {shellsRm}");
                shellsRm++;
            }
            
            var ln = SeenMap.First().Value.Id;
            return $"result {ln}";
        }
        
        public override string P2()
        {
            var lines = InputAsLines();
            SeenMap = [];
            var sum = 0;
            return $"result {sum}";
        }

    }
}