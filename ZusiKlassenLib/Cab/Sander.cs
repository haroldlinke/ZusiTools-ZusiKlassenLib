using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class Sander : Schalter
    {
        public Sander(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
