using System;
using ChronoArkMod;

namespace WisdomTrial
{
    public class WisdomTrial_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get
            {
                return typeof(ModItemKeys);
            }
        }
    }
}
