public class DisjointSet<T> where T : notnull
{
    private readonly Dictionary<T, T> _parent = [];
    private readonly Dictionary<T, int> _rank = [];

    public void MakeSet(T item)
    {
        if (!_parent.ContainsKey(item))
        {
            _parent[item] = item;
            _rank[item] = 0;
        }
    }

    public T Find(T item)
    {
        if (!_parent.ContainsKey(item))
            throw new KeyNotFoundException($"Item '{item}' does not exist in the Disjoint Set.");

        if (!EqualityComparer<T>.Default.Equals(_parent[item], item))
        {
            _parent[item] = Find(_parent[item]);
        }

        return _parent[item];
    }

    // Returns true if items were merged, false if they were already merged
    public bool Union(T item1, T item2)
    {
        MakeSet(item1);
        MakeSet(item2);

        T root1 = Find(item1);
        T root2 = Find(item2);

        if (EqualityComparer<T>.Default.Equals(root1, root2))
            return false;

        if (_rank[root1] < _rank[root2])
        {
            _parent[root1] = root2;
        }
        else if (_rank[root1] > _rank[root2])
        {
            _parent[root2] = root1;
        }
        else
        {
            _parent[root2] = root1;
            _rank[root1]++;
        }

        return true;
    }

    public bool AreConnected(T item1, T item2)
    {
        if (!_parent.ContainsKey(item1) || !_parent.ContainsKey(item2))
            return false;

        return EqualityComparer<T>.Default.Equals(Find(item1), Find(item2));
    }
}
