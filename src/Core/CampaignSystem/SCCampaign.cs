using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.BarterSystem;
using TaleWorlds.CampaignSystem.GameMenus;
using TaleWorlds.CampaignSystem.Handlers;
using TaleWorlds.CampaignSystem.Issues;
using TaleWorlds.CampaignSystem.Map;
using TaleWorlds.CampaignSystem.Naval;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;
using TaleWorlds.SaveSystem.Load;

namespace SeparatistCrisis.CampaignSystem
{
    // We're not gonna use our own GameType since it will interfere with mods that might work with our mod
    // But this will essentially act as our own GameType class.
    // We'll patch in calls that make use of Campaign so that they also get directed here as well if need be
    // [SaveableRootClass(SubModule.SAVE_ID)]
    public class SCCampaign
    {
        private Campaign.GameLoadingType _gameLoadingType;

        [SaveableProperty(1)]
        public SCCampaignObjectManager CampaignObjectManager { get; private set; }

        public static SCCampaign Current { get; set; }

        public Campaign.GameLoadingType CampaignGameLoadingType
        {
            get
            {
                return this._gameLoadingType;
            }
        }

        public SCCampaign() 
        {
            this.CampaignObjectManager = new SCCampaignObjectManager();
        }

        [LoadInitializationCallback]
        private void OnLoad(MetaData metaData, ObjectLoadData objectLoadData)
        {
        }

        public void SetLoadingParameters(Campaign.GameLoadingType gameLoadingType)
        {
            SCCampaign.Current = this;
            this._gameLoadingType = gameLoadingType;
        }

        public void OnDestroy()
        {
            Campaign.Current.WaitAsyncTasks();
            SCCampaign.Current = null;
        }
    }
}
