using System;
using System.Linq;
using UnityEngine;
using Tecaverso.Labs.Chemistry.MixtureSeparation;

namespace Tecaverso.Editor
{
    public static class MixtureSeparationValidation
    {
        static void Require(bool state, string description)
        {
            if (!state) throw new InvalidOperationException("Separação · " + description);
        }

        public static string CheckModel()
        {
            var run = new SeparationRun();
            foreach (Mixture sample in Enum.GetValues(typeof(Mixture)))
            foreach (Instrument instrument in Enum.GetValues(typeof(Instrument)))
            {
                run.Reset(sample);run.Mount(instrument);run.Predict(0);run.PreparePaper(true);
                bool compatible = sample switch
                {
                    Mixture.Sand => instrument == Instrument.Filter || instrument == Instrument.Decanter,
                    Mixture.Brine => instrument == Instrument.Filter || instrument == Instrument.Condenser,
                    Mixture.SaltAndSand => instrument == Instrument.Filter,
                    _ => instrument == Instrument.Paper
                };
                Require(string.IsNullOrEmpty(run.Start()) == compatible, "compatibilidade de "+sample+" com "+instrument);
                if (!compatible) continue;
                run.Advance(1.5f);run.Pause();
                float stopped = run.Progress;run.Advance(50);Require(run.Progress == stopped,"pausa preserva o balanço");
                Require(!run.Mount(Instrument.Empty),"retirada durante processo");
                run.Start();run.Advance(100);
                Require(run.Complete && !run.Running,"fim único da etapa");
                if (instrument == Instrument.Filter)
                    Require(run.CollectedWater == 100 && run.CollectedSalt == run.Salt && run.RetainedSand == run.Sand,"filtrado e resíduo");
                if (instrument == Instrument.Decanter)
                    Require(run.CollectedWater == 80 && run.RetainedSand == 10,"decantação parcial");
                if (instrument == Instrument.Condenser)
                    Require(run.CollectedWater == 75 && run.CollectedSalt == 0,"destilado");
                if (instrument == Instrument.Paper)
                    Require(run.Front == 8 && run.Blue == 2 && run.Yellow == 6,"solvente A");
            }
            run.Reset(Mixture.SaltAndSand);run.Mount(Instrument.Filter);run.Predict(1);run.Start();run.Advance(100);
            Require(run.CanContinue && run.Prediction != run.Correct,"hipótese diferente e transição");
            run.Mount(Instrument.Empty);run.Mount(Instrument.Condenser);
            Require(run.Filtered && run.RetainedSand == 10 && run.CollectedSalt == 0 && run.Salt == 5,"preservação entre etapas");
            run.Predict(0);run.Start();run.Advance(100);
            Require(run.Water - run.CollectedWater == 25 && run.Salt - run.CollectedSalt == 5,"saldo do balão");
            run.Reset(Mixture.Ink);run.Mount(Instrument.Paper);run.Predict(1);
            Require(!string.IsNullOrEmpty(run.Start()),"tira sem gota");
            run.PreparePaper(true);run.PreparePaper(false);run.Start();run.Advance(100);
            Require(Mathf.Approximately(run.Blue,4.4f) && Mathf.Approximately(run.Yellow,2.8f),"solvente B");
            return "20 pares amostra/instrumento, pausa, trava, 2 estágios, saldos e 2 solventes.";
        }

        public static string CheckPlay()
        {
            if (!Application.isPlaying) throw new InvalidOperationException("Abra MixtureSeparation em Play Mode.");
            var lab = UnityEngine.Object.FindFirstObjectByType<MixtureSeparationLab>();
            Require(lab && lab.tools.Length == 4 && lab.samples.Length == 4 && lab.socket.interactionManager,"objetos XR");
            lab.Ask(-1);lab.Resolve(true);
            lab.Choose(Mixture.SaltAndSand);
            lab.SetFlow(true);
            Require(!lab.Model.Running && !lab.lever.value,"alavanca sem módulo");
            var filter=lab.tools.First(t=>t.kind==Instrument.Filter);
            filter.Place(lab.socket.attachTransform);lab.Release(filter);lab.hypotheses[0].onClick.Invoke();lab.lever.value=true;
            Require(lab.Model.Running && !lab.CanGrab(filter),"encaixe real e alavanca");
            lab.Model.Advance(3);lab.lever.value=false;
            float p=lab.Model.Progress;
            lab.Ask(-1);Require(lab.Modal && !lab.CanGrab(filter),"modal bloqueia a bancada");lab.Resolve(false);
            Require(!lab.Modal && lab.Model.Progress==p && !lab.Model.Running,"cancelamento preserva");
            lab.lever.value=true;lab.Model.Advance(100);lab.SetFlow(false);
            lab.Take(filter);filter.Place(filter.home);
            var condenser=lab.tools.First(t=>t.kind==Instrument.Condenser);
            condenser.Place(lab.socket.attachTransform);lab.Release(condenser);lab.hypotheses[0].onClick.Invoke();
            lab.lever.value=true;lab.Model.Advance(100);lab.SetFlow(false);
            Require(lab.Model.RetainedSand==10 && lab.Model.CollectedWater==75 && lab.balances.text.Contains("75"),"leitura da destilação");
            lab.inspect.onClick.Invoke();Require(lab.particleView.activeInHierarchy,"corte de partículas");
            lab.Choose(Mixture.Ink);Require(lab.Modal,"confirmar troca com progresso");lab.Resolve(true);
            var paper=lab.tools.First(t=>t.kind==Instrument.Paper);
            paper.Place(lab.socket.attachTransform);lab.Release(paper);lab.spot.onClick.Invoke();lab.solvent.onClick.Invoke();
            lab.hypotheses[1].onClick.Invoke();lab.lever.value=true;lab.Model.Advance(100);lab.SetFlow(false);
            Require(lab.chromatogram.activeInHierarchy && lab.Model.Front==8 && lab.Model.SolventB,"tira e bandas");
            lab.Ask(-1);lab.Resolve(true);lab.Choose(Mixture.Sand);
            Require(!lab.chromatogram.activeSelf && lab.Model.Tool==Instrument.Empty,"restauração da bancada");
            return CheckModel()+" XR, controles, confirmação e leituras testados em Play.";
        }
    }
}