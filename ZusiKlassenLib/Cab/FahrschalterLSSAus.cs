using System;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Cab
{
    [Serializable]
    public class FahrschalterLSSAus : Schalter
    {
        public FahrschalterLSSAus(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        { }
    }
}
