using System;
using System.Linq;
using Tecaverso.Labs.Chemistry.Electrochemistry;
using Tecaverso.Labs.Chemistry.MixtureSeparation;
using Tecaverso.Labs.Chemistry.Solutions;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

internal static class ChemistryRoomMovies
{
    static ElectrochemistryLab cell;
    static SolutionsPHLab solutions;
    static MixtureSeparationLab separation;
    static SolutionTool[] dispensers;
    static float previous, time;
    static Action<Vector3, Vector3> camera;
    static Action<string> caption;

    // Drive the same pieces, sockets and activate handlers that the learner uses.
    // All travel times use recorded frames so the gesture survives a slow editor.
    sealed class Carry
    {
        public Transform item;
        public Rigidbody body;
        public Pose from, to;
        public float start, duration;
        public bool returnHome, arrived;
        public Action land;
    }
    static Carry carry;

    public static float Duration(string scene) => scene switch {
        "Electrochemistry" => 45f, "SolutionsPH" => 49f, "MixtureSeparation" => 53f, _ => 0f
    };

    public static void Reset(string scene)
    {
        Cleanup();
        previous = -1;
        switch (scene)
        {
            case "Electrochemistry":
                cell = UnityEngine.Object.FindFirstObjectByType<ElectrochemistryLab>();
                break;
            case "SolutionsPH":
                solutions = UnityEngine.Object.FindFirstObjectByType<SolutionsPHLab>();
                dispensers = solutions.GetComponentsInChildren<SolutionTool>(true);
                break;
            case "MixtureSeparation":
                separation = UnityEngine.Object.FindFirstObjectByType<MixtureSeparationLab>();
                break;
        }
    }

    public static void Tick(string scene, float t, Action<Vector3, Vector3> view, Action<string> say)
    {
        time = t;
        camera = view;
        caption = say;
        UpdateCarry();
        switch (scene)
        {
            case "Electrochemistry": Electrochemistry(); break;
            case "SolutionsPH": Solutions(); break;
            case "MixtureSeparation": Separation(); break;
        }
        previous = t;
    }

    public static void Cleanup()
    {
        carry = null;
        cell = null;
        solutions = null;
        separation = null;
        dispensers = null;
        camera = null;
        caption = null;
    }

    static bool At(float mark) => previous < mark && time >= mark;
    static void Shot(Vector3 eye, Vector3 aim, string text)
    {
        camera(eye, aim);
        caption(text);
    }
    static void Panel(Transform panel, float distance, string text)
    {
        Vector3 aim = panel.position - panel.up * .04f;
        Shot(aim - panel.forward * distance, aim, text);
    }

    static void Move(Transform item, Pose to, float duration, Action land = null, bool returnHome = false)
    {
        carry = new Carry {
            item = item, body = item.GetComponent<Rigidbody>(), from = new Pose(item.position, item.rotation),
            to = to, start = time, duration = duration, land = land, returnHome = returnHome
        };
    }

    static Pose PoseOf(Transform t) => new(t.position, t.rotation);

    static void UpdateCarry()
    {
        if (carry == null || !carry.item) return;
        var c = carry;
        float elapsed = time - c.start;
        bool returning = c.returnHome && elapsed > c.duration + .42f;
        float raw = (returning ? elapsed - c.duration - .42f : elapsed) / c.duration;
        float blend = Mathf.SmoothStep(0, 1, Mathf.Clamp01(raw));
        var a = returning ? c.to : c.from;
        var b = returning ? c.from : c.to;
        var position = Vector3.Lerp(a.position, b.position, blend) + Vector3.up * (.22f * 4 * blend * (1 - blend));
        var rotation = Quaternion.Slerp(a.rotation, b.rotation, blend);
        if (c.body) { c.body.position = position; c.body.rotation = rotation; }
        c.item.SetPositionAndRotation(position, rotation);
        if (!c.arrived && elapsed >= c.duration)
        {
            c.arrived = true;
            c.land?.Invoke();
        }
        if (raw >= 1 && (!c.returnHome || returning)) carry = null;
    }

    static void Seat(ElectrochemicalPiece piece, Dock dock)
    {
        var socket = cell.sockets[(int)dock];
        cell.Guide(piece, socket);
        Move(piece.transform, PoseOf(socket.transform), .95f, () => {
            if (!cell.DockPiece(piece, socket))
                throw new InvalidOperationException("Falha de encaixe na gravação: " + dock);
        });
    }

    static ElectrochemicalPiece Part(PieceKind kind, Metal metal = Metal.None) =>
        cell.pieces.First(p => p.kind == kind && (kind == PieceKind.Bridge || p.metal == metal));

