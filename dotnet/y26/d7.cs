using Vec;
using SkiaSharp;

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
                    if (Map.ContainsKey("SHOVEL")) {
                        break;
                    }
                    q.Enqueue(next);
                }
            }
            
            return $"result {Map["SHOVEL"]}";
        }
        
        public override string P2() {
            foreach (var p in Map.Values) {
                foreach (var p2 in Map.Values) {
                    var dist = p.ManhattanDistance(p2);
                    if (dist < 10) {
                        PrintLn($"{p} is near {p2}");
                    }
                }
            }
            var item = Map.Values.First();
            var (minx, miny, maxx, maxy) = (item.X, item.Y, item.X, item.Y);
            foreach (var p in Map.Values) {
                if(p.X < minx)
                    minx = p.X;
                if(p.X > maxx)
                    maxx = p.X;
                
                if(p.Y < miny)
                    miny = p.Y;
                if(p.Y > maxy)
                    maxy = p.Y;
            }
            
            PrintLn($"Min ({minx},  {miny}) and Max ({maxx},{maxy})");

            Vec2 offset = new Vec2(minx, miny);

            var width = maxx - minx;
            var height = maxy - miny;
            PrintLn($"width = {width}, height = {height}");
            var bitmap = new SKBitmap((int) width/10 + 2, (int) height/10 + 2);
            using var canvas = new SKCanvas(bitmap);

            // Draw a single red pixel at (10, 10)
            canvas.Clear(SKColors.Gray);
            foreach (var p in Map.Values) {
                var target = p - offset;
                //PrintLn($"Target ({target}) from {p}");
                bitmap.SetPixel((int)target.X/10, (int)target.Y/10, SKColors.Red);    
            }
            

            // Save to file
            using var stream = File.OpenWrite("output.png");
            // Format options: Png, Jpeg, Webp, etc. Quality ranges from 0 to 100.
            bitmap.Encode(stream, SKEncodedImageFormat.Png, 100);

            return "done";
        }

    }
}