/*
 * Copyright 2017 Holger Maaß
 *
 * Licensed under the Apache License, Version 2.0 (the "License");
 * you may not use this file except in compliance with the License.
 * You may obtain a copy of the License at
 *
 *   http://www.apache.org/licenses/LICENSE-2.0
 *
 * Unless required by applicable law or agreed to in writing, software
 * distributed under the License is distributed on an "AS IS" BASIS,
 * WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
 * See the License for the specific language governing permissions and
 * limitations under the License.
*/

using Sovoma;
using System;
using System.Xml;
using System.Xml.Linq;
using ZusiKlassenLib.Common;

namespace ZusiKlassenLib.Vehicle
{
    //---------------------------------------------------------------------
    public enum Bremsstellung
    {
        Unknown,    // 0
        G,          // 1
        P,          // 2
        P_Mg,       // 3
        R,          // 4
        R_Mg        // 5
    }

    //---------------------------------------------------------------------
    public enum Bremsbauart
    {
        Undefined,
        Disc,
        GreyIronShoe,   // Grauguss
        K_Shoe,
        LL_Shoe,
        Matrossow
    }

    //---------------------------------------------------------------------
    [Serializable]
    public class Bremssystem : ZusiObject
    {
        //private static readonly ILog Log = LogManager.GetLogger(typeof(Bremssystem));

        #region attributes & elements
#pragma warning disable IDE0052
        //---------------------------------------------------------------------
        private static readonly string[] _knownAttribs =
        {
            "VolumenR",
            "VolumenA",
            "VolumenZylinder",
            "FBremsuebersetzung",
            "HBLAnschluss",
            "AnzahlAchsen",
            "Bremsbauart"
        };

        //---------------------------------------------------------------------
        private static readonly string[] _knownElems =
        {
            "BremsenKennungV",
            "BremseP",
            "BremseG",
            "BremseR"
        };
#pragma warning restore IDE0052
        #endregion

        private readonly int _nAxles;
        private readonly string _volumenR;
        private readonly string _volumenA;
        private readonly string _volumenZylinder;
        private readonly string _fBremsuebersetzung;
        private readonly string _hBLAnschluss;
        private readonly Bremsbauart _brakeModel;

        private readonly BremsenKennungV _bremsenKennungV;
        private readonly BremseP _bremseP;
        private readonly BremseG _bremseG;
        private readonly BremseR _bremseR;

        public Bremsbauart BrakeModel => _brakeModel;
        public BremsenKennungV BremsenKennungV => _bremsenKennungV;
        public BremseG BremseG => _bremseG;
        public BremseP BremseP => _bremseP;
        public BremseR BremseR => _bremseR;
        public int CountAxles => _nAxles;

        public virtual bool IsEinloesig => false;
        public virtual bool IsKlotzBremse => false;
        public virtual bool IsScheibenBremse => false;

        //---------------------------------------------------------------------
        public static string BremsstellungToString(Bremsstellung bremsstellung)
        {
            return bremsstellung switch
            {
                Bremsstellung.G => "G",
                Bremsstellung.P => "P",
                Bremsstellung.R => "R",
                Bremsstellung.P_Mg => "P+Mg",
                Bremsstellung.R_Mg => "R+Mg",
                _ => "Unbekannt"
            };
        }

        //---------------------------------------------------------------------
        public Bremssystem(IZusiObjectParent parent, XElement x)
            : base(parent, x)
        {
            _volumenA = x.GetAttrValue("VolumenA", "");
            _volumenR = x.GetAttrValue("VolumenR", "");
            _volumenZylinder = x.GetAttrValue("VolumenZylinder", "");
            _fBremsuebersetzung = x.GetAttrValue("FBremsuebersetzung", "");
            _hBLAnschluss = x.GetAttrValue("HBLAnschluss", "");
            _nAxles = x.GetAttrValue("AnzahlAchsen", 0);
            _brakeModel = x.GetAttrEnum<Bremsbauart>("Bremsbauart", Bremsbauart.Undefined);

            _bremsenKennungV = new BremsenKennungV(this, x.Element("BremsenKennungV"));
            _bremseP = x.GetOptionalElement(this, "BremseP", (p, c) => new BremseP(p, c));
            _bremseG = x.GetOptionalElement(this, "BremseG", (p, c) => new BremseG(p, c));
            _bremseR = x.GetOptionalElement(this, "BremseR", (p, c) => new BremseR(p, c));
        }

        //---------------------------------------------------------------------
        public double BremsGewicht(Bremsstellung bremsStellung)
        {
            switch (bremsStellung)
            {
                case Bremsstellung.G:
                    if (_bremseG != null) return _bremseG.BremsGewicht;
                    break;
                case Bremsstellung.P:
                case Bremsstellung.P_Mg:
                    if (_bremseP != null) return _bremseP.BremsGewicht;
                    break;
                case Bremsstellung.R:
                case Bremsstellung.R_Mg:
                    if (_bremseR != null) return _bremseR.BremsGewicht;
                    break;
            }

            return 0.0;
        }

        //---------------------------------------------------------------------
        public bool IstBremsstellungVerfuegbar(Bremsstellung bremsstellung)
        {
            return bremsstellung switch
            {
                Bremsstellung.G => _bremseG != null,
                Bremsstellung.P or Bremsstellung.P_Mg => _bremseP != null,
                Bremsstellung.R or Bremsstellung.R_Mg => _bremseR != null,
                _ => false,
            };
        }

        //---------------------------------------------------------------------
        protected override void SaveAttributes(XmlWriter writer)
        {
            base.SaveAttributes(writer);

            writer.WriteAttributeStringIfNotEmpty("VolumenR", _volumenR);
            writer.WriteAttributeStringIfNotEmpty("VolumenA", _volumenA);
            writer.WriteAttributeStringIfNotEmpty("VolumenZylinder", _volumenZylinder);
            writer.WriteAttributeStringIfNotEmpty("FBremsuebersetzung", _fBremsuebersetzung);
            writer.WriteAttributeStringIfNotEmpty("HBLAnschluss", _hBLAnschluss);
            writer.WriteAttributeIf(_nAxles > 0, "AnzahlAchsen", _nAxles);
            writer.WriteAttributeIf(_brakeModel > Bremsbauart.Undefined, "Bremsbauart", (int)_brakeModel);
        }

        //---------------------------------------------------------------------
        protected override void SaveElements(XmlWriter writer)
        {
            base.SaveElements(writer);

            _bremsenKennungV.Save(writer);
            _bremseP?.Save(writer);
            _bremseG?.Save(writer);
            _bremseR?.Save(writer);
        }
    }
}