    static void Electrochemistry()
    {
        if (At(0)) {
            cell.ResetStation();
            Shot(new(-.36f,1.93f,-2.67f), new(-.42f,1.23f,.10f),
                "ELETROQUÍMICA · Pilha de zinco e cobre\nMonte as semicélulas, meça a tensão e ligue a lâmpada.");
        }
        if (At(3)) {
            Shot(new(-.70f,1.83f,-1.93f), new(-.88f,1.20f,.10f),
                "SEMICÉLULA A · Zinco\nEncaixe a placa de Zn e o cartucho de sulfato de zinco.");
            Seat(Part(PieceKind.Electrode, Metal.Zn), Dock.PlateA);
        }
        if (At(5)) Seat(Part(PieceKind.Cartridge, Metal.Zn), Dock.SaltA);
        if (At(7.5f)) {
            caption("SEMICÉLULA B · Cobre\nA segunda placa recebe seu eletrólito azul, o sulfato de cobre.");
            Seat(Part(PieceKind.Electrode, Metal.Cu), Dock.PlateB);
        }
        if (At(9.5f)) Seat(Part(PieceKind.Cartridge, Metal.Cu), Dock.SaltB);
        if (At(12)) {
            Shot(new(.02f,1.96f,-1.23f), new(0,1.17f,.08f),
                "CABOS · Do eletrodo ao medidor\nLigue o zinco ao borne preto e o cobre ao vermelho.");
            Seat(cell.plugs[0], Dock.TerminalA);
        }
        if (At(13.6f)) Seat(cell.plugs[1], Dock.Black);
        if (At(15.2f)) Seat(cell.plugs[2], Dock.TerminalB);
        if (At(16.8f)) Seat(cell.plugs[3], Dock.Red);
        if (At(19)) caption("CIRCUITO INCOMPLETO\nOs cabos estão conectados. O voltímetro ainda aguarda a ponte salina.");
        if (At(22)) {
            Seat(Part(PieceKind.Bridge), Dock.Bridge);
            caption("PONTE SALINA · KNO₃\nEncaixe a ponte entre as soluções e acompanhe o voltímetro.");
        }
        if (At(25.5f)) {
            Shot(new(0,1.73f,-.84f), new(0,1.43f,.29f),
                "MEDIDA · +1,10 V\nCom a carga aberta, já podemos medir a diferença de potencial.");
        }
        if (At(29)) {
            cell.load.value = true;
            cell.ToggleFlow();
            Shot(new(.10f,1.80f,-1.21f), new(.12f,1.24f,.02f),
                "CARGA FECHADA · Lâmpada acesa\nOs elétrons percorrem os fios e os íons atravessam a ponte.");
        }
        if (At(34)) {
            cell.reverse.value = true;
            caption("POLARIDADE · −1,10 V\nInverter a leitura muda o sinal. O zinco continua sendo o ânodo.");
        }
        if (At(38.5f)) {
            cell.consult.onClick.Invoke();
            Panel(cell.detailsPanel.transform, .91f, "CONSULTA · Reação da pilha\nO zinco sofre oxidação e os íons de cobre sofrem redução.");
        }
    }

    static SolutionTool Dispenser(ToolKind kind) => dispensers.First(x => x.kind == kind);

    static void Activate(SolutionTool tool)
    {
        ((IXRActivateInteractable)tool).OnActivated(new ActivateEventArgs { interactableObject = tool });
    }

    static void Dose(ToolKind kind, int vessel, bool stay = false)
    {
        var tool = Dispenser(kind);
        Quaternion rotation = tool.transform.rotation;
        if (kind == ToolKind.A) rotation = Quaternion.Euler(0,0,-67) * rotation;
        var offset = Quaternion.Inverse(tool.transform.rotation) * (tool.tip.position - tool.transform.position);
        var tip = solutions.mouths[vessel].position + Vector3.up * .06f;
        Move(tool.transform, new Pose(tip - rotation * offset, rotation), .83f, () => Activate(tool), !stay);
    }

