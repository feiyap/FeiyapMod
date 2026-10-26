using System;
using ChronoArkMod;

namespace FeiyapLib
{
    public class FeiyapLib_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}
