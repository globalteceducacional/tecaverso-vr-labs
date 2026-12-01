using System;
using System.Collections.Generic;
using System.Linq;
using Tecaverso.Labs.Biology.Cells;
using Tecaverso.Labs.Biology.Dna;
using Tecaverso.Labs.Biology.Microbes;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using Object = UnityEngine.Object;

public static class BiologySpecimenMovies
{
    static readonly List<(float time, Action action)> shots = new();
    static Action<Vector3, Vector3> camera;
    static Action<string> caption;
    static Action<float> animation;
    static float animationStart, animationLength;
    static int next;
    static XRDirectInteractor grip;
    static XRGrabInteractable moving;
    static LineRenderer ray;
    static Material rayMaterial;
    static Vector3 eye, aim;
    static Transform pointed;
    static float pointerEnd, time;

    public static float Duration(string scene) => scene switch
    {
        "Cells" => 50, "Microbes" => 46, "Dna" => 55,
        _ => throw new ArgumentOutOfRangeException(nameof(scene))
    };

    public static void Reset(string scene)
    {
        Cleanup();
        var controller = new GameObject("Mão de demonstração");
        var trigger = controller.AddComponent<SphereCollider>();
        trigger.isTrigger = true;
        trigger.radius = .008f;
        var body = controller.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        controller.transform.position = Vector3.down * 20;
        grip = controller.AddComponent<XRDirectInteractor>();
        ray = controller.AddComponent<LineRenderer>();
        rayMaterial = new Material(Shader.Find("Sprites/Default"));
        ray.sharedMaterial = rayMaterial;
        ray.startColor = new Color(.25f, .88f, .97f, .5f);
        ray.endColor = new Color(.64f, 1, 1);
        ray.widthMultiplier = .003f;
        ray.positionCount = 2;
        ray.useWorldSpace = true;
        ray.enabled = false;
        switch (scene)
        {
            case "Cells": Cells(Object.FindFirstObjectByType<CellsLab>()); break;
            case "Microbes": Microbes(Object.FindFirstObjectByType<MicrobesLab>()); break;
            case "Dna": Dna(Object.FindFirstObjectByType<DnaLab>()); break;
            default: throw new ArgumentOutOfRangeException(nameof(scene));
        }
        shots.Sort((a,b) => a.time.CompareTo(b.time));
    }

    public static void Tick(string scene, float t, Action<Vector3,Vector3> view, Action<string> say)
    {
        camera = view;
        caption = say;
        time = t;
        while (next < shots.Count && t >= shots[next].time)
        {
            var step = shots[next++];
            AnimateUntil(step.time);
            step.action();
        }
        AnimateUntil(t);
        ray.enabled = pointed && t < pointerEnd;
        if (ray.enabled)
        {
            Vector3 forward = (aim - eye).normalized;
            Vector3 right = Vector3.Cross(Vector3.up, forward).normalized;
            ray.SetPosition(0, eye + forward * .21f + right * .13f - Vector3.up * .085f);
            ray.SetPosition(1, pointed.position);
        }
    }

    static void AnimateUntil(float t)
    {
        if (animation == null) return;
        float u = Mathf.Clamp01((t - animationStart) / animationLength);
        animation(Mathf.SmoothStep(0, 1, u));
        if (u >= 1) animation = null;
    }

    static void At(float t, Action action) => shots.Add((t, action));

    static void During(float start, float length, Action<float> update)
    {
        animationStart = start;
        animationLength = length;
        animation = update;
    }

    static void Look(Vector3 position, Vector3 target)
    {
        eye = position;
        aim = target;
        pointed = null;
        camera(eye, aim);
    }

    static void Panel(GameObject obj)
    {
        Canvas.ForceUpdateCanvases();
        var rect = (RectTransform)obj.transform;
        var corners = new Vector3[4];
        rect.GetWorldCorners(corners);
        var middle = (corners[0] + corners[2]) * .5f;
        float h = Vector3.Distance(corners[0], corners[1]);
        float w = Vector3.Distance(corners[1], corners[2]);
        middle -= rect.up * h * .09f;
        Look(middle - rect.forward * Mathf.Max(.52f, Mathf.Max(h, w / 1.7778f) * 1.03f), middle);
    }

    static void Point(Transform item, float duration = 1.15f)
    {
        pointed = item;
        pointerEnd = time + duration;
    }

