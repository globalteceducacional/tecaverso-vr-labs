using System;
using System.Collections.Generic;
using System.Linq;
using Tecaverso.Labs.Biology.Ecosystems;
using Tecaverso.Labs.Biology.Evolution;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

// Editor-only choreography for the Recorder. The specimens, ribbons and readouts belong to the rooms.
public static class BiologyPopulationMovies
{
    static readonly List<(float time, Action action)> shots = new();
    static EcosystemsLab ecology;
    static EvolutionLab evolution;
    static XRDirectInteractor hand;
    static LineRenderer pointer;
    static Material pointerInk;
    static Action<Vector3, Vector3> view;
    static Action<string> say;
    static Vector3 eye, lookAt, start, destination;
    static OrganismToken held;
    static bool dockOnRelease;
    static float time, liftedAt, pointerUntil;
    static int next;
    const float CarrySeconds = 2f;

    public static float Duration(string scene) => scene == "Ecosystems" ? 58f : scene == "Evolution" ? 64f : 0f;

    public static void Reset(string scene)
    {
        Cleanup();
        next = 0;
        time = 0;
        pointerUntil = 0;
        var controller = new GameObject("Controle XR da demonstração");
        var touch = controller.AddComponent<SphereCollider>();
        touch.isTrigger = true;
        touch.radius = .015f;
        var body = controller.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        controller.transform.position = Vector3.up * -12f;
        hand = controller.AddComponent<XRDirectInteractor>();
        pointer = new GameObject("Raio da demonstração").AddComponent<LineRenderer>();
        pointer.positionCount = 2;
        pointer.startWidth = .003f;
        pointer.endWidth = .0014f;
        pointerInk = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
        pointerInk.SetColor("_BaseColor", new Color(.28f,.86f,1f));
        pointer.sharedMaterial = pointerInk;
        pointer.enabled = false;
        if (scene == "Ecosystems")
        {
            ecology = UnityEngine.Object.FindFirstObjectByType<EcosystemsLab>();
            Require(ecology && ecology.tokens.Length == 3, "O diorama de ecossistemas não foi encontrado.");
            hand.interactionManager = ecology.tokens[0].interactionManager;
            ecology.Close();
            ecology.flowLever.value = false;
            foreach (var token in ecology.tokens) token.Place(false);
            ecology.Refresh();
            EcosystemShots();
        }
        else if (scene == "Evolution")
        {
            evolution = UnityEngine.Object.FindFirstObjectByType<EvolutionLab>();
            Require(evolution && evolution.moths.Length == SelectionPopulation.Size, "Terrário incompleto.");
            hand.interactionManager = evolution.step.interactionManager;
            evolution.PresentInitial();
            EvolutionShots();
        }
        else throw new ArgumentException("Cena de gravação desconhecida.", nameof(scene));
    }

    static void Require(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }

    static void At(float seconds, Action action) => shots.Add((seconds,action));

    static void Shot(Vector3 target, Vector3 offset)
    {
        lookAt = target;
        eye = target + offset;
        view(eye, lookAt);
        pointer.enabled = false;
    }

    static void Point(Vector3 target)
    {
        var forward = (lookAt-eye).normalized;
        var right = Vector3.Cross(Vector3.up, forward).normalized;
        pointer.SetPosition(0, eye + forward*.32f + right*.24f - Vector3.up*.13f);
        pointer.SetPosition(1, target);
        pointer.enabled = true;
        pointerUntil = time + .65f;
    }

    static void Click(Button button)
    {
        Require(button.IsInteractable(), "Botão indisponível: " + button.name);
        var input = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        Point(button.transform.position);
        ExecuteEvents.Execute(button.gameObject, input, ExecuteEvents.pointerDownHandler);
        ExecuteEvents.Execute(button.gameObject, input, ExecuteEvents.pointerUpHandler);
        ExecuteEvents.Execute(button.gameObject, input, ExecuteEvents.pointerClickHandler);
    }

    static void Select(XRSimpleInteractable target)
    {
        Require(target.enabled, "Controle XR indisponível: " + target.name);
        Point(target.transform.position);
        target.interactionManager.SelectEnter((IXRSelectInteractor)hand, (IXRSelectInteractable)target);
        if (hand.interactablesSelected.Contains(target))
            target.interactionManager.SelectExit((IXRSelectInteractor)hand, (IXRSelectInteractable)target);
    }

    static void Diorama()
    {
        Shot(ecology.transform.TransformPoint(0,1.18f,.10f), new Vector3(0,1.18f,-1.86f));
    }

    static void FoodWeb()
    {
        Shot(ecology.transform.TransformPoint(0,1.12f,.43f), new Vector3(.01f,1.22f,-.60f));
    }

    static void Card(GameObject panel, float distance)
    {
        var tr = panel.transform;
        Shot(tr.position - tr.up*.025f, -tr.forward * distance);
    }

