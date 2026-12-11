namespace y26 {
    public class D11 : AoCDay {

        public D11() : base(26, 11) {
            _DebugPrinting = true;
            _UseSample = false;
        }

        private enum Condition {
            None,
            GreaterThan,
            LessThan
        }

        private record Instruction(bool isAdd, long val, Condition cond, long condVal) {
            // acc = acc + 267881199536 if acc > 772109854279
            // acc = 1003232217009 - acc
            public static Instruction Parse(string s) {
                var pts = s.Split(" = ");
                var eq = pts[1];
                long val = 0;
                Condition cond = Condition.None;
                long condVal = 0;
                
                if (eq.Contains("if acc")) {
                    var ifSplit = eq.Split(" if acc ");
                    eq = ifSplit[0];
                    var condPts = ifSplit[1].Split(" ");
                    if (condPts[0] == ">") {
                        cond = Condition.GreaterThan;
                    } else if (condPts[0] == "<") {
                        cond = Condition.LessThan;
                    } else {
                        throw new ArgumentException($"Unknown condition {condPts[0]}");  
                    }
                    condVal = long.Parse(condPts[1]);
                }
                var eqPts =  eq.Split(" ");
                if (eqPts[1] == "+") {
                    val = long.Parse(eqPts[2]);
                    return new Instruction(true, val, cond, condVal);
                } 
                if (eqPts[1] == "-") {
                    val = long.Parse(eqPts[0]);
                    return new Instruction(false, val, cond, condVal);
                } 
                
                throw new ArgumentException($"Unknown condition {eqPts[1]}");  
            }
        }
        
        private class AccProgram(long init) {
            public long Acc = init;
            public void Add(long other, Condition cond, long condVal) {
                switch(cond) {
                    case Condition.None: 
                        Acc += other; 
                        break;
                    case Condition.LessThan: 
                        if (Acc < condVal) {
                            Acc += other;   
                        }
                        break;
                    case Condition.GreaterThan:
                        if (Acc > condVal) {
                            Acc += other;   
                        }
                        break;
                };
            }
            
            public void Sub(long other, Condition cond, long condVal) {
                switch(cond) {
                    case Condition.None: 
                        Acc = other - Acc; 
                        break;
                    case Condition.LessThan: 
                        if (Acc < condVal) {
                            Acc = other - Acc; 
                        }
                        break;
                    case Condition.GreaterThan:
                        if (Acc > condVal) {
                            Acc = other - Acc;
                        }
                        break;
                };
            }

            public void Process(Instruction inst) {
                if(inst.isAdd)
                    Add(inst.val, inst.cond, inst.condVal);
                else
                    Sub(inst.val, inst.cond, inst.condVal);
            }
        }
        
        public override string P1() {
            var lines = InputAsLines();
            var inst = lines.Select(Instruction.Parse).ToList();
            var prog = new AccProgram(2026);
            foreach (var i in inst) {
                prog.Process(i);
            }
            var total = prog.Acc;

            return $"total= {total}";
        }

        public override string P2() {
            var lines = InputAsLines();
            var total = 0L;

            return $"total= {total}";
        }
    }
}