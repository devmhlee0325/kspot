using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Windows.Forms;

namespace KSPOT.Views.Abstract
{
    interface ILibraryView
    {
        Panel mainPanel { get; set; }
        event EventHandler LoadView;
        event FormClosingEventHandler CloseForm;
    }
}
