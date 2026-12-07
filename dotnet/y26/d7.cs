using Vec;

namespace y26 {
    public class D7: AoCDay {

        public D7(): base(26,7) {
            _DebugPrinting = true;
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
                    q.Enqueue(next);
                }
            }

            var dist = 0L;
            
            return $"result {Map["SHOVEL"]}";
        }
        
        public override string P2()
        {
            var lines = InputAsLines();
            var prog = lines[0].ToCharArray().ToList();

            return $"result {0}";
        }

    }
}