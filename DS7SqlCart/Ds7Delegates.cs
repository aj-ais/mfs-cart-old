using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DS7TrqCartWpf
{
    public delegate void CloseControlEventHandler(object sender, CloseEventArgs e);
    public class CloseEventArgs:EventArgs
    {
    }
}
