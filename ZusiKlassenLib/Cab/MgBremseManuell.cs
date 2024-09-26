using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class MgBremseManuell : Schalter
    {
        public MgBremseManuell(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
