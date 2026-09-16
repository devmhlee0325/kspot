using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KSPOT.Views.Abstract
{
    interface IMainImageView
    {
        event EventHandler LoadView;
        event EventHandler ImageClickEvent;
    }
}
