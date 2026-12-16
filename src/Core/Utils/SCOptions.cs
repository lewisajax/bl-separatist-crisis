using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeparatistCrisis.Utils
{
    public class SCOptions
    {
        private string _shadersVersion;

        public string ShadersVersion
        {
            get {  return _shadersVersion; }
            set { _shadersVersion = value; }
        }

        public SCOptions() { }
    }
}