    static void Click(Selectable control)
    {
        Check(control.IsInteractable(), "Controle indisponível: " + control.name);
        var data = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        ExecuteEvents.Execute(control.gameObject, data, ExecuteEvents.pointerClickHandler);
        Point(control.transform);
    }

    static void Select(XRBaseInteractable target)
    {
        grip.transform.SetPositionAndRotation(target.transform.position, target.transform.rotation);
        grip.interactionManager = target.interactionManager;
        grip.StartManualInteraction((IXRSelectInteractable)target);
        Check(grip.interactablesSelected.Contains(target), "Seleção XR falhou: " + target.name);
        grip.EndManualInteraction();
        Point(target.transform);
    }

    static void BeginGrab(XRGrabInteractable item)
    {
        grip.transform.SetPositionAndRotation(item.transform.position, item.transform.rotation);
        grip.interactionManager = item.interactionManager;
        grip.StartManualInteraction((IXRSelectInteractable)item);
        Check(grip.interactablesSelected.Contains(item), "Pega XR falhou: " + item.name);
        moving = item;
        Point(item.transform, 3.5f);
    }

    static void Pose(Vector3 position, Quaternion rotation)
    {
        grip.transform.SetPositionAndRotation(position, rotation);
        moving.transform.SetPositionAndRotation(position, rotation);
        var body = moving.GetComponent<Rigidbody>();
        body.position = position;
        body.rotation = rotation;
    }

    static void Drop(Vector3 position, Quaternion rotation)
    {
        grip.EndManualInteraction();
        Pose(position, rotation);
        moving.SendMessage("LateUpdate");
        moving = null;
        pointed = null;
        grip.transform.position = Vector3.down * 20;
    }

