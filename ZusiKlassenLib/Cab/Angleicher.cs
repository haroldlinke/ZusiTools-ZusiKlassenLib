using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class Angleicher : Schalter
    {
        public Angleicher(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
