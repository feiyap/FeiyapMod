using System;
using ChronoArkMod;
using ChronoArkMod.ModData;

namespace BossRush
{
    public class BossRush_ModDefinition : ModDefinition
    {
        public override Type ModItemKeysType
        {
            get { return typeof(ModItemKeys); }
        }
    }
}
