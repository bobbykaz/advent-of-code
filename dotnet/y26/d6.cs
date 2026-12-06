using Grids;
using Vec;

namespace y26 {
    public class D6: AoCDay {

        public D6(): base(26, 6) {
            _DebugPrinting = true;
            _UseSample = false;
        }

        private record LN(long Id) {
            public int X { get; set; } = -1;
            public int Y { get; set; } = -1;
            public HashSet<long> Neighbors = [];
            
            public bool IsCorner() {
                return Neighbors.Count == 2; 
            }

            public bool CoordsUnknown {
                get { return X == -1 && Y == -1; }
            }

            public void SetCoords(long x, long y) {
                X = (int)x;
                Y = (int)y;
            }
            
            public bool IsNonCornerEdge() {
                return Neighbors.Count == 3; 
            }

            public bool IsEdge() {
                return IsNonCornerEdge() || IsCorner();
            }

            public override string ToString() {
                return $"[{Id}; ({string.Join(", ", Neighbors)})]";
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
                //PrintLn($"  Removing {id} from {other.Id} (remaining: {string.Join(",", other.Neighbors)})");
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
                //PrintLn($"{edges.Count} nodes to be removed from shell {shellsRm}");
                foreach (var toRemove in edges) {
                    var edge = SeenMap[toRemove];
                    //PrintLn($"{edge.Id} removal; neighbors: {string.Join(",", edge.Neighbors)}");
                    removeNode(edge, SeenMap);
                }
                PrintLn($"{edges.Count()} nodes removed from shell {shellsRm}");
                shellsRm++;
            }
            
            var ln = SeenMap.First().Value.Id;
            return $"result {ln}";
        }

        private long bfsDist(long from, long to) {
            var seen = new HashSet<long>();
            var queue = new Queue<(LN, long)>();
            var start = SeenMap[from];
            seen.Add(from);
            queue.Enqueue((start, 0));
            
            while (queue.Any()) {
                var (next, currDist) = queue.Dequeue();
                if(next.Id == to) 
                    return currDist;
                
                foreach (var id in next.Neighbors) {
                    if (!seen.Contains(id)) {
                        seen.Add(id);
                        queue.Enqueue((SeenMap[id], currDist+1));
                    }
                }
            }
            throw new Exception("not found");
        }
        
        private void setFirstRowCoords() {
            var corners = SeenMap.Values.Where(n => n.IsCorner()).ToList();
            var c1 = corners[0];
            var c2 = corners[1];
            var c3 = corners[2];
            var c4 = corners[3];
            var d2 = bfsDist(c1.Id,c2.Id);
            var d3 = bfsDist(c1.Id,c3.Id); 
            var d4 = bfsDist(c1.Id,c4.Id);
            var min = Math.Min(Math.Min(d2, d3), d4);
            
            PrintLn($"({string.Join(",",corners.Select(c => c.Id))})|{d2}|{d3}|{d4}");
            var dPairs = new List<(LN, long)> { (c2,d2), (c3,d3), (c4,d4) };
            var nonDiagPairs = dPairs.Where(t => t.Item2 == min).ToList();
            PrintLn($"{string.Join("...", nonDiagPairs.Select(t => t.Item1))}");

            var target = nonDiagPairs.First().Item1;
            var distToCorner = min;
            var (cX, cY) = (0,0);
            var current = c1;
            current.SetCoords(cX,cY);

            while(target.Id != current.Id) {
                distToCorner--;
                var found = false;
                foreach(var nId in current.Neighbors) {
                    var next = SeenMap[nId];
                    if(next.IsEdge() && next.CoordsUnknown) {
                        var nextDist = bfsDist(nId, target.Id);
                        if(nextDist == distToCorner) {
                            found = true;
                            current = next;
                            break;
                        }
                    }
                }
                if(!found){
                    throw new Exception("uh oh");
                }

                cX++;
                current.SetCoords(cX, cY);
            }

            PrintLn($"Final {cX}, {cY}");
        }

        private void fillInCoords() {
            var thisRun = SeenMap.Values.Where(n => !n.CoordsUnknown).ToList();
            var nextRun = new List<LN>();
            bool keepGoing = true;
            int runs = 0;
            while (keepGoing) {
                nextRun = [];

                foreach (var node in thisRun) {
                    var unknownNeighbors = node.Neighbors.Select(n => SeenMap[n])
                        .Where(n => n.CoordsUnknown).ToList();

                    if (!unknownNeighbors.Any()) {
                        PrintLn($"No remaining neighbors from {node} @ {node.X},{node.Y}");
                    } else if (unknownNeighbors.Count != 1) {
                        PrintLn($"More than one neighbor? {node} @ {node.X},{node.Y}; values {string.Join(",",unknownNeighbors)}");
                    }
                    else {
                        var unk = unknownNeighbors.First();
                        unk.SetCoords(node.X,node.Y+1);
                        nextRun.Add(unk);
                    }
                }

                runs++;
                thisRun = nextRun;
                keepGoing = thisRun.Any();
                PrintLn($"run: {runs} - keep goings? {keepGoing}");
            }
            // grab all items with set coords - its the first row
            // each item should have exactly 1 unset neighbor - its the same coord, with +1 Y)
            // iterate a row at a time, filling in the coords and those filled in items become the next row.
        }