    static void Carry(int role, bool dock)
    {
        held = ecology.tokens[role];
        start = held.transform.position;
        destination = dock ? ecology.sockets[role].attachTransform.position : held.home.position;
        dockOnRelease = dock;
        liftedAt = time;
        hand.transform.SetPositionAndRotation(start, held.transform.rotation);
        hand.StartManualInteraction((IXRSelectInteractable)held);
        Require(held.Held, "A pega XR falhou para " + held.name);
    }

    static void MoveHeld()
    {
        if (!held) return;
        var fraction = Mathf.Clamp01((time-liftedAt)/CarrySeconds);
        var progress = Mathf.SmoothStep(0f, 1f, fraction);
        hand.transform.position = Vector3.Lerp(start, destination, progress) + Vector3.up*(.24f*Mathf.Sin(Mathf.PI*progress));
        Point(held.transform.position + Vector3.up*.06f);
        // Allow the kinematic grab's physics step to catch up before opening the hand.
        if (time < liftedAt + CarrySeconds + .4f) return;
        hand.EndManualInteraction();
        var token = held;
        held = null;
        bool accepted = ecology.Release(token);
        Require(accepted == dockOnRelease && token.Docked == dockOnRelease, "Soltura incorreta para " + token.name);
        hand.transform.position = Vector3.up * -12f;
    }

    static void CheckWeb(int levels)
    {
        Require(ecology.Connected == levels && ecology.energy.Count(r => r.enabled) == levels &&
                ecology.heat.Count(r => r.enabled) == levels && ecology.matter.All(r => r.enabled == (levels == 3)),
                "Os percursos do diorama não correspondem à montagem.");
    }

    static void EcosystemShots()
    {
        At(0, () => { Diorama(); say("ECOSSISTEMAS · Monte uma cadeia alimentar\nEncontre na bandeja o produtor, o herbívoro e o predador."); });
        At(4, () => { Carry(0,true); say("1 · Encaixar o capim no suporte Produtor\nO capim usa a energia da luz para produzir matéria orgânica."); });
        At(9, () => { Require(ecology.Connected == 1,"Produtor ausente."); Carry(1,true); say("2 · Encaixar o gafanhoto no suporte Herbívoro\nO gafanhoto se alimenta do capim."); });
        At(14, () => { Require(ecology.Connected == 2,"Herbívoro ausente."); Carry(2,true); say("3 · Encaixar o sapo no suporte Predador\nO sapo obtém energia ao comer gafanhotos."); });
        At(19, () => {
            Require(ecology.Connected == 3,"Cadeia incompleta.");
            Shot(ecology.flowLever.transform.position, new Vector3(-.10f,.48f,-.64f));
            say("Exibir fluxo\nAcione a alavanca para acompanhar as transferências no diorama.");
        });
        At(21, () => { Point(ecology.flowLever.transform.position); ecology.flowLever.value = true; CheckWeb(3); });
        At(23, () => { FoodWeb(); say("Energia na cadeia\nSiga o dourado da luz até o sapo. As setas salmão mostram calor dissipado em cada nível."); });
        At(29, () => { Point(ecology.decomposers.transform.position); say("Ciclo da matéria\nO trajeto turquesa liga os resíduos aos decompositores e os nutrientes do solo ao produtor."); });
        At(34, () => { Diorama(); Carry(1,false); CheckWeb(1); say("O que muda ao retirar o gafanhoto?\nO elo intermediário é interrompido. O sapo continua no suporte."); });
        At(38, () => { CheckWeb(1); FoodWeb(); say("Cadeia interrompida\nApenas o primeiro nível continua ligado à fonte de energia."); });
        At(42, () => { Diorama(); Carry(1,true); say("Recompor a cadeia\nDevolva o herbívoro ao encaixe e observe os caminhos reaparecerem."); });
        At(46, () => { CheckWeb(3); FoodWeb(); Point(ecology.decomposers.transform.position); say("Consultar os decompositores\nSelecione os fungos junto ao percurso turquesa."); });
        At(48, () => { Select(ecology.decomposers); Require(ecology.Inspecting,"A consulta de decomposição não abriu."); });
        At(49, () => { Card(ecology.consultation,.68f); say("Decomposição\nOs nutrientes podem voltar ao capim. A energia dissipada como calor segue para o ambiente."); });
        At(55, () => { Click(ecology.close); FoodWeb(); CheckWeb(3); say("Cadeia completa\nLuz, capim, gafanhoto e sapo formam o caminho da energia."); });
    }

    static void Terrarium() => Shot(evolution.bark.transform.position + Vector3.up*.10f, new Vector3(0,1.03f,-1.56f));
    static void Population() => Shot(evolution.bark.transform.position, new Vector3(0,1.03f,-.68f));
    static void Counts()
    {
        var center = (evolution.counts.transform.position + evolution.reference.transform.position)*.5f;
        Shot(center, new Vector3(0,.10f,-1.11f));
    }

    static void Advance(int generation)
    {
        Require(!evolution.InTransition, "A geração anterior ainda não terminou.");
        Select(evolution.step);
        Require(evolution.Population.Generation == generation, "O comando de avançar geração falhou.");
    }

