using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class Bremsprobe : Schalter
    {
        public Bremsprobe(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
