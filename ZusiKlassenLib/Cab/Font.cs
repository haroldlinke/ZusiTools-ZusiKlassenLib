using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class Font : Datei
    {
        public Font(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
