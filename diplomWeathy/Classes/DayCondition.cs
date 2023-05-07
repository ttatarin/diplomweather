using diplomWeathy.Local;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace diplomWeathy.Classes
{
    public class DayCondition
    {
        public int Code;
        public string Text;
        public int Icon;

        public string GetText()
        {
            return Lang.ResourceManager.GetString($"{Code}");
        }
    }
}
