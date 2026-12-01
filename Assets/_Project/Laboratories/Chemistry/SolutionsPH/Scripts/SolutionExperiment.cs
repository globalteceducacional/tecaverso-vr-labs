using System;
using System.Collections.Generic;

namespace Tecaverso.Labs.Chemistry.Solutions
{
    public enum Salt { None, NaCl, KCl }

    public sealed class SaltSample
    {
        public const int Capacity = 200;
        public int Volume { get; private set; }
        public double Mass { get; private set; }
        public Salt SaltType { get; private set; }
        public double Dissolved(bool warm) => Math.Min(Mass, Volume * (SaltType == Salt.KCl ? (warm ? .40 : .34) : .36));
        public double Concentration(bool warm) => Volume > 0 ? 1000 * Dissolved(warm) / Volume : 0;
        public bool Water()
        {
            if (Volume >= Capacity) return false;
            Volume = Math.Min(Capacity, Volume + 25);
            return true;
        }
        public bool Dose(Salt salt)
        {
            if (salt == Salt.None || (SaltType != Salt.None && salt != SaltType)) return false;
            SaltType = salt;
            Mass += 5;
            return true;
        }
        public int Pour(SaltSample target, bool warm)
        {
            if (ReferenceEquals(target,this) || target == null || Volume == 0) return 0;
            if (SaltType != Salt.None && target.SaltType != Salt.None && target.SaltType != SaltType) return 0;
            int volume = Math.Min(10, Math.Min(Volume, Capacity - target.Volume));
            double carried = volume * Dissolved(warm) / Volume;
            if (carried > 0) target.SaltType = SaltType;
            target.Mass += carried;
            target.Volume += volume;
            Mass -= carried;
            Volume -= volume;
            if (Mass < 1e-8) { Mass = 0; SaltType = Salt.None; }
            return volume;
        }
        public void Clear() { Volume = 0; Mass = 0; SaltType = Salt.None; }
    }

    public sealed class Titration
    {
        public const int StartingVolume = 20, Limit = 40;
        public int Added { get; private set; }
        public bool AcidFirst { get; private set; } = true;
        public bool Immersed { get; private set; }
        public bool Paused { get; private set; }
        public struct Reading { public int volume; public double ph; }
        public readonly List<Reading> Curve = new();
        public double PH
        {
            get
            {
                double excess = (AcidFirst ? 1 : -1) * .01 * (StartingVolume - Added) / (StartingVolume + Added);
                double major = (Math.Abs(excess) + Math.Sqrt(excess * excess + 4e-14)) * .5;
                return excess >= 0 ? -Math.Log10(major) : 14 + Math.Log10(major);
            }
        }
        public bool Dose(int ml)
        {
            if (Paused || Added >= Limit || ml <= 0) return false;
            Added = Math.Min(Limit, Added + ml);
            Record();
            return true;
        }
        public void Immerse(bool value) { Immersed = value; Record(); }
        public void Pause() { Paused = !Paused; Record(); }
        void Record()
        {
            if (Immersed && !Paused && (Curve.Count == 0 || Curve[^1].volume != Added))
                Curve.Add(new Reading {volume=Added, ph=PH});
        }
        public void Restart(bool swap)
        {
            if (swap) AcidFirst = !AcidFirst;
            Added = 0;
            Paused = false;
            Curve.Clear();
            Record();
        }
    }
}
