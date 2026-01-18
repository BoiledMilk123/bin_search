using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinarySearchCourseWork;

public class Realizer
{
    public List<int> _array;

    public int _value;

    public Realizer(Parameter array)
    {
        _array = array.Array;
        _value = array._value;
    }

    public Realizer(List<int> array)
    {
        _array = array;
    }

    public Storage BinarySearch()
    {
        Storage _storage = new Storage();
        Condition condition = new Condition(_array, -1, -1, -10000);
        _storage.Add(condition);
        int l = 0;
        int r = _array.Count - 1;
        

        while (r > l + 1)
        {
            condition = new Condition(_array, l, r, -10000);
            _storage.Add(condition);
            int m = (l + r) / 2;
            condition = new Condition(_array, l, r, m);
            _storage.Add(condition);

            if (_array[m] <= _value) l = m;
            else r = m;
        }
        condition = new Condition(_array, l, r, -10000);
        _storage.Add(condition);
        if (_array[l] == _value) condition = new Condition(_array, -101, -101, l);
        else condition = new Condition(_array, -101, -101, -l);
        _storage.Add(condition);
        return _storage;
    }
}
