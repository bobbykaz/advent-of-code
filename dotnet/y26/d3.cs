using System.Data;
using System.Security;
using Grids;

namespace y26 {
    public class D3: AoCDay {

        public D3(): base(26, 3) {
            _DebugPrinting = false;
            _UseSample = false;
        }
        
        private long allSquaresAtPoint(Grid<char> g, int col, int row) {
            //PrintLn($"Checking squares at {row}, {col}");
            int result = 0;
            int size = 1;
            while (col + size <= g.Width && row + size <= g.Height) {
                if (squareOfSizeN(g, col, row, size)) {
                    PrintLn($"hit for {row}, {col} size {size}");
                    result++;
                }

                size++;
            }

            return result;
        }

        private bool squareOfSizeN(Grid<char> g, int col, int row, int n) {
            var ul = g.GetCellIfValid(row, col);
            var ur = g.GetCellIfValid(row, col + n);
            var ll = g.GetCellIfValid(row + n, col);
            var lr = g.GetCellIfValid(row + n, col + n);
            
            return areTrees(ul, ur, ll, lr);
        }

        private bool areTrees(params Cell<char>?[] cells) {
            if(cells.Length == 0) 
                return false;
            
            foreach (var c in cells) {
                if (!c.HasValue)
                    return false;
                
                if (c.Value.V != '#') 
                    return false;
            }

            return true;
        }
        
        public override string P1()
        {
            var lines = InputAsLines();
            var grid = Utilties.RectangularCharGridFromLines(lines);
            var result = 0L;
            grid.ForEachColRow((row, col, val) => {
                if (val == '#') {
                    result += allSquaresAtPoint(grid, col, row);
                }
            });

            return $"result {result}";
        }
        
        private long allAngledSquaresAtPoint(Grid<char> g, int col, int row) {
            //PrintLn($"Checking squares at {row}, {col}");
            int result = 0;
            int size = 1;
            while (col + size <= g.Width + 140 && row + size <= g.Height + 140) {
                if (squareOfSizeN(g, col, row, size)) {
                    PrintLn($"hit for {col}, {row},  size {size}");
                    result++;
                }

                for (int i = 1; size - i > 0; i++) {
                    var over = size - i;
                    var down = i;
                    PrintLn($"trying {col}, {row} size {size}: over {over} down {down}");
                    if (squareOfOverDown(g, col, row, over, down)) {
                        PrintLn($"angled hit for {col}, {row} size {size}: over {over} down {down}");
                        result++;
                    }
                }

                size++;
            }

            return result;
        }
        
        private bool squareOfOverDown(Grid<char> g, int col, int row, int nOver, int mDown) {
            // ex, r1,c2: over 3, down 1 (instead of sq size 4)
            var ul = g.GetCellIfValid(row, col);
            // right, then down
            var nextRow = row + mDown; //r1+1 = r2
            var nextCol = col + nOver;  // c2 + 3 = c5
            //Print($" {nextCol},{nextRow}");
            var ur = g.GetCellIfValid(nextRow, nextCol);
            // down, then left
            nextRow = nextRow + nOver; // r2 + 3 = r5
            nextCol = nextCol - mDown; // c5 -1 = c4
            //Print($" {nextCol},{nextRow}");
            var lr = g.GetCellIfValid(nextRow, nextCol);
            //left, then up
            nextRow = nextRow - mDown; // r5 -1 = r4
            nextCol = nextCol - nOver; // c4 -3 = c1
            //Print($" {nextCol},{nextRow}\n");
            var ll = g.GetCellIfValid(nextRow, nextCol);
            
            // up, right returns
            // r4 - 3 = r1
            // c1 + 1 = c2
            
            
            
            if (areTrees(ul, ur, ll, lr)) {
                //PrintLn($"  {ul.Value.ToString()} {ur.Value.ToString()} {ll.Value.ToString()} {lr.Value.ToString()} ");
                return true;
            }
            return false;
        }
        
        public override string P2()
        {
            var lines = InputAsLines();
            var grid = Utilties.RectangularCharGridFromLines(lines);
            var result = 0L;
            
            grid.ForEachColRow((row, col, val) => {
                if (val == '#') {
                    result += allAngledSquaresAtPoint(grid, col, row);
                }
            });

            return $"result {result}";
        }

    }
}