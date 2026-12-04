using SeparatistCrisis.ObjectTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Entities
{
    public class MissileAgent
    {
        private Blaster? _weaponOptions;
        private int _currFiringModeIndex;

        public float LastShot { get; set; }
        public bool CanFire { get; set; }
        public float ShootInterval { get; set; } = 1f;
        public FiringMode CurrentFiringMode { get; set; } = FiringMode.NONE;

        public int CurrentFiringModeIndex
        {
            get
            {
                return _currFiringModeIndex;
            }
            set
            {
                if (this.WeaponOptions == null || !this.WeaponOptions.HasValidFiringModes ||
                    value < 0 || value >= this.WeaponOptions.FiringModeFlags.Count)
                {
                    this._currFiringModeIndex = 0;
                    this.CurrentFiringMode = FiringMode.NONE;
                    this.ShootInterval = 1f;
                    this.CanFire = false;
                    return;
                }
                this._currFiringModeIndex = value;

                if (this.WeaponOptions != null)
                {
                    this.ShootInterval = this.WeaponOptions.ShootIntervals[value];
                    this.CurrentFiringMode = this.WeaponOptions.FiringModeFlags[value];
                    this.CanFire = true;
                }
            }
        }

        public Blaster? WeaponOptions
        {
            get
            {
                return this._weaponOptions;
            }
            set
            {
                this._weaponOptions = value != null && value.HasValidFiringModes ? value : null;
                this.CurrentFiringModeIndex = 0;
            }
        }

        public MissileAgent(Agent agent)
        {
            this.LastShot = Mission.Current.CurrentTime;
            this.CanFire = true;

            Blaster? options = Blaster.FindFirst(x => x.WeaponId == agent?.WieldedWeapon.Item?.StringId);
            this.WeaponOptions = options;
            this.CurrentFiringModeIndex = 0;

            if (options == null)
                this.CanFire = false;
        }
    }
}
