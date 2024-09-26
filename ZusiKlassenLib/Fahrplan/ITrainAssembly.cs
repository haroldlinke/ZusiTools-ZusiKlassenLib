using System.Collections.Generic;

namespace ZusiKlassenLib.Fahrplan
{
    public interface ITrainAssembly
    {
        void BuildTrain(LinkedList<FahrzeugInfo> zugReihung);
    }
}
