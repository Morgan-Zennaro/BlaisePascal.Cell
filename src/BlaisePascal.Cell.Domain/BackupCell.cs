using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlaisePascal.Cell.Domain
{
    public class BackupCell : Cell
    {
        private int? oldVal;
        public BackupCell(int v) : base(v)
        {
            oldVal = null;
        }
        public BackupCell() : this(0) { }
        public int? getOldVal()
        {
            return oldVal;
        }
    }
}
