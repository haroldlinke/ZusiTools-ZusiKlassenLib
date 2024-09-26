using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class Notaus : Schalter
    {
        public Notaus(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
