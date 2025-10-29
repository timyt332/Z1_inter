using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace z1_i_int
{
    interface IShape
    {
        string Draw();
    }
    interface IColoredShape:IShape
    {
        void SetColor(string color);
    }

}
