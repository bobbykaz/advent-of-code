using System.Security;

namespace y26 {
    public class D3: AoCDay {

        public D3(): base(26, 3) {
            _DebugPrinting = true;
        }
        
        public override string P1()
        {
            var lines = InputAsLines();
            var dist = 0L;

            return $"result {dist}";
        }
        
        public override string P2()
        {
            var lines = InputAsLines();
            var dist = 0L;
            return $"result {dist}";
        }

    }
}