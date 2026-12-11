using System.Security.Claims;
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
                    var mult = 1 + r + 1000 * c;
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
                            //Console.WriteLine($"Deduced (no dmg) at {r}, {c}: {G.G[r][c]} (from {v}) ===========");
                            //G.Print();
                            anyUpdates = true;
                        }
                        else {
                            var cellDeduced = deduceCell(r, c, includeDamaged:true);
                            if (cellDeduced) {
                                //Console.WriteLine($"Deduced (with dmg) at {r}, {c}: {G.G[r][c]} (from {v}) ===========");
                                //G.Print();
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

            public Decision? MakeNextDecision(Cell<char> cell, Stack<char> options) {
                if (options.Count == 0) {
                    return null;
                }

                var next = options.Pop();
                var newCell = new Cell<char>(cell.R, cell.C, next);
                return new Decision(newCell, options);
            }
            
            public Decision? MakeNextDecision(Decision current) {
                return MakeNextDecision(current.Choice, current.RemainingChoices);
            }

            public bool GridFull() {
                return G.AllCells().Count(cell => cell.V == '.') ==  0;
            }

            public List<Cell<char>> TraceNeighbors(Cell<char> cell) {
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

            public bool AllCellsAreTraces(List<Cell<char>> n) {
                if (n.Any(c => c.V == '.'))
                    return false;
                if (n.Any(c => c.V == '#'))
                    throw new ArgumentException($"Somehow got obstruction in {string.Join(", ", n)}");
                return true;
            }

            // returns 0 if no loop.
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
                    var neighbors = TraceNeighbors(next);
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
            
            

            public bool p2() {
                var allRemaining = FindDmgd().Select(c => (c, deduceOptions(c.R,c.V, true))).OrderBy(tuple => tuple.Item2.Count).ToList();
                var totalTraceableCells = G.AllCells().Count(c => c.V != '#');
                var first = allRemaining.First();
                PrintLn($"Remaining dmged: {allRemaining.Count};");
                PrintLn($"totalTraceableCells: {totalTraceableCells};");
                var decisions = new Stack<Decision>();
                // dont actually pick anything off the possibility stack for the first item - the loop below will do that
                var d = new Decision(first.c, first.Item2);
                decisions.Push(d);
                G.G[d.Choice.R][d.Choice.C] = d.Choice.V;

                while (decisions.Count != 0) {
                    //After rolling back (or starting) 
                    var lastDecision = decisions.Pop();
                    PrintLn($"Decision: {lastDecision}; Depth {decisions.Count}");
                    // apply choice
                    var currentDecision = MakeNextDecision(lastDecision);
                    if (currentDecision != null) {
                        decisions.Push(currentDecision);
                        var workingCell = currentDecision.Choice;
                        G.G[workingCell.R][workingCell.C] = workingCell.V;
                        var neighbors = TraceNeighbors(workingCell);
                        if (AllCellsAreTraces(neighbors)) {
                            var loopCount = TracesInLoop(workingCell.GetPos());
                            if (loopCount == totalTraceableCells) {
                                //done!
                                PrintLn("Finished!");
                                return true;
                            }
                            else {
                                //do nothing - next loop will return to this decision and continue or roll it back
                            }
                        }
                        else {
                            var nextDamaged = FindDmgd().First();
                            var nextOptions = deduceOptions(nextDamaged.R, nextDamaged.C, true, false);
                        
                            if(nextOptions.Any())
                                decisions.Push(new Decision(nextDamaged, nextOptions));
                        }
                       
                    }
                    else {
                        //rollback
                        G.G[d.Choice.R][d.Choice.C] = '.';
                    }
                }
             
                return false;
            }

            private void PrintLn(string msg) {
                if (_print) {
                    Console.WriteLine(msg);
                }
            }
        }

        private record Decision(Cell<char> Choice, Stack<char> RemainingChoices) {
            public override string ToString() {
                return $"[{Choice} | {string.Join(",", RemainingChoices)}]";
            }
        }


        private Board board;
        public override string P1() {
            var lines = InputAsLines();
            var grid = Utilties.RectangularCharGridFromLines(lines);
            board = new Board(grid);
            board.Deduce();
            
            var total = board.Measure();

            return $"total= {total}";
        }

        public override string P2() {
            var lines = InputAsLines();
            var grid = Utilties.RectangularCharGridFromLines(lines);
            board = new Board(grid, print:true);
            var pretotal = board.Measure();
            PrintLn($"pretotal= {pretotal}");
            board.Deduce();
            var preded = board.Measure();
            PrintLn($"preded= {preded}");
            
            
            board.p2();
            var total = board.Measure();

            return $"total= {total}";
        }
    }
}