    static void Check(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static void Cells(CellsLab lab)
    {
        var mito = lab.structures.Single(p => p.structureId == "animal.mitocondria");
        var chloro = lab.structures.Single(p => p.structureId == "vegetal.cloroplasto");
        var home = mito.home;
        Vector3 offset = new Vector3(-.15f, .07f, -.27f);
        void Wide() => Look(new Vector3(0,1.72f,-1.95f),new Vector3(0,1.61f,.72f));
        void Detail()
        {
            var center = home.position + offset * .55f;
            Look(center + new Vector3(-.04f,.035f,-.69f),center);
        }
        At(0,()=>{Wide();caption("Células animal e vegetal\nCompare as duas células em corte e encontre estruturas que elas compartilham.");});
        At(3,()=>{if (!lab.labels.isOn) Click(lab.labels); Wide();caption("As legendas identificam as estruturas\nHá mitocôndrias tanto na célula animal quanto na vegetal.");});
        At(7,()=>{Detail();BeginGrab(mito);caption("Segure a mitocôndria da célula animal\nAproxime a peça para reconhecer seu contorno e as cristas.");});
        At(8,()=>During(8,3,u=>Pose(home.position+offset*u,home.rotation*Quaternion.Euler(0,32*u,0))));
        At(12,()=>{Check(mito.Held && Vector3.Distance(home.position,mito.transform.position)>.18f,"A mitocôndria continuou no encaixe.");Drop(home.position+offset,home.rotation*Quaternion.Euler(0,32,0));});
        At(14,()=>{Check(!mito.docked && lab.Inspecting,"A consulta da mitocôndria não abriu.");Panel(lab.consultationRoot);caption("Consulta da mitocôndria\nA respiração celular contribui para a produção de ATP.");});
        At(20,()=>{Click(lab.close);Detail();BeginGrab(mito);caption("Devolva a peça ao local de origem\nO encaixe recompõe a célula.");});
        At(21,()=>During(21,2.5f,u=>Pose(home.position+offset*(1-u),home.rotation*Quaternion.Euler(0,32*(1-u),0))));
        At(24,()=>{Drop(home.position,home.rotation);Check(mito.docked,"A mitocôndria não reencaixou.");Click(lab.close);});
        At(26,()=>{var p=chloro.home.position; Look(p+new Vector3(.04f,.06f,-.83f),p); Select(chloro); caption("Examine agora o cloroplasto da célula vegetal\nSelecione a estrutura verde no modelo.");});
        At(30,()=>{Check(lab.Inspecting && lab.consultationTitle.text==chloro.title,"Ficha de cloroplasto indisponível.");Panel(lab.consultationRoot);caption("Consulta do cloroplasto\nAqui ocorre a fotossíntese. Compare sua função com a da mitocôndria.");});
        At(36,()=>{Click(lab.close); var d=chloro.display; var p=d.pivot.position-Vector3.up*.13f; Look(p+new Vector3(0,.12f,-1.22f),p);Point(d.ring.transform);caption("Gire a manopla para mudar o ângulo de observação\nA célula gira em torno do próprio suporte.");During(36,4.5f,u=>d.ring.value=.27f*u);});
        At(41,()=>{Panel(lab.controlsRoot);caption("Recomponha as duas células\nO comando restaura a orientação e a posição de cada peça.");});
        At(43,()=>{Click(lab.restore);Panel(lab.confirmationRoot);Check(lab.Modal,"Confirmação de recomposição indisponível.");});
        At(46,()=>{Click(lab.confirm);Wide();Check(!lab.HasLoose && !lab.Modal,"Reconstrução incompleta.");caption("As duas células estão recompostas\nOs rótulos continuam disponíveis para comparar os modelos.");});
    }

    static void Microbes(MicrobesLab lab)
    {
        var bacterium = lab.exhibits.Single(x=>x.title=="Bactéria genérica");
        var virus = lab.exhibits.Single(x=>x.title=="Vírus genérico");
        var flagellum = lab.exhibits.Single(x=>x.title=="Flagelo");
        void Exhibit(MicrobeExhibit e)
        {
            var p=e.turntable.position-Vector3.up*.12f;
            Look(p-e.transform.forward*1.14f+Vector3.up*.045f,p);
        }
        void Visit(MicrobeExhibit e, string text)
        {
            Exhibit(e);
            Select(e);
            Check(lab.Selected==e,"Ficha indisponível: "+e.title);
            caption(text);
        }
        At(0,()=>{Look(new Vector3(0,2.20f,-3.50f),new Vector3(0,1.34f,1.25f));caption("Microrganismos e vírus\nCompare o que cada vitrine representa. Cada modelo tem sua própria ampliação.");});
        At(4,()=>{
            Canvas.ForceUpdateCanvases();
            var toggle = (RectTransform)lab.labels.transform;
            var corners = new Vector3[4];
            toggle.GetWorldCorners(corners);
            var center = (corners[0] + corners[2]) * .5f;
            float width = Vector3.Distance(corners[1],corners[2]);
            // Frame the control being used above the navigation row and its supporting column.
            var target = center + toggle.up * .018f;
            Look(target - toggle.forward * (width * .51f), target);
            Point(toggle);
            caption("Ative os rótulos de estruturas\nO nome da característica aparece junto de cada exemplar.");
        });
        At(5,()=>{Click(lab.labels);Check(lab.labels.isOn,"Os rótulos permaneceram desligados.");});
        At(7,()=>{Visit(bacterium,"Bactéria genérica · organização celular\nSelecione a maquete e gire a manopla para observar outra face.");During(7,4,u=>bacterium.dial.value=.38f*u);});
        At(13,()=>{Panel(lab.query);caption("Consulta da bactéria\nUma bactéria é uma célula procariótica. O material genético ocupa uma região do citoplasma.");});
        At(19,()=>{Click(lab.close);Visit(virus,"Vírus genérico · partícula viral\nCompare o relevo com o da bactéria observada anteriormente.");During(19,4,u=>virus.dial.value=.34f*u);});
        At(25,()=>{Panel(lab.query);caption("Consulta do vírus\nVírus são acelulares. O modelo destaca a superfície da partícula.");});
        At(31,()=>{Click(lab.close);Visit(flagellum,"Flagelo · detalhe ampliado\nO filamento é uma estrutura celular. A manopla permite examiná-lo por outro ângulo.");During(31,4,u=>flagellum.dial.value=.31f*u);});
        At(37,()=>{Panel(lab.query);caption("Consulta do flagelo\nO filamento pode participar do deslocamento da célula.");});
        At(42,()=>{Click(lab.close);Exhibit(flagellum);caption("Célula, partícula viral e estrutura celular\nAs três consultas permitem distinguir níveis de organização.");});
    }

    static void Dna(DnaLab lab)
    {
        var board=lab.pieces[0].tray.parent;
        var chromosome=lab.targets.Single(x=>x.targetIndex==5);
        void Bench()
        {
            var p=board.position-board.up*.045f;
            Look(p-board.forward*1.03f,p);
        }
        void Place(float start, int index, char letter, bool accepted=true)
        {
            var piece=lab.pieces.Single(p=>p.Letter==letter);
            var slot=lab.sockets[index].attachTransform;
            At(start,()=>{
                Vector3 from=piece.transform.position;
                Quaternion rotation=piece.transform.rotation;
                BeginGrab(piece);
                During(start,1.35f,u=>Pose(Vector3.Lerp(from,slot.position,u)-board.forward*.09f*Mathf.Sin(Mathf.PI*u),rotation));
            });
            At(start+1.65f,()=>{
                Drop(slot.position,slot.rotation);
                if (accepted) Check(lab.pairing.At(index)==letter,"Par simbólico não encaixou: "+index);
                else Check(!lab.pairing.HasWork && Vector3.Distance(piece.transform.position,piece.tray.position)<.01f,"A peça incompatível não voltou.");
            });
        }
        At(0,()=>{Look(new Vector3(0,1.82f,-2.50f),new Vector3(0,1.32f,.36f));caption("DNA, RNA e informação\nA bancada permite montar quatro pares simbólicos e comparar as duas fitas.");});
        At(3,()=>{var p=lab.helix.position;Look(p+new Vector3(0,.04f,-1.40f),p);Point(lab.dial.transform);During(3,2.5f,u=>lab.dial.value=.32f*u);caption("Observe a dupla hélice por outro ângulo\nAs bases pareiam entre as duas fitas.");});
        At(7,()=>{Bench();caption("Experimente colocar A diante de A no modo DNA\nObserve o encaixe e a bandeja.");});
        Place(8,0,'A',false);
        At(10,()=>{caption("A peça incompatível voltou à bandeja\nNo DNA, o molde A pede T.");});
        At(13,()=>{caption("Monte a fita complementar de DNA\nO primeiro encaixe recebe T. Observe o contador.");});
        Place(13.2f,0,'T'); Place(16.1f,1,'A'); Place(19,2,'C'); Place(21.6f,3,'G');
        At(24,()=>{Check(lab.pairing.Count==4,"Fita de DNA incompleta.");caption("DNA completo · quatro pares\nA pareia com T e G pareia com C.");});
        At(27,()=>{Panel(lab.controls);Click(lab.rna);Check(lab.pairing.Rna,"O controle RNA não mudou de modo.");caption("Escolha a fita de RNA\nA bandeja passa a oferecer uracila, representada por U.");});
        At(30,()=>{Bench();caption("Compare o primeiro par\nNo RNA, a base complementar ao A do molde é U.");});
        Place(30.6f,0,'U'); Place(33.3f,1,'A'); Place(36,2,'C'); Place(38.6f,3,'G');
        At(41,()=>{Check(lab.pairing.Count==4,"Fita de RNA incompleta.");caption("RNA completo · quatro pares\nCompare as bases encaixadas com as letras na fita molde.");});
        At(44,()=>{var p=chromosome.transform.position;Look(p+new Vector3(0,.06f,-1.28f),p);Select(chromosome);caption("Selecione o cromossomo\nO modelo mostra a forma duplicada e condensada.");});
        At(47,()=>{Panel(lab.consultation);Check(lab.queryTitle.text=="Cromossomo","Consulta do cromossomo indisponível.");caption("O DNA se organiza com proteínas nos cromossomos\nCada cromátide contém uma molécula de DNA.");});
        At(52,()=>{Click(lab.close);Click(lab.dna);Bench();Check(!lab.pairing.Rna && lab.pairing.Count==4,"A fita de DNA não foi preservada.");caption("Retorne ao DNA para comparar\nA bancada preservou os quatro pares montados em cada modo.");});
    }

    public static void Cleanup()
    {
        if (grip)
        {
            if (grip.isPerformingManualInteraction) grip.EndManualInteraction();
            grip.gameObject.SetActive(false);
            Object.Destroy(grip.gameObject);
        }
        if (rayMaterial) Object.Destroy(rayMaterial);
        grip=null; moving=null; ray=null; rayMaterial=null; pointed=null;
        animation=null; camera=null; caption=null; next=0; time=0; pointerEnd=0;
        shots.Clear();
    }
}
