using Grids;

namespace y26 {
    public class D9 : AoCDay {

        public D9() : base(26, 9) {
            _DebugPrinting = true;
            _UseSample = false;
        }

        private class Board(Grid<char> grid, bool print = false) {
            public Grid<char> G = grid;
            private bool _print = print;

            public void Deduce() {
                bool anyUpdates = true;
                while (anyUpdates) {
                    anyUpdates = deduceStep();
                }
            }

            public long Measure() {
                long total = 0L;
                G.ForEachRowCol((r, c, v) => {
                    long rL = r;
                    long cL = c;
                    var mult = 1L + rL + 1000L * cL;
                    var num = v switch {
                        '|' => 2L,  // | takes 2 microseconds to print.
                        '-' => 3L,  // - takes 3 microseconds to print.
                        'F' => 5L,  // F takes 5 microseconds to print.
                        '7' => 7L,  // 7 takes 7 microseconds to print.
                        'L' => 11L, // L takes 11 microseconds to print.
                        'J' => 13L, // J takes 13 microseconds to print.
                        _ => 0L
                    };
                    total += num * mult;
                });
                return total;
            }
            
            private bool deduceStep() {
                bool anyUpdates = false;
                G.ForEachRowCol((r, c, v) => {
                    if (v == '.') {
                        var cellDeducedNoDmg = deduceCell(r, c, includeDamaged:false);
                        if (cellDeducedNoDmg) {
                            anyUpdates = true;
                        }
                        else {
                            var cellDeduced = deduceCell(r, c, includeDamaged:true);
                            if (cellDeduced) {
                                anyUpdates = true;
                            }
                        }
                    }
                });
            
                return anyUpdates;
            }
            
            private bool pathIsGood(string dir, int row, int col, bool includeDamaged) {
                var n = G.GetNeighbor(row, col, dir);
                if (n == null) 
                    return false;
                var ch = n.Value.V;

                var allowedChars = dir switch {
                    "U" => new List<char> { 'F', '|', '7' },
                    "D" => new List<char> { 'J', '|', 'L' },
                    "L" => new List<char> { 'F', '-', 'L' },
                    "R" => new List<char> { '7', '-', 'J' },
                    _ => throw new ArgumentException("bad dir")
                };
                
                if(includeDamaged)
                    allowedChars.Add('.');
                
                return allowedChars.Contains(ch);
            }

            public Stack<char> deduceOptions(int row, int col, bool includeDamaged, bool print = false) {
                if(print)
                    Console.WriteLine($"  {row},{col}:");
                
                var u = pathIsGood("U", row, col, includeDamaged);
                var d = pathIsGood("D", row, col, includeDamaged);
                var l = pathIsGood("L", row, col, includeDamaged);
                var r = pathIsGood("R", row, col, includeDamaged);
                
                if(print)
                    Console.WriteLine($"    {u},{d},{l},{r}");
                
                var canBeF = r && d;
                var canBeDash = r && l;
                var canBeL = r && u;
                var canBe7 = l && d;
                var canBeJ = l && u;
                var canBePipe = u && d;
                
                if(print)
                    Console.WriteLine($"    F: {canBeF}; Dash: {canBeDash}; L: {canBeL}; 7: {canBe7}; J: {canBeJ}; Pipe: {canBePipe}");
                
                var results = new Stack<char>();
                if(canBeF)
                    results.Push('F');
                if(canBeDash)
                    results.Push('-');
                if(canBeL)
                    results.Push('L');
                if(canBe7)
                    results.Push('7');
                if(canBeJ)
                    results.Push('J');
                if(canBePipe)
                    results.Push('|');
                
                return results;
            }
            
            public bool deduceCell(int row, int col, bool includeDamaged, bool print = false) {
                var possibilities = deduceOptions(row, col, includeDamaged, print);
                if (possibilities.Count == 1) {
                    G.G[row][col] =  possibilities.Pop();
                    return true;
                }

                return false;
            }

            public List<Cell<char>> FindDmgd() {
                return G.AllCells().Where(cell => cell.V == '.').ToList();
            }
            
