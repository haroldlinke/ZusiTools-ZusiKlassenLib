using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class DynBremseLSSAus : Schalter
    {
        public DynBremseLSSAus(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
