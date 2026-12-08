using Vec;
using SkiaSharp;

namespace y26 {
    public class D7: AoCDay {

        public D7(): base(26,7) {
            _DebugPrinting = false;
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
        }

        private enum Op {
            At,
            From,
            Between
        }

        private record Rule(string Id, Op op, Vec2? Detail, List<String> Parents) {
            public static Rule ParseAt(string line) {
                var pts = line.Split(" is ");
                var id = pts[0];
                var phrase = pts[1].Split(" ");
                if(phrase[0] == "at") {
                    return new Rule(id, Op.At, Vec2.Parse(phrase[1]), []);
                }

                throw new ArgumentException($"{line} is not an 'At' rule");
            }
            
            public static Rule ParseFrom(string line) {
                var pts = line.Split(" is ");
                var id = pts[0];
                var phrase = pts[1].Split(" ");
                if(phrase[1] == "from") {
                    var offset = Vec2.Parse(phrase[0]);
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
        
        public override string P2() {
            _DebugPrinting = true;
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
            // find all rules only related to X
            Dictionary<string, List<Rule>> NodeRules = [];
            foreach(var r in rules) {
                if(!NodeRules.ContainsKey(r.Id))
                    NodeRules[r.Id] = [];
                foreach(var p in r.Parents){
                    if(!NodeRules.ContainsKey(p)) 
                        NodeRules[p] = [];
                }
            }
            //var nodesRelatedToX = 
            // reduce as much as possible - any 'solved' item can be replaced with a single `IsAt` rule.
            return "???";
        }

    }
}