        private bool check(Vec2 v1, Vec2 v2, Vec2 v3, Grid<long> g) {
            var c1 = GetCellWithId(1, g);
            var c2 = GetCellWithId(2, g);
            var c3 = GetCellWithId(3, g);
            var dx = v1.X - c1.R;
            var dy = v1.Y - c1.C;
            PrintLn($"Cell1 {c1} - {v1} = ({dx}, {dy})");
            
            var (adj2x,adj2y) = (c2.R + dx, c2.C + dy);
            var (adj3x,adj3y) = (c3.R + dx, c3.C + dy);

            if (adj2x == v2.X && adj2y == v2.Y && adj3x == v3.X && adj3y == v3.Y) {
                var final = GetCellWithId(2026, g);
                var (tx, ty) = (final.R + dx, final.C + dy);
                PrintLn($"Found it! {final} + {dx}, {dy} = {tx}, {ty}");
                return true;
            }
            return false;
        }

        private Cell<long> GetCellWithId(long id, Grid<long> grid) {
            Cell<long>? cell = null;
            grid.ForEachRowCol((r, c, v) => {
                if (v == id) {
                    var result = grid.GetCellIfValid(r, c);
                    if (result.HasValue) {
                        cell = result.Value;
                    }
                }
            });
            return cell.Value;
        }
        
        public override string P2() {
            var targetId = 2026;
            var v1 = new Vec2(47,30);
            var v2 = new Vec2(29,59);
            var v3 = new Vec2(56,35);
            
            if (_UseSample) {
                targetId = 7;
                v1 = new Vec2(11,20);
                v2 = new Vec2(10,22);
                v3 = new Vec2(12,20);
            }
            
            var lines = InputAsLines();
            SeenMap = [];
            foreach (var line in lines) {
                parse(line);
            }
            PrintLn($"Parsing done; {SeenMap.Count} nodes");

            
            setFirstRowCoords();
            fillInCoords();
            
            // 40x40 square
            var g = Utilties.NGridLong(41, 41, -1);
            foreach (var n in SeenMap.Values) {
                g.G[n.X][n.Y] = n.Id;
            }

            check(v1, v2, v3, g);
            g = GridUtilities.RotateGrid90Deg(g, -1);
            check(v1, v2, v3, g);
            g = GridUtilities.RotateGrid90Deg(g, -1);
            check(v1, v2, v3, g);
            g = GridUtilities.RotateGrid90Deg(g, -1);
            check(v1, v2, v3, g);
            g = GridUtilities.MirrorGridOverRows(g, -1);
            check(v1, v2, v3, g);
            g = GridUtilities.RotateGrid90Deg(g, -1);
            check(v1, v2, v3, g);
            g = GridUtilities.RotateGrid90Deg(g, -1);
            check(v1, v2, v3, g);
            g = GridUtilities.RotateGrid90Deg(g, -1);
            check(v1, v2, v3, g);
            
            return $"uh oh, didnt find it";
        }
        
         private void failedTriangulation() {
            var targetId = 2026;
            var v1 = new Vec2(47,30);
            var v2 = new Vec2(29,59);
            var v3 = new Vec2(56,35);
            
            if (_UseSample) {
                targetId = 7;
                v1 = new Vec2(11,20);
                v2 = new Vec2(10,22);
                v3 = new Vec2(12,20);
            }
            // doesnt account for orientation i think?
            var n1 = SeenMap[1];
            n1.SetCoords(v1.X,v1.Y);
            
            var n2 = SeenMap[2];
            n2.SetCoords(v2.X,v2.Y);
            
            var n3 = SeenMap[3];
            n3.SetCoords(v3.X,v3.Y);

            var check1_b = bfsDist(1, 2);
            var check1_m = v1.ManhattanDistance(v2);
            
            PrintLn($"{check1_b}|{check1_m}");
            
            check1_b = bfsDist(2, 3);
            check1_m = v2.ManhattanDistance(v3);
            
            PrintLn($"{check1_b}|{check1_m}");
            
            check1_b = bfsDist(1, 3);
            check1_m = v1.ManhattanDistance(v3);
            
            PrintLn($"{check1_b}|{check1_m}");
            
            var target = SeenMap[targetId];
            var d1 = bfsDist(target.Id, 1);
            var d2 = bfsDist(target.Id, 2);
            var d3 = bfsDist(target.Id, 3);
            // |tx - 47| + |ty - 30| = d1
            // |tx - 29| + |ty - 59| = d2
            // |tx - 56| + |ty - 35| = d3
            
            //Or just triangulate?
            
            PrintLn($"D1 {d1}  D2 {d2}  D3 {d3}");
            for (long x = -1000L; x < 100L; x++) {
                for (long y = -1000L; y < 1000L; y++) {
                    var pt =  new Vec2(x, y);
                    var thisD1 = pt.ManhattanDistance(v1);
                    var thisD2 = pt.ManhattanDistance(v2);
                    var thisD3 = pt.ManhattanDistance(v3);
                    if (thisD1 == d1 && thisD2 == d2 && thisD3 == d3) {
                        PrintLn($"Found {pt}");
                    }
                }
            }
            
            //12 answers, nope
        }

    }
}