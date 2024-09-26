using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class Luefter : Schalter
    {
        public Luefter(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
