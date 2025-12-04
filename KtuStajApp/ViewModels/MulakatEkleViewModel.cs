using KtuStajApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace KtuStajApp.ViewModels
{
    public class MulakatEkleViewModel
    {
        public IEnumerable<Adminler> Adminler { get; set; }
        public Stajlar Stajlar { get; set; }
    }
}