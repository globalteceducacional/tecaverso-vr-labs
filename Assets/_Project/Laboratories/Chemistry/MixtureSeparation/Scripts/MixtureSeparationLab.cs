using System.Globalization;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.XR.Content.Interaction;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using Tecaverso.Interaction;
using Tecaverso.Liquids;
using Tecaverso.UI;

namespace Tecaverso.Labs.Chemistry.MixtureSeparation
{
    public sealed class MixtureSeparationLab : MonoBehaviour
    {
        public static readonly string[] SampleNames = { "Água + areia", "Água + sal", "Água + sal + areia", "Tinta" };
        public static readonly string[] ToolNames = { "Encaixe livre", "Filtro", "Decantador", "Condensador", "Papel" };
        public XRSimpleInteractable[] samples;
        public SeparationTool[] tools;
        public SeparationSocket socket;
        public XRLever lever;
        public TMP_Text title, state, balances, comparison, legend, question, leverCaption;
        public Button[] hypotheses;
        public Button spot, solvent, inspect, restart, hub, cancel, confirm;
        public GameObject operating, confirmation, particleView, waterGrains, chromatogram;
        public GameObject supply, distillationHead, solventBath;
        public GameObject[] grainDiagrams;
        public Transform pile, retained, filterCake, condensate, drop, front, blueBand, yellowBand;
        public Transform[] suspended;
        public LiquidPresentation feed, outlet;
        public Renderer heating;
        public Material cold, hot;
        public SeparationRun Model { get; } = new();
        public bool Modal => UIVisibility.IsVisible(confirmation);
        public bool Inspecting { get; private set; }
        int request, refreshStep;
        bool settingLever, leaving;
        string hint;
        readonly CultureInfo pt = CultureInfo.GetCultureInfo("pt-BR");
        static void Label(Button button, string value) => button.GetComponentInChildren<TMP_Text>(true).text = value;

        void Start()
        {
            for (int i = 0; i < samples.Length; i++)
            {
                int sample = i;
                samples[i].selectEntered.AddListener(_ => Choose((Mixture)sample));
            }
            for (int i = 0; i < hypotheses.Length; i++)
            {
                int option = i;
                hypotheses[i].onClick.AddListener(() => Predict(option));
            }
            spot.onClick.AddListener(() => Prepare(true));
            solvent.onClick.AddListener(() => Prepare(false));
            inspect.onClick.AddListener(() => { if (!Modal) { Inspecting = !Inspecting; Refresh(); } });
            restart.onClick.AddListener(() => Ask(-1));
            hub.onClick.AddListener(() => Ask(-2));
            cancel.onClick.AddListener(() => Resolve(false));
            confirm.onClick.AddListener(() => Resolve(true));
            lever.onLeverActivate.AddListener(() => SetFlow(true));
            lever.onLeverDeactivate.AddListener(() => SetFlow(false));
            ResetSample(Mixture.Sand);
        }

        public void Choose(Mixture sample)
        {
            if (Modal || sample == Model.Sample) return;
            if (Model.Used) Ask((int)sample);
            else ResetSample(sample);
        }

        public void Ask(int action)
        {
            if (Modal || leaving) return;
            request = action;
            UIVisibility.Set(operating, false);
            UIVisibility.Set(confirmation, true);
            question.text = action == -2 ? "Voltar ao Hub?" : action == -1 ? "Reiniciar esta mistura?" : "Trocar para " + SampleNames[action] + "?";
            Refresh();
        }

        public void Resolve(bool accepted)
        {
            if (!Modal || leaving) return;
            UIVisibility.Set(confirmation, false);
            UIVisibility.Set(operating, true);
            if (!accepted) { SyncLever(); Refresh(); return; }
            if (request == -2)
            {
                leaving = true;
                Model.Pause();
                SceneManager.LoadSceneAsync("Assets/_Project/Hub/Scenes/Hub.unity");
            }
            else ResetSample(request < 0 ? Model.Sample : (Mixture)request);
        }

        void ResetSample(Mixture sample)
        {
            Model.Reset(sample);
            foreach (var tool in tools)
            {
                if (tool.isSelected && tool.interactionManager) tool.interactionManager.CancelInteractableSelection((IXRSelectInteractable)tool);
                tool.Place(tool.home);
            }
            hint = "Pegue um instrumento e solte-o no suporte.";
            Inspecting = false;
            SyncLever();
            Refresh();
        }

        public bool CanGrab(SeparationTool tool) => !Modal && !leaving && (tool.kind != Model.Tool || !Model.Locked && (!Model.Complete || Model.CanContinue));

