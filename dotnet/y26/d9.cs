using System.Security.Claims;
using Grids;

namespace y26 {
    public class D9 : AoCDay {

        public D9() : base(26, 9) {
            _DebugPrinting = true;
            _UseSample = false;
        }

        private class Board(Grid<char> grid) {
            public Grid<char> G = grid;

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
            
            public bool deduceCell(int row, int col, bool includeDamaged, bool print = false) {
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
                
                var all = new List<bool> {canBeF, canBeDash, canBeL, canBe7, canBeJ, canBePipe};
                if (all.Count(b => b) == 1) {
                    if (canBeF) {
                        G.G[row][col] = 'F';
                    } else if (canBeDash) {
                        G.G[row][col] = '-';
                    } else if (canBeL) {
                        G.G[row][col] = 'L';
                    } else if (canBe7) {
                        G.G[row][col] = '7';
                    } else if (canBeJ) {
                        G.G[row][col] = 'J';
                    } else if (canBePipe) {
                        G.G[row][col] = '|';
                    } else {
                        throw new ArgumentException("bool trace evals wrong?");
                    }

                    return true;
                }

                return false;
            }

            public List<Cell<char>> FindDmgd() {
                return G.AllCells().Where(cell => cell.V == '.').ToList();
            }

            public void p2() {
                var allRemaining = FindDmgd();
                var decisions = new Stack<Decision>();
                // find eligible cells with possible values
                // pick one, record choice and other possibilities
                // 'deduce' any new values
                // when connecting cells make sure you dont close a loop?
                // if stuck, rollback to the previous decision with other options.
                
            }
        }

        private record Decision(Cell<char> Choice, List<char> RemainingChoices);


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
            var total = 0L;
            
            return $"total= {total}";
        }
    }
}