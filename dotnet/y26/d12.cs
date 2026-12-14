using Grids;

namespace y26 {
    public class D12 : AoCDay {

        private char parseRoomName(string roomName) {
            //Room "a":
            var pts = roomName.Split("\"");
            if(pts[0] != "Room " || pts[1].Length != 1 || pts[2] != ":") 
                throw new ArgumentException($"Invalid room name {roomName}");

            return pts[1].ToCharArray().First();
        }

        private void assertSpace(string l) {
            if(l != "") throw new ArgumentException($"Invalid space line {l}");
        }
        
        private Dictionary<char, Room> Parse() {
            var lines = InputAsLines();
            var rslt = new Dictionary<char, Room>();
            int i = 0;
            bool first = true;
            while (i < lines.Count) {
                if (!first) {
                    assertSpace(lines[i]); i++;
                    assertSpace(lines[i]); i++;
                }
                first = false;
                var roomName = parseRoomName(lines[i]); i++;
                assertSpace(lines[i]); i++;
                var rtlines = new List<String>();
                while (lines[i] != "") {
                    rtlines.Add(lines[i]);
                    i++;
                }
                var recTemp = Utilties.RectangularCharGridFromLines(rtlines);
                assertSpace(lines[i]); i++;
                
                var mlines = new List<String>();
                
                while (i < lines.Count && lines[i] != "") {
                    mlines.Add(lines[i]);
                    i++;
                }
                var mundane = Utilties.RectangularCharGridFromLines(mlines);
                
                var room = new Room(roomName,recTemp, new MundaneGrid(mundane));
                room.Mundane.Init();
                rslt[room.Name] = room;
                room.Init();
            }
            
            return rslt;
        }
        
        private record MundaneGrid(Grid<char> G) {
            public Pos Left = new Pos(0, 0);
            public Pos Right = new Pos(0, 0);
            public Pos Top = new Pos(0, 0);
            public Pos Bottom = new Pos(0, 0);

            private Dictionary<string, long> _costs = [];

            public void Init() {
                var midWidth = G.Width / 2;
                var midHeight = G.Height / 2;
                
                Left = new Pos(midHeight, 0);
                Right = new Pos(midHeight, G.LastColIndex);
                Top = new Pos(0, midWidth);
                Bottom = new Pos(G.LastRowIndex, midWidth);
                var LU = Cost("L", "U");
                var LR = Cost("L", "R");
                var LD = Cost("L", "D");
                var UD = Cost("U", "D");
                var UR = Cost("U", "R");
                var RD = Cost("R", "D");
            }

            public Pos DirToPos(string dir) {
                var rslt = dir switch {
                    "U" => Top,
                    "D" => Bottom,
                    "R" => Right,
                    "L" => Left,
                    _ => throw new ArgumentException("Bad Dir")
                };
               
                return rslt;
            }

            public bool EdgesConnected(string dirFrom, string dirTo) {
                return Cost(dirFrom, dirTo) != -1;
            }
            
            public long Cost(string dirFrom, string dirTo) { ;
                var start = DirToPos(dirFrom);
                var end = DirToPos(dirTo);
                var lookup = $"{start}-{end}";
                if (!_costs.ContainsKey(lookup)) {
                    var cost = GridUtilities.BfsPathLengthCardinal(G, start, end,".");
                    var revlookup = $"{end}-{start}";
                    _costs[lookup] = cost;
                    _costs[revlookup] = cost;
                }
                return _costs[lookup];
            }
        }
        
        private record Room(char Name, Grid<Char> RecTemplate, MundaneGrid Mundane) {
            private Grid<char> G => RecTemplate;
            
            public void Print() {
                Console.WriteLine($"Room \"{Name}\":");
                Console.WriteLine($"");
                RecTemplate.Print();
                Console.WriteLine($"");
                Mundane.G.Print();
            }
            
            public RoomPos Left = new RoomPos(0, 0, "");
            public RoomPos Right = new RoomPos(0, 0, "");
            public RoomPos Top = new RoomPos(0, 0, "");
            public RoomPos Bottom = new RoomPos(0, 0, "");

            public void Init() {
                var midWidth = G.Width / 2;
                var midHeight = G.Height / 2;
                
                Left = new RoomPos(midHeight, 0, "L");
                Right = new RoomPos(midHeight, G.LastColIndex, "R");
                Top = new RoomPos(0, midWidth, "U");
                Bottom = new RoomPos(G.LastRowIndex, midWidth, "D");

                for (int i = 0; i < 9; i++) {
                    // do we need 8 or 9? levels to memos?
                    _costs.Add([]);
                }
            }

            public void InitCost(int level) {
                var LR = Cost(level,"L", "R");
                var LU = Cost(level,"L", "U");
                var LD = Cost(level,"L", "D");
                var UD = Cost(level,"U", "D");
                var UR = Cost(level,"U", "R");
                var RD = Cost(level,"R", "D");
                
                Console.WriteLine($"    LR: {LR}; LU: {LU}; LD: {LD}; UD: {UD}; UR: {UR};  RD: {RD}");
            }