        public void Take(SeparationTool item)
        {
            if (Model.Tool != item.kind || !Model.Mount(Instrument.Empty)) return;
            hint = Model.Filtered ? "Filtrado salino pronto. Encaixe o condensador." : "Suporte livre.";
            Refresh();
        }

        public void Release(SeparationTool item)
        {
            var anchor = socket.attachTransform;
            if (!Modal && !leaving && Vector3.Distance(item.transform.position, anchor.position) <= .32f && Model.Mount(item.kind))
            {
                foreach (var tool in tools)
                    if (tool != item && !tool.isSelected) tool.Place(tool.home);
                socket.Seat(item);
                item.Place(anchor);
                hint = "Instrumento encaixado. Registre uma previsão.";
            }
            else
            {
                item.Place(item.home);
                if (!Modal) hint = Model.Locked ? "Conclua a etapa antes de trocar o instrumento." : "Solte a peça junto ao suporte central.";
            }
            Refresh();
        }

        public void Predict(int option)
        {
            if (Modal) return;
            Model.Predict(option);
            if (Model.Prediction >= 0) hint = "Previsão registrada. Abra a alavanca.";
            Refresh();
        }

        public void Prepare(bool applySpot)
        {
            if (Modal) return;
            Model.PreparePaper(applySpot);
            Refresh();
        }

        public void SetFlow(bool open)
        {
            if (settingLever) return;
            if (!Modal && !leaving)
            {
                if (open) hint = Model.Start();
                else { Model.Pause(); hint = "Pausa. Reabra a alavanca para continuar."; }
            }
            SyncLever();
            Refresh();
        }

        void SyncLever()
        {
            settingLever = true;
            lever.value = Model.Running;
            settingLever = false;
        }

        void Update()
        {
            if (Modal || !Model.Running) return;
            Model.Advance(Time.deltaTime);
            if (Model.Complete)
            {
                hint = Model.CanContinue ? "Filtrado pronto. Troque pelo condensador." : "Etapa concluída. Compare com sua previsão.";
                SyncLever();
                Refresh();
            }
            else
            {
                Effects();
                int interval = Mathf.FloorToInt(Model.Progress * 80);
                if (interval != refreshStep) { refreshStep = interval; Readout(); }
            }
        }

        void Refresh()
        {
            var tool = Model.Tool;
            title.text = SampleNames[(int)Model.Sample] + "   /   " + ToolNames[(int)tool];
            bool editable = !Model.Locked && !Model.Complete;
            UIVisibility.Set(hypotheses[0].transform.parent.gameObject, tool != Instrument.Empty, true);
            for (int i = 0; i < 2; i++)
            {
                Label(hypotheses[i], (Model.Prediction == i ? "• " : "") + Model.Option(i));
                UIVisibility.Set(hypotheses[i].gameObject, tool != Instrument.Empty);
                hypotheses[i].interactable = editable;
            }
            bool paper = tool == Instrument.Paper && Model.Sample == Mixture.Ink;
            var sheet = (RectTransform)operating.transform.parent;
            float height = Modal ? 323 : 455 + (tool != Instrument.Empty ? 65 : 0) + (paper ? 60 : 0);
            sheet.sizeDelta = new Vector2(sheet.sizeDelta.x,height);
            UIVisibility.Set(spot.transform.parent.gameObject, paper, true);
            UIVisibility.Set(spot.gameObject, paper);
            UIVisibility.Set(solvent.gameObject, paper);
            spot.interactable = editable && !Model.Spotted;
            solvent.interactable = editable;
            Label(spot, Model.Spotted ? "Gota aplicada" : "Aplicar gota");
            Label(solvent, Model.SolventB ? "Solvente B · trocar" : "Solvente A · trocar");
            Label(inspect, Inspecting ? "Ocultar partículas" : "Exibir partículas");
            leverCaption.text = tool == Instrument.Condenser ? "Aquecimento" : tool == Instrument.Paper ? "Desenvolvimento" : "Transferência";
            for (int i = 0; i < samples.Length; i++)
                samples[i].GetComponent<XRInteractionMotion>()?.SetPersistentSelected(i == (int)Model.Sample);
            Effects();
            Readout();
        }

