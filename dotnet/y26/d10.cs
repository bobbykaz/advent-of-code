using Grids;

namespace y26 {
    public class D10 : AoCDay {

        public D10() : base(26, 10) {
            _DebugPrinting = true;
            _UseSample = false;
        }

        private record PosHistory(Pos Current, List<Pos> Previous);
        
        private List<Pos> bfsToShelter(Grid<char> g, Cell<char> start) {
            var seen = new HashSet<string>();
            var queue =  new Queue<PosHistory>();
            var init = g.CardinalNeighbors(start.R,  start.C).Where(cell => cell.V == '.' || cell.V == 'S').ToList();
            foreach (var cell in init) {
                var pos = cell.GetPos();
                seen.Add(pos.Key);
                var ph = new PosHistory(pos, new List<Pos> { pos });
                //PrintLn($"      Enqueuing: {ph}");
                queue.Enqueue(ph);
            }

            while (queue.Any()) {
                var next = queue.Dequeue();
                var (nextPos, pathToNextPos) = next;
                if (g.G[nextPos.R][nextPos.C] == 'S') {
                    return pathToNextPos;
                }
                
                var neighbors = g.CardinalNeighbors(nextPos.R,  nextPos.C).Where(cell => cell.V == '.' || cell.V == 'S').ToList();
                foreach (var neighbor in neighbors) {
                    var neighPos = neighbor.GetPos();
                    if (!seen.Contains(neighPos.Key)) {
                        seen.Add(neighPos.Key);
                        var hist = pathToNextPos.ToList();
                        hist.Add(neighPos);
                        var nextQ = new PosHistory(neighPos, hist);
                        //PrintLn($"      Enqueuing: {nextQ}");
                        queue.Enqueue(nextQ);
                    }
                }
            }

            return [];
        }

        public Grid<int> BuildCostGrid(Grid<char> grid) {
            var costs = new Grid<int>(grid.Width, grid.Height, int.MaxValue);
            var vm = new VisitedMap();
            var queue = new Queue<Cell<int>>();
            foreach (var c in grid.AllCells()) {
                if (c.V == 'S') {
                    costs.G[c.R][c.C] = 0;
                    vm.Visit(c);
                    queue.Enqueue(new Cell<int>(c.R, c.C, 0));
                } 
            }

            while (queue.Any()) {
                var next = queue.Dequeue();
                var neighbors = grid.CardinalNeighbors(next.R,  next.C).Where(cell => cell.V != '#').ToList();
                foreach (var neighbor in neighbors) {
                    if (!vm.WasVisited(neighbor.R, neighbor.C)) {
                        costs.G[neighbor.R][neighbor.C] = next.V + 1;
                        vm.Visit(neighbor);
                        queue.Enqueue(new Cell<int>(neighbor.R, neighbor.C, next.V + 1));
                    }
                }
            }
            
            return costs;
        }
        
        private long SolveBlock(Grid<char> grid) {
            var robots = new List<Cell<char>>();
            var costs = BuildCostGrid(grid);
            foreach (var c in grid.AllCells()) {
                if(c.V == '@')
                    robots.Add(c);
            }
            
            long total = 0L;

            foreach (var robot in robots) {
                var pathToPos = bfsToShelter(grid, robot);
                PrintLn($"    Robot: {robot.GetPos()} moves in {pathToPos.Count}");
                PrintLn($"     Cost Grid: {costs.G[robot.R][robot.C]}");
                total += pathToPos.Count;
            }
            

            return total;
        }

        private record Robot(Pos CurrentPos, Pos SafeLocation);
        
        private record State(List<Robot> Robots, string DirHistory) {
            public string Key { get {
                var posStrs = this.Robots.Select(r => r.CurrentPos.Key).Order().ToList();
                return string.Join("|", posStrs);
            } }

            public bool IsSolved() {
                foreach (var r in Robots) {
                    if (r.CurrentPos != r.SafeLocation)
                        return false;
                }
                return true;
            }

            public int MaxCost(Grid<int> costs) {
                var max = 0;
                foreach (var r in Robots) {
                    var nc = costs.G[r.CurrentPos.R][r.CurrentPos.C];
                    if(nc > max)
                        max = nc;
                }
                return max;
            }

