using System.ComponentModel;

namespace y26 {
    public class D5: AoCDay {

        public D5(): base(26, 5) {
            _DebugPrinting = true;
        }
        
        //[1->9] [0->7] [bksp] [*6] [*9] [9] [2] [oct] [/3]
        enum Op {
            Replace_1_to_9,
            Replace_0_to_7,
            Bksp,
            Mult_6,
            Mult_9,
            Append_9,
            Append_2,
            Octal,
            Div_3
        }

        private long eval(long num, Op op) {
            switch (op) {
                case Op.Replace_1_to_9:
                    return long.Parse($"{num}".Replace('1', '9'));
                case Op.Replace_0_to_7:
                    return long.Parse($"{num}".Replace('0', '7'));
                case Op.Bksp:
                    var numStr = $"{num}";
                    var del = numStr.Substring(0, numStr.Length - 1);
                    if (del.Length == 0)
                        return 0;
                    return long.Parse(del);
                case Op.Mult_6:
                    return num * 6;
                case Op.Mult_9:
                    return num * 9;
                case Op.Append_9:
                    return long.Parse($"{num}9");
                case Op.Append_2:
                    return long.Parse($"{num}2");
                case Op.Octal:
                    return long.Parse(Convert.ToString(num, 8));
                case Op.Div_3:
                    return num / 3;
                default:
                    throw new ArgumentException("Bad op");
            }
        }
        
        public override string P1() {
            var max = 0L;
            var sum = 0L;
            var seen = new HashSet<long>();
            for (int i = 0; i < 9; i++) {
                var op1 = (Op) i;
                var r1 = eval(0L, op1);
                if (!seen.Contains(r1)) {
                    sum += r1;
                    seen.Add(r1);
                }
                for (int j = 0; j < 9; j++) {
                    var op2 = (Op) j;
                    var r2 = eval(r1, op2);
                    if (!seen.Contains(r2)) {
                        sum += r2;
                        seen.Add(r2);
                    }
                    for (int k = 0; k < 9; k++) {
                        var op3 = (Op) k;
                        PrintLn($"{op1} -  {op2} - {op3}");
                        var r3 = eval(r2, op3);
                        if (!seen.Contains(r3)) {
                            sum += r3;
                            seen.Add(r3);
                        }
                        PrintLn($"{r1} -  {r2} - {r3}");
                        if (r3 > max)
                            max = r3;
                    }
                }
            }
            return $"result max: {max} ; sum: {sum}";
        }
        
        
        
        public override string P2()
        {
           var seen = new HashSet<long>();
           var q = new Queue<long>();
           q.Enqueue(0);
           seen.Add(0);
           while (q.Any()) {
               var next = q.Dequeue();
               for (int i = 0; i < 9; i++) {
                   var op1 = (Op) i;
                   var r1 = eval(next, op1);
                   if (r1 < 10000) {
                       if (!seen.Contains(r1)) {
                           seen.Add(r1);
                           q.Enqueue(r1);
                       }
                   }
               }
           }
    
           var sum = 0L;
           foreach (var n in seen) {
               sum += n;
           }
           return $"result {sum}";
        }

    }
}