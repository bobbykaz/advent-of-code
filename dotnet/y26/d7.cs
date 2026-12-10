using Grids;
using Vec;

namespace y26 {
    public class D7: AoCDay {

        public D7(): base(26,7) {
            _DebugPrinting = false;
            _UseSample = false;
        }
        private Dictionary<String,Vec2> Map = [];
        private bool parseIsAt(string line) {
            var pts = line.Split(" is ");
            var id = pts[0];
            var phrase = pts[1].Split(" ");
            if(phrase[0] == "at") {
                Map[id] = Vec2.Parse(phrase[1]);
                PrintLn($"{id} at {Map[id]} ; At");
                return true;
            }
            return false;
        }

        private bool parseBetween(string line) {
            var pts = line.Split(" is ");
            var id = pts[0];
            var phrase = pts[1].Split(" ");
            if(phrase[0] == "between") {
                var oid1 = phrase[1];
                var oid2 = phrase[3];
                if(Map.ContainsKey(oid1) && Map.ContainsKey(oid2)){
                    var v1 = Map[oid1];
                    var v2 = Map[oid2];
                    var diff = v2 - v1;
                    var half = diff / 2;
                    Map[id] = v1 + half;
                    PrintLn($"{id} at {Map[id]} ; Between");
                    return true;
                }
            }
            return false;
        }

        private bool parseFrom(string line) {
            var pts = line.Split(" is ");
            var id = pts[0];
            var phrase = pts[1].Split(" ");
            if(phrase[1] == "from") {
                var offset = Vec2.Parse(phrase[0]);
                var target = phrase[2];
                if(Map.ContainsKey(target)) {
                    Map[id] = Map[target] + offset;
                    PrintLn($"{id} at {Map[id]} ; From");
                    return true;
                }
            }
            return false;
        }

        public override string P1()
        {
            var lines = InputAsLines();
            var q = new Queue<string>();
            foreach(var l in lines) {
                q.Enqueue(l);
            }
            
            while(q.Any()) {
                var next = q.Dequeue();
                bool parsed = parseIsAt(next) 
                || parseBetween(next) 
                || parseFrom(next);
                if(!parsed) {
                    if (Map.ContainsKey("SHOVEL")) {
                        break;
                    }
                    q.Enqueue(next);
                }
            }
            
            return $"result {Map["SHOVEL"]}";
        }

        private record Node(String Id) {
            public List<Rule> Rules = [];
            public bool Solved = false;
            public Vec2f KnownPosition = new Vec2f(-1, -1);
        }

        private enum Op {
            At,
            From,
            Between
        }

        private record Rule(string Id, Op op, Vec2f? Detail, List<String> Parents) {
            public override string ToString() {
                switch (op) {
                    case Op.At:
                        return $"{Id} = {Detail}";
                    case Op.Between:
                        return $"{Id} = between {Parents.First()} and {Parents.Last()}";
                    case Op.From:
                        return $"{Id} = {Parents.First()} + {Detail}";
                }
                throw new ArgumentException($"{op} was not expected");
            }

            public Vec2f GetDetailOrError() {
                if(Detail == null) 
                    throw new ArgumentNullException(nameof(Detail));
                return Detail;
            }

            public List<string> GetRelatedNodes() {
                var result = new List<String>();
                result.Add(Id);
                result.AddRange(Parents);
                return result.Distinct().ToList();
            }
            
            public static Rule ParseAt(string line) {
                var pts = line.Split(" is ");
                var id = pts[0];
                var phrase = pts[1].Split(" ");
                if(phrase[0] == "at") {
                    var rule = new Rule(id, Op.At, Vec2f.Parse(phrase[1]), []);
                    return rule;
                }

                throw new ArgumentException($"{line} is not an 'At' rule");
            }
            
            public static Rule ParseFrom(string line) {
                var pts = line.Split(" is ");
                var id = pts[0];
                var phrase = pts[1].Split(" ");
                if(phrase[1] == "from") {
                    var offset = Vec2f.Parse(phrase[0]);
                    var target = phrase[2];
                    return new Rule(id, Op.From, offset, new List<string>{target});
                }
                throw new ArgumentException($"{line} is not an 'from' rule");
            }

            public static Rule ParseBetween(string line) {
                var pts = line.Split(" is ");
                var id = pts[0];
                var phrase = pts[1].Split(" ");
                if(phrase[0] == "between") {
                    var oid1 = phrase[1];
                    var oid2 = phrase[3];
                    
                    return new Rule(id, Op.Between, null, new List<string>{oid1, oid2});
                }
                throw new ArgumentException($"{line} is not an 'At' rule");
            }
        }

