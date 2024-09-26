using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class Schleuderschutzbremse : Schalter
    {
        public Schleuderschutzbremse(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }

    [Serializable]
    public class SchleuderschutzDrosselung : Schalter
    {
        public SchleuderschutzDrosselung(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
