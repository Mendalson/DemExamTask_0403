using demexam0403.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace demexam0403.Classes
{
    internal class DB
    {
        public static demexam_0403Entities db { get; set; } = new demexam_0403Entities();

        public DB() { }
    }
}