        private List<Rule> ParseRules() {
            List<Rule> rules = [];
            var lines = InputAsLines();
            // parse all rules
            foreach(var line in lines) {
                if(line.Contains(" at ")) {
                    var rule = Rule.ParseAt(line);
                    rules.Add(rule);
                } else if(line.Contains(" from ")) {
                    var rule = Rule.ParseFrom(line);
                    rules.Add(rule);
                } else if(line.Contains(" between ")) {
                    var rule = Rule.ParseBetween(line);
                    rules.Add(rule);
                }
            }
            
            PrintLn($"Total rules: {rules.Count}");
            return rules;
        }

        private List<Rule> FindRulesRelatedToX(List<Rule> rules) {
            var nodesRelatedToX = new HashSet<String>();
            var q = new Queue<string>();
            q.Enqueue("X");
            nodesRelatedToX.Add("X");
            
            while (q.Any()) {
                var next = q.Dequeue();
                foreach (var r in rules) {
                    //if the rule target or any parents matches the target letter, add everything to the queue/set
                    var related = r.GetRelatedNodes();
                    if (related.Contains(next)) {
                        foreach (var other in related) {
                            if (nodesRelatedToX.Add(other)) {
                                q.Enqueue(other);
                            }
                        }
                    } 
                }
            }
            
            PrintLn($"Nodes Related to X: {nodesRelatedToX.Count}");

            var rulesRelatedToX = new List<Rule>();
            foreach (var r in rules) {
                var related = r.GetRelatedNodes();
                if(related.Any(s => nodesRelatedToX.Contains(s))) {
                    rulesRelatedToX.Add(r);
                }
            }
            
            PrintLn($"Rules Related to X: {rulesRelatedToX.Count}");
            return rulesRelatedToX;
        }

        private Dictionary<string, int> GetMatrixColumnsForNodes(List<Rule> rules) {
            var uniq = new HashSet<string>();
            foreach (var r in rules) {
                foreach (var n in r.GetRelatedNodes()) {
                    uniq.Add(n);
                }
            }
            var uniqList = uniq.ToList();
            var result = new Dictionary<string, int>();
            int index = 0;
            foreach (var n in uniqList) {
                result[n] = index;
                index++;
            }

            return result;
        }

        private Grid<double> SetupGrid(List<Rule> rules, Dictionary<string, int> indexMap, bool isX) {
            var rows = rules.Count;
            var columns = indexMap.Count + 1;
            var g = new Grid<double>(columns, rows, 0);
            int currentRow = 0;
            var constIndex = columns - 1;
            PrintLn($"Total rows (rules) : {rows}; Total columns {columns} (indexMap {indexMap.Count} + 1); constIndex {constIndex}");
            foreach (var r in rules) {
                var thisIndex = indexMap[r.Id];
                if (r.op == Op.At) {
                    var point = r.GetDetailOrError();
                    var constTarget = isX ? point.X : point.Y;
                    g.G[currentRow][thisIndex] = 1;
                    g.G[currentRow][constIndex] = constTarget;
                } else if (r.op == Op.From) {
                    // this == other + point => this - other = point
                    var otherIndex = indexMap[r.Parents.First()];
                    var point = r.GetDetailOrError();
                    var constTarget = isX ? point.X : point.Y;
                    g.G[currentRow][thisIndex] = 1;
                    g.G[currentRow][otherIndex] = -1;
                    g.G[currentRow][constIndex] = constTarget;
                } else if (r.op == Op.Between) {
                    // this = (B - A)/2 + A
                    // this - A = (B - A)/2
                    // 2this - 2A = B - A
                    // 2this - A - B = 0
                    var otherA = indexMap[r.Parents.First()];
                    var otherB = indexMap[r.Parents.Last()];
                    g.G[currentRow][thisIndex] = 2;
                    g.G[currentRow][otherA] = -1;
                    g.G[currentRow][otherB] = -1;
                    g.G[currentRow][constIndex] = 0;
                }
                currentRow++;
            }
            
            return g;
        }
        private void GaussianElimination(Grid<double> g) {
            var usedPivotRows = new HashSet<int>();
            for (int pivot = 0; pivot < g.Width - 1; pivot++) {
                // find row with non-zero value at pivot, and all zeros to the left of pivot
                // since we're starting pivot all the way to the left and will clear it,
                // we "know" everything to the left of the pivot will be 0 from previous runs
                var pivotRowIndex = -1;
                //g.Print(",");
                PrintLn("=================");
                for (int r = 0; r < g.Height; r++) {
                    if (!usedPivotRows.Contains(r) && g.G[r][pivot] != 0) {
                        pivotRowIndex = r;
                        PrintLn($"Pivot of col index {pivot} choosing row {pivotRowIndex}");
                        usedPivotRows.Add(r);
                        break;
                    }
                }
                if (pivotRowIndex == -1) {
                    PrintLn($"Pivot row not found for column {pivot}??? rows: {string.Join(",",usedPivotRows.ToList())}");
                }
                else {
                    // scale the current row down to 1 in the pivot column
                    {
                        var valueAtPivotRow = g.G[pivotRowIndex][pivot];
                        PrintLn($"  Normalizing pivotRow {pivotRowIndex} at pivotcol {pivot} : {valueAtPivotRow}");
                        for(int c = pivot; c < g.Width; c++) {
                            g.G[pivotRowIndex][c] /= valueAtPivotRow;
                        }
                    }

                    // for all other rows
                    for (int r = 0; r < g.Height; r++) {
                        if (r != pivotRowIndex) {
                            var valueAtPivotColumn = g.G[r][pivot];
                            if (valueAtPivotColumn != 0) {
                                // eliminate the row
                                g.G[r][pivot] = 0;
                                var multiplier = valueAtPivotColumn;
                                for (int c = pivot + 1; c < g.Width; c++) {
                                    g.G[r][c] -= g.G[pivotRowIndex][c] * multiplier;
                                }
                            }
                        }
                    }
                }
            }
        }