    static void Solutions()
    {
        if (At(0))
            Shot(new(0,1.88f,-3.28f), new(0,1.47f,.31f),
                "SOLUÇÕES E pH · Duas bancadas\nPrepare uma solução, dilua uma alíquota e acompanhe uma titulação.");
        if (At(3)) {
            Shot(new(-1.53f,1.76f,-1.70f), new(-1.55f,1.53f,.32f),
                "PREPARO · Béquer A\nAdicione 25 mL de água. Em seguida, dose o cloreto de potássio.");
            Dose(ToolKind.Water, 0);
        }
        if (At(6)) Dose(ToolKind.KCl, 0);
        if (At(9)) {
            Dose(ToolKind.KCl, 0);
            caption("SATURAÇÃO · Segunda dose de KCl\nCompare a massa dissolvida com o sólido que fica no fundo.");
        }
        if (At(13)) {
            Shot(new(-1.47f,1.64f,-.97f), new(-1.52f,1.16f,.23f),
                "TRANSFERÊNCIA · De A para B\nIncline A e transfira 10 mL. O depósito permanece no primeiro béquer.");
            Dose(ToolKind.A, 1);
        }
        if (At(16.5f)) {
            Dose(ToolKind.Water, 1);
            caption("DILUIÇÃO · Béquer B\nAcrescente 25 mL de água à porção transferida.");
        }
        if (At(20)) {
            solutions.particleView.onClick.Invoke();
            Shot(new(-1.50f,1.94f,-.67f), new(-1.50f,1.94f,.95f),
                "COMPARAÇÃO · Concentração em g/L\nA lupa compara volumes iguais. A amostra B ficou mais diluída.");
        }
        if (At(25)) {
            Shot(new(1.55f,1.70f,-1.78f), new(1.53f,1.51f,.38f),
                "TITULAÇÃO · Mergulhe a sonda\nO pH inicial corresponde a 20 mL de ácido clorídrico.");
            var probe = solutions.probe;
            Move(probe.transform, PoseOf(probe.probeStand.attachTransform), 1.15f);
        }
        if (At(29)) {
            Dose(ToolKind.Burette, 2, true);
            caption("MEDIÇÃO · Bureta com NaOH\nAdicione base em doses de 5 mL e acompanhe os pontos no gráfico.");
        }
        var burette = Dispenser(ToolKind.Burette);
        if (At(31.5f) || At(33.8f) || At(36)) Activate(burette);
        if (At(37.2f)) {
            Move(burette.transform, PoseOf(burette.home), .8f);
            solutions.ions.onClick.Invoke();
            Shot(new(1.5f,1.76f,-1.24f), new(1.50f,1.62f,.45f),
                "EQUIVALÊNCIA · pH 7\nCom 20 mL de base, o indicador fica verde. Observe a curva e a amostra.");
        }
        if (At(41.5f)) {
            Dose(ToolKind.Pipette, 2);
            caption("APÓS A EQUIVALÊNCIA · Mais 1 mL\nA pipeta adiciona base em excesso. Veja a mudança para azul.");
        }
        if (At(45)) {
            solutions.pause.onClick.Invoke();
            Shot(new(1.5f,1.91f,-.82f), new(1.50f,1.90f,.91f),
                "LEITURA PAUSADA · Curva e íons\nCompare o último ponto com a neutralização e identifique o íon em excesso.");
        }
    }

    static SeparationTool Apparatus(Instrument kind) => separation.tools.First(x => x.kind == kind);
    static void Mount(Instrument kind)
    {
        var tool = Apparatus(kind);
        Move(tool.transform, PoseOf(separation.socket.attachTransform), 1.1f, () => separation.Release(tool));
    }

    static void Separation()
    {
        if (At(0))
            Shot(new(.12f,1.84f,-2.71f), new(.12f,1.28f,.13f),
                "SEPARAÇÃO DE MISTURAS · Duas etapas\nComo recuperar a areia e a água de uma mistura que também contém sal?");
        if (At(3)) {
            separation.Choose(Mixture.SaltAndSand);
            if (separation.Modal) separation.Resolve(true);
            Shot(new(-.35f,1.82f,-1.42f), new(-.20f,1.20f,.19f),
                "AMOSTRA · Água, sal e areia\nEncaixe o filtro para separar primeiro a areia suspensa.");
            Mount(Instrument.Filter);
        }
        if (At(6)) {
            separation.hypotheses[0].onClick.Invoke();
            Panel(separation.operating.transform.parent, 1.02f,
                "PREVISÃO · Filtração\nRegistre o que passará pelo filtro. Depois, abra a alavanca.");
        }
        if (At(9.5f)) {
            separation.lever.value = true;
            Shot(new(-.28f,1.69f,-1.06f), new(-.14f,1.16f,.30f),
                "FILTRAÇÃO · Acompanhe a coleta\nA areia fica retida. A água e o sal dissolvido atravessam o filtro.");
        }
        if (At(14)) {
            separation.lever.value = false;
            caption("PAUSA · Compare os recipientes\nObserve o material retido e o líquido já coletado.");
        }
        if (At(17)) {
            separation.lever.value = true;
            caption("FLUXO RETOMADO\nA filtração prossegue a partir do volume que já foi coletado.");
        }
        if (At(25.5f)) {
            Panel(separation.operating.transform.parent, 1.02f,
                "RESULTADO · Primeira etapa\nA areia ficou no filtro. O filtrado ainda contém o sal dissolvido.");
        }
        if (At(29)) {
            if (!separation.Model.CanContinue)
                throw new InvalidOperationException("A filtração ainda não produziu filtrado para a destilação.");
            var filter = Apparatus(Instrument.Filter);
            separation.Take(filter);
            Move(filter.transform, PoseOf(filter.home), .8f);
            Shot(new(-.26f,1.77f,-1.35f), new(-.08f,1.23f,.27f),
                "SEGUNDA ETAPA · Troque o instrumento\nRetire o filtro e encaixe o condensador para recuperar a água.");
        }
        if (At(30.4f)) Mount(Instrument.Condenser);
        if (At(32.7f)) {
            separation.hypotheses[0].onClick.Invoke();
            separation.lever.value = true;
            caption("DESTILAÇÃO · Aquecimento e condensação\nA água evapora, condensa e é recolhida à direita.");
        }
        if (At(41)) {
            Shot(new(.46f,1.64f,-.91f), new(.17f,1.21f,.30f),
                "COLETA · Observe o destilado\nO sal fica na solução concentrada no balão.");
        }
        if (At(49.2f)) {
            Panel(separation.operating.transform.parent, 1.02f,
                "BALANÇO FINAL · Duas separações\nCompare a água recuperada, o sal no balão e a areia retida.");
        }
    }
}
