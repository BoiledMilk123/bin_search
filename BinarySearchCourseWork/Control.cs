using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BinarySearchCourseWork;

public class Control
{
    public Realizer? Realizer;

    public Storage? Storage = new();

    public Control()
    {

    }
    public Control(Parameter param)
    {
        Realizer = new Realizer(param);
        Storage = Realizer.BinarySearch();
    }




}