            public State Move(Grid<char> g, string dir) {
                var newRobots = this.Robots.Select(r => {
                    var cur = r.CurrentPos;
                    var newPosCell = g.GetNeighbor(cur.R, cur.C, dir);
                    if(newPosCell == null) throw new Exception("uh oh, expected cell is null");
                    if (newPosCell.Value.V == '.' || newPosCell.Value.V == 'S') {
                        var newPos = new Pos(newPosCell.Value.R, newPosCell.Value.C);
                        return new Robot(newPos, r.SafeLocation);
                    }

                    return r;
                }).ToList();
                
                var newDirHistory = this.DirHistory + dir;
                
                return new State(newRobots, newDirHistory);
            }
        }
        private State InitState(Grid<char> grid) {
            var robCells = new List<Cell<char>>();
            foreach (var c in grid.AllCells()) {
                if (c.V == '@') {
                    robCells.Add(c);
                    grid.G[c.R][c.C] = '.';
                } 
            }

            List<Robot> robots = [];
            foreach (var robot in robCells) {
                var pathToPos = bfsToShelter(grid, robot);
                var shelter = pathToPos.Last();
                var r = new Robot(robot.GetPos(), shelter);
                robots.Add(r);
            }

            return new State(robots, "");
        }
        
        private long SolveBroadcastBlock(Grid<char> grid) {
            var state = InitState(grid);
            var costs = BuildCostGrid(grid);
            //costs.Print(",");
            
            var seenStates = new Dictionary<String, State>();
            seenStates[state.Key] = state;
            
            var queue = new PriorityQueue<State, int>();
            queue.Enqueue(state, state.MaxCost(costs));
            
            var AllDirs = new List<string> {"U", "D", "L", "R"};
            var count = 0L;
            State? best = null;
            while (queue.Count > 0) {
                var cs =  queue.Dequeue();
                if(count % 1000000 == 0)
                    PrintLn($"    iter {count};  {cs.DirHistory.Length};  {cs.DirHistory}");
                if (best != null && (cs.DirHistory.Length + cs.MaxCost(costs)) > best.DirHistory.Length) {
                    // skip
                }
                else {
                    count++;
                    if (cs.IsSolved()) {
                        PrintLn($"  Solution:: {cs.DirHistory.Length}; count: {count}; {cs.DirHistory}");
                        if (best != null) {
                            if(cs.DirHistory.Length < best.DirHistory.Length)
                                best = cs;
                        } else {
                            best = cs;
                        }
                    }
                    else {
                        foreach (var dir in AllDirs) {
                            var ns = cs.Move(grid, dir);
                            if (seenStates.ContainsKey(ns.Key)) {
                                var prevSeenState = seenStates[ns.Key];
                                if (ns.DirHistory.Length < prevSeenState.DirHistory.Length) {
                                    // robots got to the same place, but in fewer moves
                                    seenStates[ns.Key] = ns;
                                    queue.Enqueue(ns, ns.DirHistory.Length + ns.MaxCost(costs));
                                }
                            }
                            else {
                                seenStates[ns.Key] = ns;
                                queue.Enqueue(ns, ns.DirHistory.Length + ns.MaxCost(costs));
                            }
                        }
                    }
                }
            }
            if(best == null) throw new Exception("uh oh, best is null");
            PrintLn($" Best: {best.DirHistory.Length}; count: {count}; {best.DirHistory} ; ");
            return best.DirHistory.Length;
        }
        

        public override string P1() {
            var lines = InputAsLines();
            var groups = Utilties.GroupInputAsBlocks(lines);
            int count = 1;
            long total = 1L;
            foreach (var block in groups) {
                PrintLn($"Block {count}:");
                var g = Utilties.RectangularCharGridFromLines(block);
                var bt = SolveBlock(g);
                PrintLn($"  Block total: {bt}:");
                total *= bt;
                count++;
            }
            
            //Block 1: 30: 24,229,667; RDDRDRUULRDRRRDDDDLLDDDDRRRRRR
            //              2,795,211;
            return $"total= {total}";
        }

        public override string P2() {
            _DebugPrinting = true;
            var lines = InputAsLines();
            var groups = Utilties.GroupInputAsBlocks(lines);
            int count = 1;
            long total = 1L;
            foreach (var block in groups) {
                PrintLn($"Block {count}:");
                var g = Utilties.RectangularCharGridFromLines(block);
                var bt = SolveBroadcastBlock(g);
                PrintLn($"  Block total: {bt}:");
                total *= bt;
                count++;
            }

            return $"total= {total}";
        }
    }
}