        string N(float v) => v.ToString("0.#",pt);
        void Readout()
        {
            bool ink = Model.Sample == Mixture.Ink;
            state.text = Model.Running ? (Model.Tool == Instrument.Decanter && Model.Settled < 1 ? "Sedimentando" : Model.Tool == Instrument.Paper ? "Migrando" : "Transferindo") + "  ·  " + N(Model.Progress*100) + "%" : hint;
            if (ink)
                balances.text = "Frente   " + N(Model.Front) + " cm\nAzul   " + N(Model.Blue) + " cm   ·   Amarelo   " + N(Model.Yellow) + " cm";
            else
            {
                balances.text = "Entrada   " + N(Model.Water - Model.CollectedWater) + " g água";
                if (Model.Salt > 0) balances.text += "  +  " + N(Model.Salt - Model.CollectedSalt) + " g sal";
                balances.text += "\nColetor   " + N(Model.CollectedWater) + " g água";
                if (Model.Salt > 0) balances.text += "  +  " + N(Model.CollectedSalt) + " g sal";
                if (Model.Sand > 0) balances.text += "\nAreia   " + N(Model.RetainedSand) + " g retida  ·  " + N(Model.Sand - Model.RetainedSand) + " g na mistura";
            }
            comparison.text = Model.Complete ? "Previsão " + (Model.Prediction == Model.Correct ? "confirmada" : "diferente do resultado") + "  ·  " + Model.Option(Model.Correct) : "Quantidades à velocidade didática";
        }

        void Effects()
        {
            bool ink = Model.Sample == Mixture.Ink, paper = Model.Tool == Instrument.Paper;
            bool condenser = Model.Tool == Instrument.Condenser;
            supply.SetActive(Model.Tool == Instrument.Filter || Model.Tool == Instrument.Decanter);
            distillationHead.SetActive(condenser);
            solventBath.SetActive(ink && paper);
            condensate.gameObject.SetActive(condenser && Model.Progress > 0 && !Model.Complete);
            if (condensate.gameObject.activeSelf)
            {
                float t = MotionPreferences.Reduced ? .65f : Mathf.Repeat(Model.Progress * 16, 1);
                condensate.localPosition = Vector3.Lerp(new Vector3(-.04f,.207f,-.021f),new Vector3(.096f,.13f,-.021f),t);
            }
            feed.fill = ink ? .15f : .78f * (1 - Model.CollectedWater / 100);
            outlet.fill = .78f * Model.CollectedWater / 100;
            feed.tint = ink ? new Color(.23f,.13f,.47f) : new Color(.66f,.85f,.92f);
            feed.paused = outlet.paused = Modal || !Model.Running;
            waterGrains.SetActive(Model.Sand > 0 && !Model.Filtered && Model.RetainedSand < Model.Sand);
            for (int i = 0; i < suspended.Length; i++)
            {
                float a = i * 2.39996f, radius = .047f + (i % 4) * .014f;
                suspended[i].localPosition = new Vector3(Mathf.Cos(a)*radius, .035f + (.03f+(i%5)*.025f)*(1-Model.Settled)*(1-Model.Transfer), Mathf.Sin(a)*radius);
            }
            bool sediment = Model.Tool == Instrument.Decanter;
            pile.gameObject.SetActive(sediment && Model.RetainedSand > .01f);
            filterCake.gameObject.SetActive(!Model.Filtered && Model.Tool == Instrument.Filter && Model.RetainedSand > .01f);
            retained.gameObject.SetActive(Model.Filtered && Model.RetainedSand > .01f);
            var visiblePile = sediment ? pile : Model.Filtered ? retained : filterCake;
            visiblePile.localScale = new Vector3(.17f,.042f,.15f)*Mathf.Pow(Model.RetainedSand/10f,.33333f);
            chromatogram.SetActive(paper && ink && Model.Spotted);
            if (paper)
            {
                MoveOnPaper(front, Model.Front); MoveOnPaper(blueBand, Model.Blue); MoveOnPaper(yellowBand, Model.Yellow);
            }
            bool showDrop = Model.Running && !Modal && !paper && !MotionPreferences.Reduced && (!sediment || Model.Settled >= 1);
            drop.gameObject.SetActive(showDrop);
            if (showDrop)
            {
                var v = drop.localPosition;
                v.y = Mathf.Lerp(1.28f,1.08f,Mathf.Repeat(Model.Progress*34,1));
                drop.localPosition = v;
            }
            heating.sharedMaterial = Model.Tool == Instrument.Condenser && Model.Running && !Modal ? hot : cold;
            particleView.SetActive(Inspecting && !Modal && Model.Tool != Instrument.Empty);
            for (int i = 0; i < grainDiagrams.Length; i++) grainDiagrams[i].SetActive(i == (int)Model.Tool-1);
            if (Inspecting) legend.text = Model.Tool switch
            {
                Instrument.Filter => "Retenção de grãos · íons com a água",
                Instrument.Decanter => "Grãos mais densos no fundo",
                Instrument.Condenser => "Água condensa · íons no balão",
                Instrument.Paper => "Pigmentos com migrações distintas",
                _ => "Encaixe um instrumento."
            };
        }
        static void MoveOnPaper(Transform mark,float cm)
        {
            var p = mark.localPosition;
            p.y = .09f + cm * .031f;
            mark.localPosition = p;
        }
    }
}
