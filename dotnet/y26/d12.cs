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
                Bottom = new RoomPos(G.LastRowIndex, midWidth, "U");

                for (int i = 0; i < 9; i++) {
                    // do we need 8 or 9? levels to memos?
                    _costs.Add([]);
                }
                
                var LU = Cost(0,"L", "U");
                var LR = Cost(0,"L", "R");
                var LD = Cost(0,"L", "D");
                var UD = Cost(0,"U", "D");
                var UR = Cost(0,"U", "R");
                var RD = Cost(0,"R", "D");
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
            
            public long Cost(int level, string dirFrom, string dirTo) { ;
                var start = DirToPos(dirFrom);
                var end = DirToPos(dirTo);
                var lookup = $"{start}-{end}";
                if (!_costs[level].ContainsKey(lookup)) {
                    //room level BFS - instead of moving cell by cell, you move from edge to edge.
                    // L -> R in one cell is the cost of the grid below it
                    // R -> transit cell -> L is 1
                    // check what maps actually have exits 'out' of the map (can connect to higher levels) for a simplification
                    throw new Exception("Not implemented");
                    
                    // var revlookup = $"{end}-{start}";
                    // _costs[level][lookup] = cost;
                    // _costs[level][revlookup] = cost;
                }
                return _costs[level][lookup];
            }

            private long CostLevel0(string dirFrom, string dirTo) {
                var start = DirToPos(dirFrom);
                var end = DirToPos(dirTo);
                var lookup = $"{start}-{end}";
                if (!_costs[0].ContainsKey(lookup)) {
                    var queue = new Queue<(RoomPos, long)>();
                    var visited = new HashSet<string>();
                    queue.Enqueue((start, 0L));
                    visited.Add(start.ToString());

                    var found = false;
                    while(!found && queue.Any()) {
                        var (curPos, curCost) = queue.Dequeue();

                    }
                    //room level BFS - instead of moving cell by cell, you move from edge to edge.
                    // L -> R in one cell is the cost of the grid below it
                    // R -> transit cell -> L is 1
                    // check what maps actually have exits 'out' of the map (can connect to higher levels) for a simplification
                    throw new Exception("Not implemented");
                    
                    var revlookup = $"{end}-{start}";
                    // _costs[0][lookup] = cost;
                    // _costs[0][revlookup] = cost;
                }
                return _costs[0][lookup];
            }

            public static Dictionary<char, Room> RoomMap = [];
            
        }

        private record RoomPos(int R, int C, string Edge) {
            public override string ToString() {
                return $"{R}-{C}-{Edge}";
            }

            public string Key { get { return ToString(); } }
        }

        public D12() : base(26, 12) {
            _DebugPrinting = true;
            _UseSample = true;
        }

        public override string P1() {
            var rooms = Parse();
            Room.RoomMap = rooms;
            
            // Memoize: BFS through the mundane grid to get the shortest path from side to side
            // Memoize: Do 1 level of expansion, use the above calculated values to
            //          figure out the best path from any edge to any other edge (include +1 to transit grids)
            // Level 2 based on 1, 3 based on 2, etc
            
            var total = 0L;

            return $"total= {total}";
        }

        public override string P2() {
            return "Did you finish everything else?";
        }
    }
}