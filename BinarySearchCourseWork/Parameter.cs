using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace BinarySearchCourseWork;

public class Parameter
{
    public List<int> Array { get; private set; }

    public int _value;

    public Parameter()
    {
        Array = new List<int>();
    }
    public Parameter(List<int> array)
    {
        Array = array;
    }
    public void Add(int value)
    {
        Array.Add(value);
        Array.Sort();
    }
    public void Delete(int value)
    {
        Array.Remove(value);
    }

}
