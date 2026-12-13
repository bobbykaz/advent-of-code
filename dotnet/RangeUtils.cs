using Exception = System.Exception;

namespace RangeUtils;

// 2023, d18 for partial ranges
// 2025, d5 for merging (union) ranges
// 2026, d11 for intersecting ranges
public record Range(long Low, long High) {
    public long Length => High - Low + 1;

    public Range Copy() {
        return new Range(Low, High);
    }

    public virtual bool Equals(Range? other) {
        if(other != null)
            return Low == other.Low && High == other.High;
        return false;
    }

    public override int GetHashCode() {
        return base.GetHashCode();
    }
    
    /// <summary>
    /// Create a new Range that is (Low+value,High+value)
    /// </summary>
    public Range ShiftRange(long value) {
        return new Range(Low + value, High + value);
    }
    
    public Range Negate() {
        return new Range(High * -1, Low * -1);
    }
    
    public bool CompletelyContains(Range other) {
        return this.Low <= other.Low && this.High >= other.High;
    }

    public Range? Intersect(Range other) {
        if(!this.Intersects(other))
            return null;
        
        if (this.CompletelyContains(other))
            return other.Copy();
        
        if(other.CompletelyContains(this)) 
            return this.Copy();
        
        // (this.Low <= other.Low <= this.High <= other.High
        var p1 = this.Low <= other.Low
                 &&other.Low <= this.High
                 && this.High <= other.High;
        
        if(p1)
            return new Range(other.Low, this.High);

        // (other.Low <= this.Low <= other.High <= this.High
        var p2 = other.Low <= this.Low
                 && this.Low <= other.High
                 && other.High <= this.High;
        
        if(p2)
            return new Range(this.Low, other.High);
        
        throw new Exception($"Range {this} does not intersect with {other}?!?!");
    }
    
    public bool Intersects(Range other)
    {
        if (this.CompletelyContains(other) || other.CompletelyContains(this))
            return true;
                
        // (this.start <= other.start <= this.end <= other.end
        var p1 = this.Low <= other.Low
                 &&other.Low <= this.High
                 && this.High <= other.High;

        // (other.start <= this.start <= other.end <= this.end
        var p2 = other.Low <= this.Low
                 && this.Low <= other.High
                 && other.High <= this.High;

        return p1 || p2;
    }

    public Range GetMergedRange(Range other, bool failIfNotIntersecting = true)
    {
        if (failIfNotIntersecting &&!this.Intersects(other))
            throw new Exception($"Range {this} does not intersect with {other}, cannot merge");
        
        long newLow = long.Min(this.Low, other.Low);
        long newHigh = long.Max(this.High, other.High);
        return new Range(newLow, newHigh);
    }

    public bool ContainsPoint(long pt) {
        return Low <= pt && High >= pt;
    }

    public long DistinctPoints() {
        return High - Low + 1;
    }

    public long PointIndexInRange(long pt) {
        if (ContainsPoint(pt)) {
            return pt - Low;
        }

        throw new ArgumentOutOfRangeException(nameof(pt));
    }
    
    public long ValueAtIndex(long index) {
        if(index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        
        var value = Low + index;
        
        if(value > High)
            throw new ArgumentOutOfRangeException(nameof(index));
        
        return value;
    }
    
    public long ValueAtReverseIndex(long index) {
        if(index < 0)
            throw new ArgumentOutOfRangeException(nameof(index));
        
        var value = High - index;
        
        if(value < Low)
            throw new ArgumentOutOfRangeException(nameof(index));
        
        return value;
    }

    public override string ToString() {
        var lowStr = Low == long.MinValue ? "-Max" :$"{Low}";
        var lhiStr = High == long.MaxValue ? "+Max" :$"{High}";
        return $"({lowStr}, {lhiStr})";
    }
}