            public Cell<char> FindNearbyDmgd(Cell<char> last) {
                var openNeighbors = ConnectedNeighbors(last).Where(c => c.V == '.').ToList();
                if (openNeighbors.Any())
                    return openNeighbors.First();
                
                var neighbors = G.CardinalNeighbors(last.R, last.C).Where(c => c.V == '.').ToList();
                if(neighbors.Any())
                    return neighbors.First();


                return G.FirstCell(c => c.V == '.');
            }

            public List<Cell<char>> ConnectedNeighbors(Cell<char> cell) {
                var result = new List<Cell<char>>();
                Cell<char>? a = null;
                Cell<char>? b = null;
                switch(cell.V) {
                    case 'F':
                        a = G.GetNeighbor(cell, "R");
                        b = G.GetNeighbor(cell, "D");
                        break;
                    case 'L':
                        a = G.GetNeighbor(cell, "R");
                        b = G.GetNeighbor(cell, "U");
                        break;
                    case '-':
                        a = G.GetNeighbor(cell, "R");
                        b = G.GetNeighbor(cell, "L");
                        break;
                    case '7':
                        a = G.GetNeighbor(cell, "L");
                        b = G.GetNeighbor(cell, "D");
                        break;
                    case 'J':
                        a = G.GetNeighbor(cell, "U");
                        b = G.GetNeighbor(cell, "L");
                        break;
                    case '|':
                        a = G.GetNeighbor(cell, "U");
                        b = G.GetNeighbor(cell, "D");
                        break; 
                    default:
                        throw new ArgumentException($"Somehow got the wrong value for {cell}");
                }
                
                if(a.HasValue) result.Add(a.Value);
                if(b.HasValue) result.Add(b.Value);
                return result;
            }

            private bool NeighborOK(Cell<char>? n, bool acceptNull, string traces) {
                if(n == null) 
                    return acceptNull;
                
                if(n.Value.V == '#')
                    return acceptNull;
                
                if(n.Value.V == '.')
                    return true;
                
                if(traces.Contains(n.Value.V))
                    return true;
                return false;
            }
            
            public bool NewTraceIsValid(Cell<char> cell) {
                var u = G.GetNeighbor(cell, "U");
                var d = G.GetNeighbor(cell, "D");
                var l = G.GetNeighbor(cell, "L");
                var r = G.GetNeighbor(cell, "R");
                switch (cell.V) {
                    case 'F':
                        return NeighborOK(u, true, "-LJ")
                               && NeighborOK(d, false, "LJ|")
                               && NeighborOK(l, true, "J7|")
                               && NeighborOK(r, false, "J7-");
                    case 'L':
                        return NeighborOK(u, false, "7|F")
                            && NeighborOK(d, true,"7F-")
                            && NeighborOK(l, true, "7J|")
                            && NeighborOK(r, false,"7J-");
                    case '-':
                        return NeighborOK(u, true, "LJ-")
                               && NeighborOK(d, true,"7F-")
                               && NeighborOK(l, false, "-LF")
                               && NeighborOK(r, false,"-7J");
                    case '7':
                        return NeighborOK(u, true, "-JL")
                               && NeighborOK(d, false,"JL|")
                               && NeighborOK(l, false, "LF-")
                               && NeighborOK(r, true,"|FL");
                    case 'J':
                        return NeighborOK(u, false, "|F7")
                               && NeighborOK(d, true,"F7-")
                               && NeighborOK(l, false, "F-L")
                               && NeighborOK(r, true,"FL|");
                    case '|':
                        return NeighborOK(u, false, "|F7")
                               && NeighborOK(d, false,"|LJ")
                               && NeighborOK(l, true, "7|J")
                               && NeighborOK(r, true,"FL|");
                    default:
                        throw new ArgumentException($"Somehow got the wrong value for {cell}");
                }
            }

            public bool AllCellsAreTraces(List<Cell<char>> n) {
                if (n.Any(c => c.V == '.'))
                    return false;
                if (n.Any(c => c.V == '#'))
                    throw new ArgumentException($"Somehow got obstruction in {string.Join(", ", n)}");
                return true;
            }

