using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace Ref_and_out
{
    public class Update
    {
        public void Refonly(ref int x, ref int y)
        {
            x++;
            y++;
        }

    }
}