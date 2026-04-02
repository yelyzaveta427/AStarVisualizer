namespace VisualizationOfAStar;

public class MyPriorityQueue
{
    private List<(Point point, int priority)> _elements =
        new List<(Point, int)>();
    
    private int GetLeftChildIndex(int index) => index * 2 + 1;
    private int GetRightChildIndex(int index) => index * 2 + 2;
    private int GetParentIndex(int index) => (index - 1) / 2;
    
    public int Count => _elements.Count;

    public void Enqueue(Point point, int priority)
    {
        _elements.Add((point, priority));
        HeapifyUp(_elements.Count - 1);
        
    }

    public Point Dequeue()
    {
        if (_elements.Count == 0) throw new Exception("Queue is empty");

        var result = _elements[0].point;
        
        Swap(0, _elements.Count - 1);
        _elements.RemoveAt(_elements.Count - 1);
        
        if (_elements.Count > 0)
        {
            HeapifyDown(0);
        }

        return result;
    }

    private void HeapifyUp(int index)
    {
        var current = index;
        while (current > 0 && Heapify(GetParentIndex(current)))
        {
            current = GetParentIndex(current);
        }
    }
    private void HeapifyDown(int index)
    {
        var left = GetLeftChildIndex(index);
        var right = GetRightChildIndex(index);
        
        if (left >= _elements.Count) return;
        
        int smallestChild = left;
        if (right < _elements.Count && _elements[right].priority < _elements[left].priority)
        {
            smallestChild = right;
        }
        
        if (_elements[smallestChild].priority < _elements[index].priority)
        {
            Swap(index, smallestChild);
            HeapifyDown(smallestChild);
        }
    }
    
    
    private bool Heapify(int index)
    {
        if (index < 0) return false;

        var left = GetLeftChildIndex(index);
        var right = GetRightChildIndex(index);
        var smallest = index;

        if (left < _elements.Count && _elements[left].priority < _elements[smallest].priority)
        {
            smallest = left;
        }

        if (right < _elements.Count && _elements[right].priority < _elements[smallest].priority)
        {
            smallest = right;
        }

        if (smallest != index)
        {
            Swap(index, smallest);
            return true;
        }

        return false;
    }

    private void Swap(int i, int j)
    {
        var temp = _elements[i];
        _elements[i] = _elements[j];
        _elements[j] = temp;
    }   
}