        private double FindSolvedValue(Grid<double> g, Dictionary<string, int> indexMap, string target) {
            var idx = indexMap[target];
            foreach (var row in g.Rows()) {
                var targetRowIs1 = row[idx] == 1.0;
                bool restAreZero = true;
                for (int c = 0; c < g.Width - 1; c++) {
                    if (c != idx) {
                        if (row[c] != 0) {
                            restAreZero = false;
                            break;
                        }
                    }
                }

                if (restAreZero && targetRowIs1) {
                    return row.Last();
                }
            }
            
            throw new Exception($"No row had {target} of solved value");
        }

        private void ReduceRules(List<Rule> rules) {
            var nodeMap = new Dictionary<String, Node>();
            foreach (var r in rules) {
                var related = r.GetRelatedNodes();
                foreach (var n in related) {
                    if (!nodeMap.ContainsKey(n)) {
                        nodeMap[n] = new Node(n);
                    }
                }
                nodeMap[r.Id].Rules.Add(r);
            }
            
            PrintLn($"Total rules: {rules.Count}; Total Nodes: {nodeMap.Count}");

            int round = 1;
            bool anyUpdates = true;
            while (anyUpdates) {
                anyUpdates = false;
                foreach (var n in nodeMap.Values) {
                    if (!n.Solved) {
                        foreach (var r in n.Rules) {
                            if (r.op == Op.At) {
                                anyUpdates = true;
                                n.Solved = true;
                                n.KnownPosition = r.GetDetailOrError();
                            } else if (r.op == Op.From) {
                                var otherNode = nodeMap[r.Parents.First()];
                                if (otherNode.Solved) {
                                    anyUpdates = true;
                                    n.Solved = true;
                                    n.KnownPosition = r.GetDetailOrError() + otherNode.KnownPosition;
                                }
                            } else if (r.op == Op.Between) {
                                var on1 = nodeMap[r.Parents.First()];
                                var on2 = nodeMap[r.Parents.Last()];
                                if (on1.Solved && on2.Solved) {
                                    anyUpdates = true;
                                    n.Solved = true;
                                    var delta = on2.KnownPosition - on1.KnownPosition;
                                    var thisPos = on1.KnownPosition + delta/2;
                                    n.KnownPosition = thisPos;
                                }
                            }
                            
                        }
                    }
                }
                PrintLn($"Round {round}; Solved Nodes: {nodeMap.Values.Count(n => n.Solved)}");
                round++;
            }

        }
        
        public override string P2() {
            var rules = ParseRules();
            //var rulesX = FindRulesRelatedToX(rules);
            var columns = GetMatrixColumnsForNodes(rules);
            var gridX = SetupGrid(rules, columns, isX: true);
            //gridX.Print(" ");
            PrintLn($"======================");
            GaussianElimination(gridX);
            //gridX.Print(",");
            
            var gridY = SetupGrid(rules, columns, isX: false);
            GaussianElimination(gridY);
            
            var target = "X";
            if(_UseSample)
                target = "SHOVEL";
            var x = FindSolvedValue(gridX, columns, target);
            var y = FindSolvedValue(gridY, columns, target);
            
            return $"pos: {x}, {y}";
        }

    }
}