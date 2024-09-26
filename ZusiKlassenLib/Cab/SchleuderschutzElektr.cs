using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class SchleuderschutzElektr : Schalter
    {
        public SchleuderschutzElektr(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
