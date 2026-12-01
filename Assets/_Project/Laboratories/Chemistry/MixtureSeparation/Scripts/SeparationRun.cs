using UnityEngine;

namespace Tecaverso.Labs.Chemistry.MixtureSeparation
{
    public enum Mixture { Sand, Brine, SaltAndSand, Ink }
    public enum Instrument { Empty, Filter, Decanter, Condenser, Paper }

    // Quantities in grams, measured distances in cm. Rendering never transfers material.
    public sealed class SeparationRun
    {
        public Mixture Sample { get; private set; }
        public Instrument Tool { get; private set; }
        public int Prediction { get; private set; } = -1;
        public float Progress { get; private set; }
        public bool Running { get; private set; }
        public bool Complete => Progress >= 1;
        public bool Locked => Running || Progress > 0 && !Complete;
        public bool Filtered { get; private set; }
        public bool Spotted { get; private set; }
        public bool SolventB { get; private set; }
        public bool Used => Prediction >= 0 || Progress > 0 || Spotted || SolventB || Filtered;
        public bool CanContinue => Complete && Tool == Instrument.Filter && Salt > 0;
        public float Water => Sample == Mixture.Ink ? 0 : 100;
        public float Salt => Sample == Mixture.Brine || Sample == Mixture.SaltAndSand ? 5 : 0;
        public float Sand => Sample == Mixture.Sand || Sample == Mixture.SaltAndSand ? 10 : 0;
        public float Settled => Tool == Instrument.Decanter ? Mathf.Clamp01(Progress / .25f) : 0;
        public float Transfer => Tool == Instrument.Decanter ? Mathf.Clamp01((Progress - .25f) / .75f) : Progress;
        public float CollectedWater => Tool == Instrument.Condenser ? 75 * Progress :
            Tool == Instrument.Decanter ? 80 * Transfer : Tool == Instrument.Filter ? Water * Progress : 0;
        public float CollectedSalt => Tool == Instrument.Filter ? Salt * Progress : 0;
        public float RetainedSand => Filtered ? Sand : Tool == Instrument.Filter ? Sand * Progress : Tool == Instrument.Decanter ? Sand * Settled : 0;
        public float Front => 8 * Progress;
        public float Blue => (SolventB ? 4.4f : 2) * Progress;
        public float Yellow => (SolventB ? 2.8f : 6) * Progress;
        public int Correct => Tool == Instrument.Paper || Tool == Instrument.Filter && Sample == Mixture.Brine ? 1 : 0;

        public string Option(int n)
        {
            if (Tool == Instrument.Paper) return n == 0 ? "Bandas juntas" : "Bandas separadas";
            if (Tool == Instrument.Condenser) return n == 0 ? "Sal no balão" : "Sal no coletor";
            if (Tool == Instrument.Decanter) return n == 0 ? "Areia no fundo" : "Areia no coletor";
            if (Sample == Mixture.Brine) return n == 0 ? "Sal no papel" : "Sal no filtrado";
            return n == 0 ? "Areia no papel" : "Areia no filtrado";
        }

        public void Reset(Mixture sample)
        {
            Sample = sample;
            Tool = Instrument.Empty;
            Progress = 0;
            Prediction = -1;
            Running = Filtered = Spotted = SolventB = false;
        }

        public bool Mount(Instrument instrument)
        {
            if (instrument == Tool) return true;
            if (Locked || Complete && !CanContinue) return false;
            if (CanContinue) Filtered = true;
            Tool = instrument;
            Progress = 0;
            Prediction = -1;
            return true;
        }

        public void Predict(int option)
        {
            if (!Locked && !Complete && Tool != Instrument.Empty && (option == 0 || option == 1)) Prediction = option;
        }
        public void PreparePaper(bool apply)
        {
            if (Sample != Mixture.Ink || Tool != Instrument.Paper || Locked || Complete) return;
            if (apply) Spotted = true;
            else SolventB = !SolventB;
        }
        public string Start()
        {
            if (Tool == Instrument.Empty) return "Solte um instrumento no suporte central.";
            if (Complete) return CanContinue ? "Troque o filtro pelo condensador." : "Concluído. Reinicie para ensaiar novamente.";
            bool valid = Sample switch
            {
                Mixture.Ink => Tool == Instrument.Paper,
                _ when Filtered => Tool == Instrument.Condenser,
                Mixture.Sand => Tool == Instrument.Filter || Tool == Instrument.Decanter,
                Mixture.Brine => Tool == Instrument.Filter || Tool == Instrument.Condenser,
                _ => Tool == Instrument.Filter
            };
            if (!valid) return Sample == Mixture.Ink ? "Use o papel para separar os pigmentos." :
                Filtered ? "O filtrado contém sal dissolvido. Monte o condensador." :
                Sample == Mixture.SaltAndSand ? "Retire a areia com o filtro antes de destilar." : "Este instrumento não separa esta amostra.";
            if (Tool == Instrument.Paper && !Spotted) return "Aplique uma gota na origem do papel.";
            if (Prediction < 0) return "Escolha uma previsão antes de abrir a alavanca.";
            Running = true;
            return "";
        }

        public void Pause() => Running = false;
        public void Advance(float seconds)
        {
            if (!Running || seconds <= 0) return;
            float duration = Tool == Instrument.Condenser ? 16 : Tool == Instrument.Decanter ? 14 : 12;
            Progress = Mathf.Min(1, Progress + seconds / duration);
            if (Complete) Running = false;
        }
    }
}