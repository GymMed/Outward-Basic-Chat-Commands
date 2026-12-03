using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OutwardBasicChatCommands.Utility.Data
{
    public struct StatusEffectsData
    {
        public IEnumerable<StatusEffect> StatusEffects;
        public int TotalCount;

        public StatusEffectsData(IEnumerable<StatusEffect> statusEffects, int totalCount)
        {
            StatusEffects = statusEffects;
            TotalCount = totalCount;
        }
    }
}