            public RoomPos DirToPos(string dir) {
                var rslt = dir switch {
                    "U" => Top,
                    "D" => Bottom,
                    "R" => Right,
                    "L" => Left,
                    _ => throw new ArgumentException("Bad Dir")
                };
               
                return rslt;
            }

            public bool EdgesConnected(int level, string dirFrom, string dirTo) {
                return Cost(level, dirFrom, dirTo) != -1;
            }
            
            private List<Dictionary<string, long>> _costs = [];
            
            public long Cost(int level, string roomEdgeFrom, string roomEdgeTo) { ;
                var start = DirToPos(roomEdgeFrom);
                var end = DirToPos(roomEdgeTo);
                var lookup = $"{start}-{end}";
                if (!_costs[level].ContainsKey(lookup)) {
                    var cost = findRoomEdgeFromToCost(level, start, end);
                    var revlookup = $"{end}-{start}";
                    _costs[level][lookup] = cost;
                    _costs[level][revlookup] = cost;
                }
                return _costs[level][lookup];
            }

            private long findRoomEdgeFromToCost(int level, RoomPos start, RoomPos end) {
                //if(level > 0) Console.WriteLine($"      {level}: {start.Key} -> {end.Key}");
                var queue = new PriorityQueue<MoveTo, long>();
                var visited = new Dictionary<string, long>();
                queue.Enqueue(new MoveTo(0L, start), 0);
                visited[start.Key] = 0L;
                while(queue.Count > 0) {
                    var (curCost, current) = queue.Dequeue();
                    if (current == end) {
                        return curCost;
                    }
                    var inCellPosOptions = InCellNeighborPos(current);
                    var inCellMoves = new List<MoveTo>();
                    var targetRoomChar = RecTemplate.GetCell(current.R, current.C).V;
                    //if(level > 0) Console.WriteLine($"        {current}: {targetRoomChar} @ {curCost}");
                    var targetRoom = RoomMap[targetRoomChar];
                    foreach (var rp in inCellPosOptions) {
                        if (level == 0) {
                            if (targetRoom.Mundane.EdgesConnected(current.Edge, rp.Edge)) {
                                var cost = targetRoom.Mundane.Cost(current.Edge, rp.Edge);
                                inCellMoves.Add(new MoveTo(curCost + cost, rp));
                            }
                        } else {
                            if (targetRoom.EdgesConnected(level - 1, current.Edge, rp.Edge)) {
                                var cost = targetRoom.Cost(level - 1, current.Edge, rp.Edge);
                                inCellMoves.Add(new MoveTo(curCost + cost, rp));
                            }
                        }
                    }
                    var nextCellOption = NextCellNeighbor(curCost, current);
                    var allOptions = inCellMoves.Concat(nextCellOption).ToList();
                    foreach (var option in allOptions) {
                        if(level > 0) Console.WriteLine($"          Option: {option}");
                        if (visited.ContainsKey(option.RP.Key)) {
                            if (option.Cost < visited[option.RP.Key]) {
                                queue.Enqueue(option, option.Cost);
                                visited[option.RP.Key] = option.Cost;
                            }
                        } else {
                            queue.Enqueue(option, option.Cost);
                            visited[option.RP.Key] = option.Cost;
                        }
                    }
                }

                return -1;
            }
            
            
            public List<RoomPos> InCellNeighborPos(RoomPos pos) {
                List<string> allEdges = ["U", "D", "L", "R" ];
                return allEdges.Where(s => s != pos.Edge).Select(s => new RoomPos(pos.R, pos.C, s))
                    .ToList();
            }
            
            public List<MoveTo> NextCellNeighbor(long currentCost, RoomPos pos) {
                var nextCell = RecTemplate.GetNeighbor(pos.R, pos.C, pos.Edge);
                if (nextCell == null) 
                    return [];
                
                var oppositeEdge = pos.OppositeEdge();
                return [new MoveTo(currentCost + 1, new RoomPos(nextCell.Value.R, nextCell.Value.C, oppositeEdge))];
            }

            
            public static Dictionary<char, Room> RoomMap = [];
            
        }

        private record MoveTo(long Cost, RoomPos RP);
        
        private record RoomPos(int R, int C, string Edge) {
            public override string ToString() {
                return $"{R}-{C}-{Edge}";
            }

            public string OppositeEdge() {
                return Edge switch {
                    "R" => "L",
                    "L" => "R",
                    "U" => "D",
                    "D" => "U",
                    _ => throw new ArgumentException("Bad Edge")
                };
            }

            public string Key => ToString();
        }

        public D12() : base(26, 12) {
            _DebugPrinting = false;
            _UseSample = false;
        }

        public override string P1() {
            var rooms = Parse();
            Room.RoomMap = rooms;

            for (int i = 0; i < 2; i++) {
                PrintLn($"Initializing costs {i}");
                foreach (var room in rooms.Values) {
                    PrintLn($"  Room {room.Name}");
                    room.InitCost(i);
                }
            }

            var total = rooms['T'].Cost(8, "L", "R");

            return $"total= {total}";
        }

        public override string P2() {
            return "Did you finish everything else?";
        }
    }
}