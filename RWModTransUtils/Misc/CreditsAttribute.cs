using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RWModTransUtils.Misc
{
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
    internal class CreditsAttribute : Attribute
    {
        public string author { get; }

        public CreditsAttribute(string author)
        {
            this.author = author;
        }
    }
}
