using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class RastSound : Sound
    {
        public RastSound(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