    static string Current() => $"G{evolution.Population.Generation} · {evolution.Population.Light} claras e {evolution.Population.Dark} escuras";

    static void CheckCounts(int generation)
    {
        var model = evolution.Population;
        Require(!evolution.InTransition && model.Generation == generation &&
                evolution.counts.text.Contains($"Geração {generation} de 6") &&
                evolution.counts.text.Contains($"{model.Light} claras") &&
                evolution.counts.text.Contains($"{model.Dark} escuras"),
                "O visor ainda não apresenta a geração " + generation);
    }

    static void Environment(bool dark)
    {
        var previous = evolution.Population.Light;
        Point(evolution.habitat.transform.position);
        evolution.habitat.value = dark;
        Require(evolution.Population.DarkGround == dark && evolution.Population.Light == previous,
                "Trocar a casca alterou a pigmentação da coorte.");
    }

    static void EvolutionShots()
    {
        At(0, () => { Terrarium(); say("EVOLUÇÃO E SELEÇÃO NATURAL · Duas pigmentações\nObserve uma população de 24 mariposas. Qual cor se confunde melhor com cada casca?"); });
        At(4, () => { Population(); say("Geração inicial · Casca clara\nHá 12 mariposas claras e 12 escuras. Compare a visibilidade das asas com o fundo."); });
        At(8, () => { Shot(evolution.actions.transform.position, new Vector3(0,.68f,-.39f)); say("Guardar referência\nRegistre a geração inicial para comparar com as seguintes."); });
        At(10, () => { Click(evolution.save); Require(evolution.Population.Reference?.Generation == 0, "Referência G0 ausente."); });
        At(12, () => { Counts(); say("G0 registrada\nO visor mantém a referência à direita. A contagem atual aparece à esquerda."); });
        At(16, () => { Shot((evolution.step.transform.position + evolution.habitat.transform.position)*.5f,new Vector3(0,.61f,-.48f)); say("Mudar o ambiente\nPasse da casca clara para a escura e avance uma geração pelo botão azul."); });
        At(18, () => Environment(true));
        At(20, () => Advance(1));
        At(20.5f, () => { Population(); say("Primeira seleção · Casca escura\nObserve a saída dos pais e a chegada dos descendentes com a sua pigmentação."); });
        At(24, () => { CheckCounts(1); Counts(); say(Current()+"\nCompare a primeira geração de descendentes com as 12 claras e 12 escuras de G0."); });
        At(28, () => { Population(); Advance(2); say("Segunda geração\nCom a casca escura, o modelo favorece a contribuição das mariposas escuras."); });
        At(32, () => { Advance(3); say("Terceira geração\nA frequência de uma pigmentação pode mudar ao longo de várias gerações."); });
        At(36, () => { CheckCounts(3); Counts(); Require(evolution.Population.Dark > evolution.Population.Light,"Resultado da seleção em casca escura inesperado."); say(Current()+"\nNa terceira geração, compare a quantidade de mariposas escuras com a referência."); });
        At(40, () => { Terrarium(); Environment(false); say("Inverter a pressão de seleção\nA casca volta a ser clara. As mariposas que já estão no terrário conservam sua cor."); });
        At(44, () => { Population(); Advance(4); say("Quarta geração · Casca clara\nA camuflagem agora favorece a pigmentação clara."); });
        At(48, () => { Advance(5); say("Quinta geração\nA contribuição relativa dos dois fenótipos mudou com o ambiente."); });
        At(52, () => { Advance(6); say("Sexta geração\nObserve os últimos descendentes e compare a composição final."); });
        At(56, () => { CheckCounts(6); Counts(); Require(!evolution.step.enabled && evolution.Population.Reference?.Light == 12,"A comparação final não foi concluída."); say(Current()+"\nApós três gerações em cada ambiente, confira o resultado ao lado da referência inicial."); });
        At(60, () => { Terrarium(); say("O que evoluiu?\nA frequência dos fenótipos na população mudou entre gerações. Cada indivíduo conservou sua pigmentação."); });
    }

    public static void Tick(string scene, float t, Action<Vector3,Vector3> camera, Action<string> caption)
    {
        view = camera;
        say = caption;
        time = t;
        if (pointer && time >= pointerUntil) pointer.enabled = false;
        while (next < shots.Count && shots[next].time <= time)
            shots[next++].action();
        MoveHeld();
    }

    public static void Cleanup()
    {
        if (hand && hand.isPerformingManualInteraction) hand.EndManualInteraction();
        if (hand) UnityEngine.Object.Destroy(hand.gameObject);
        if (pointer) UnityEngine.Object.Destroy(pointer.gameObject);
        if (pointerInk) UnityEngine.Object.Destroy(pointerInk);
        hand = null;
        pointer = null;
        pointerInk = null;
        held = null;
        ecology = null;
        evolution = null;
        view = null;
        say = null;
        shots.Clear();
    }
}
