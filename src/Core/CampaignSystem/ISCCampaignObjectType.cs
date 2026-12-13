using System;
using System.Collections;

namespace SeparatistCrisis.CampaignSystem
{
    public interface ISCCampaignObjectType : IEnumerable
    {
        Type ObjectClass { get; }

        void PreAfterLoad();

        void AfterLoad();

        uint GetMaxObjectSubId();
    }
}
