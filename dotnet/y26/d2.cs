namespace y26 {
    public class D2: AoCDay {

        public D2(): base(26, 2) {
            _DebugPrinting = true;
        }

        private object setup() {
            var lines = InputAsLines();
            var numsStr = string.Join(",", lines);
            var nums = Utilties.StringToNums<long>(numsStr);
            var dict = new Dictionary<long, int>();
          

            return dict.ToList();
        }
        
        public override string P1()
        {
            var pts = setup();
            var result = 0;
            return $"result {result}";
        }

        public override string P2()
        {
            var pts = setup();
            var result = 0;
            return $"result {result}";
        }

    }
}