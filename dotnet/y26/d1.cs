namespace y26 {
    public class D1: AoCDay {

        public D1(): base(26, 1) {
            _DebugPrinting = true;
        }

        private List<KeyValuePair<long, int>> setup() {
            var lines = InputAsLines();
            var numsStr = string.Join(",", lines);
            var nums = Utilties.StringToNums<long>(numsStr);
            var dict = new Dictionary<long, int>();
            foreach (var n in nums) {
                if (!dict.TryAdd(n, 1)) {
                    dict[n] += 1;
                }
            }

            return dict.ToList();
        }
        
        public override string P1()
        {
            var keypairs = setup().OrderByDescending(pr => pr.Value).ToList();
            var v1 = keypairs[0];
            var v2 = keypairs[1];
            var v3 = keypairs[2];
            PrintLn($"{v1} {v2} {v3}");

            var result = v1.Key * v2.Key * v3.Key;
            
            return $"result {result}";
        }

        public override string P2()
        {
            var keypairs = setup().OrderBy(pr => pr.Value).ToList();
            var v1 = keypairs[0];
            var v2 = keypairs[1];
            var v3 = keypairs[2];
            PrintLn($"{v1} {v2} {v3}");

            var result = v1.Key * v2.Key * v3.Key;
            
            return $"result {result}";
        }

    }
}