            public int TracesInLoop(Pos start) {
                var currentMaybe = G.GetCellIfValid(start);
                
                if (currentMaybe == null) return -1;
                var current = currentMaybe.Value;
                
                if(current.V == '.') return 0; // not a loop
                if (current.V == '#')
                    throw new ArgumentException($"somehow got obstruction in {start}");
                
                var queue = new Queue<Cell<char>>();
                queue.Enqueue(current);
                var vm = new VisitedMap();
                vm.Visit(current);
                
                while (queue.Any()) {
                    var next = queue.Dequeue();
                    var neighbors = ConnectedNeighbors(next);
                    if (!AllCellsAreTraces(neighbors)) return 0;
                    foreach (var n in neighbors) {
                        if (!vm.WasVisited(n.GetPos())) {
                            vm.Visit(n);
                            queue.Enqueue(n);
                        }
                    }
                }

                return vm.VisitedCount();
            }

            public bool p2recurs() {
                var allRemaining = FindDmgd().ToList().Count;
                TotalTraceableCells = G.AllCells().Count(c => c.V != '#');
                PrintLn($"Remaining dmged: {allRemaining};");
                PrintLn($"totalTraceableCells: {TotalTraceableCells};");
                var first = G.FirstCell(c => c.V == '.');
                var remainingChoices = deduceOptions(first.R, first.C, true);
                    
                var result = false;
                while (!result && remainingChoices.Any()) {
                    var nextCh = remainingChoices.Pop();
                    G.G[first.R][first.C] = nextCh;
                    result = p2r(1, G.GetCell(first.GetPos()));
                }
                return result;
            }


            private long applies;
            private long rollbacks;
            private int TotalTraceableCells = 0;
            private bool p2r(int appliedTraces, Cell<char> lastApplied) {
                applies++;
                if (appliedTraces % 100 == 0) {
                    PrintLn($"Depth: {appliedTraces}; total applies: {applies}; total rollbacks: {rollbacks}");
                }
                if (appliedTraces == TotalTraceableCells) {
                    PrintLn($"Finished! Final check: depth: {appliedTraces}; loop check: {TracesInLoop(lastApplied.GetPos())}; total traces: {TotalTraceableCells};");
                    return true;
                }
                
                var next = FindNearbyDmgd(lastApplied);
                var options = deduceOptions(next.R, next.C, true);
                var result = false;
                while (options.Any() && !result)
                {
                    G.G[next.R][next.C] = options.Pop();
                    var applied = G.GetCell(next.R, next.C);
                    if (NewTraceIsValid(applied)) {
                        var connectedNeighbors = ConnectedNeighbors(applied);
                        if (AllCellsAreTraces(connectedNeighbors) && connectedNeighbors.Count == 2) {
                            var loopCount = TracesInLoop(applied.GetPos());
                            if (loopCount == TotalTraceableCells) {
                                PrintLn("Finished!");
                                return true;
                            }
                            if (loopCount > 0) {
                                G.G[applied.R][applied.C] = '.';
                                rollbacks++;
                                result = false;
                            }
                            else {
                                result = p2r(appliedTraces + 1, applied);
                            }
                        }
                        else {
                            result = p2r(appliedTraces + 1, applied);
                        }
                    }
                    else {
                        G.G[applied.R][applied.C] = '.';
                        rollbacks++;
                        result = false;
                    }
                }
                
                if(result)
                    return true;
                
                G.G[lastApplied.R][lastApplied.C] = '.';
                rollbacks++;
                return false;
            }

            private void PrintLn(string msg) {
                if (_print) {
                    Console.WriteLine(msg);
                }
            }
        }


        private Board board = new Board(new Grid<char>(1,1,'a'), false);
        public override string P1() {
            var lines = InputAsLines();
            var grid = Utilties.RectangularCharGridFromLines(lines);
            board = new Board(grid);
            board.Deduce();
            var total = board.Measure();
            return $"total= {total}";
        }

        public override string P2() {
            board.p2recurs();
            var total = board.Measure();

            return $"total= {total}";
        }
    }
}