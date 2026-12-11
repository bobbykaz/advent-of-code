using Range = RangeUtils.Range;

namespace y26 {
    public class D11 : AoCDay {

        public D11() : base(26, 11) {
            _DebugPrinting = false;
            _UseSample = false;
        }

        private enum Condition {
            None,
            GreaterThan,
            LessThan
        }

        private record Instruction(bool isAdd, long val, Condition cond, long condVal) {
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

        private Range BackCompute(Range answer, Instruction i) {
            if (i.isAdd) {
                // answer = acc + val
                // answer - val = acc
                return answer.ShiftRange(-i.val);
            }

            // isSub
            // answer = i.val - acc
            // acc = i.val - answer
            // acc = i.val + -1 * answer
            return answer.Negate().ShiftRange(i.val);
        }

        private List<Range> CombineRanges(List<Range> ranges) {
            var ordered = ranges.OrderBy(r => r.Low).ThenBy(r => r.High).ToList();
            PrintLn($"  Merging {ordered.Count} ranges");
            var newRanges = new List<Range>();
            var current = ordered.First();
            for (int i = 1; i < ordered.Count; i++) {
                var next = ordered[i];
                if(next.Intersects(current) || next.Low == current.High + 1) {
                    var merged = current.GetMergedRange(next, failIfNotIntersecting: false);
                    PrintLn($"  Merging {current} and {next} -> {merged}");
                    current = merged;
                }
                else {
                    newRanges.Add(current);
                    current = next;
                }
            }
            newRanges.Add(current);
            PrintLn($"  Merged to {newRanges.Count} ranges");
            return newRanges;
        }

        public override string P2() {
            var lines = InputAsLines();
            lines.Reverse();
            var currentRanges = new List<Range>();
            currentRanges.Add(new Range(2026,2026));
            foreach (var l in lines) {
                PrintLn($"{l}");
                var i = Instruction.Parse(l);
                var newRanges = new List<Range>();
                foreach (var r in currentRanges) {
                    PrintLn($"  current: {r}");
                    var possiblePrevAcc = BackCompute(r, i);
                    // for conditionless instructions, just shift the answer
                    if (i.cond == Condition.None) {
                        PrintLn($"    shifting: {r} -> {possiblePrevAcc}");
                        newRanges.Add(possiblePrevAcc);
                    }
                    
                    if (i.cond == Condition.LessThan) {
                        var evalCondRange = new Range(long.MinValue, i.condVal - 1);
                        var skippedCondRange = new Range(i.condVal, long.MaxValue);
                        
                        var whenEvaluated = possiblePrevAcc.Intersect(evalCondRange);
                        PrintLn($"    Condition: {r} -> {possiblePrevAcc} n {evalCondRange} -> {whenEvaluated}");
                        if(whenEvaluated != null) {
                            newRanges.Add(whenEvaluated);
                        }
                        
                        var whenSkipped = r.Intersect(skippedCondRange);
                        PrintLn($"    Skip: {r} -> {possiblePrevAcc} n {skippedCondRange} -> {whenSkipped}");
                        if (whenSkipped != null) {
                            newRanges.Add(whenSkipped);
                        }
                    }
                    
                    if (i.cond == Condition.GreaterThan) {
                        var evalCondRange = new Range(i.condVal + 1, long.MaxValue);
                        var skippedCondRange = new Range(long.MinValue, i.condVal);
                        
                        var whenEvaluated = possiblePrevAcc.Intersect(evalCondRange);
                        PrintLn($"    Condition: {r} -> {possiblePrevAcc} n {evalCondRange} -> {whenEvaluated}");
                        if(whenEvaluated != null) {
                            newRanges.Add(whenEvaluated);
                        }
                        
                        var whenSkipped = r.Intersect(skippedCondRange);
                        PrintLn($"    Skip: {r} -> {possiblePrevAcc} n {skippedCondRange} -> {whenSkipped}");
                        if (whenSkipped != null) {
                            newRanges.Add(whenSkipped);
                        }
                    }
                }
                //PrintLn($"  {string.Join(",", newRanges)}");
                currentRanges = CombineRanges(newRanges);
            }
            //currentRanges = CombineRanges(currentRanges);
            PrintLn($"{string.Join(",", currentRanges)}");
            return $"total ranges: {currentRanges.Count}; total points: {currentRanges.Sum(r =>r.DistinctPoints())}";
        }
    }
}