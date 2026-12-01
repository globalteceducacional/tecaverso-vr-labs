using System;
using System.IO;
using System.Linq;
using Tecaverso.Hub;
using Tecaverso.Labs.Chemistry.AtomicModels;
using Tecaverso.Labs.Chemistry.Electrochemistry;
using Tecaverso.Labs.Chemistry.MixtureSeparation;
using Tecaverso.Labs.Chemistry.PeriodicBonds;
using Tecaverso.Labs.Chemistry.Reactions;
using Tecaverso.Labs.Chemistry.Solutions;
using Unity.XR.CoreUtils;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Tecaverso.Editor
{
    // Runs the same solo navigation and exit controls available to the student.
    public static class ChemistryHubValidation
    {
        enum Step { Open, CheckRoom, MeasureSolution, CaptureCell, CheckReturn }
        const string Report = "Library/QA/chemistry-hub.txt";
        static HubCatalog.Content[] rooms;
        static int index, firstFrame;
        static Step step;
        static double since;
        static string runtimeError;

        [MenuItem("Tecaverso/Química/Verificar seis percursos pelo Hub em Play")]
        public static void Run()
        {
            if (!Application.isPlaying || SceneManager.GetActiveScene().name != "Hub")
                throw new InvalidOperationException("Entre em Play na cena Hub.");
            var catalog = AssetDatabase.LoadAssetAtPath<HubCatalog>("Assets/_Project/Hub/HubCatalog.asset");
            rooms = catalog.disciplines.Single(d => d.title == "Química").contents;
            if (rooms.Length != 6 || rooms.Select(r => r.scenePath).Distinct().Count() != 6 ||
                rooms.Any(r => !Application.CanStreamedLevelBeLoaded(r.scenePath)))
                throw new InvalidOperationException("Confira as seis cenas habilitadas no catálogo.");
            Directory.CreateDirectory(Path.GetDirectoryName(Report));
            File.WriteAllText(Report, "");
            index = 0;
            runtimeError = null;
            Application.logMessageReceived -= ObserveLog;
            Application.logMessageReceived += ObserveLog;
            Next(Step.Open);
            EditorApplication.update -= Tick;
            EditorApplication.update += Tick;
        }

        static void ObserveLog(string message, string stack, LogType type)
        {
            if (type == LogType.Error || type == LogType.Exception || type == LogType.Assert)
                runtimeError ??= message;
        }

        static void Next(Step value)
        {
            step = value;
            since = EditorApplication.timeSinceStartup;
            firstFrame = Time.frameCount;
        }

        static void Tick()
        {
            try
            {
                if (!Application.isPlaying) throw new InvalidOperationException("Play interrompido.");
                if (runtimeError != null) throw new InvalidOperationException(runtimeError);
                if (EditorApplication.timeSinceStartup - since > 120)
                    throw new TimeoutException(rooms[index].title + " · " + step);
                if (Time.frameCount - firstFrame < 4) return;
                var scene = SceneManager.GetActiveScene();
                if (step == Step.Open)
                {
                    var entry = Object.FindFirstObjectByType<HubEntryController>();
                    if (!entry || scene.name != "Hub") return;
                    entry.solo.onClick.Invoke();
                    var catalog = AssetDatabase.LoadAssetAtPath<HubCatalog>("Assets/_Project/Hub/HubCatalog.asset");
                    entry.menu.OpenDiscipline(Array.FindIndex(catalog.disciplines, d => d.title == "Química"));
                    entry.menu.SelectContent(index);
                    if (entry.menu.SelectedContent != rooms[index].title)
                        throw new InvalidOperationException("O cartão abriu outro conteúdo.");
                    entry.menu.LaunchSelected();
                    Next(Step.CheckRoom);
                }
                else if (step == Step.CheckRoom)
                {
                    if (scene.path != rooms[index].scenePath) return;
                    var transforms = scene.GetRootGameObjects().SelectMany(go => go.GetComponentsInChildren<Transform>(true));
                    if (transforms.Any(t => GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(t.gameObject) > 0) ||
                        Object.FindObjectsByType<XROrigin>(FindObjectsSortMode.None).Length != 1 || !Camera.main)
                        throw new InvalidOperationException("Confira o rig XR, a câmera e os scripts em " + scene.name);
                    CheckAndLeave(scene.name);
                    Next(scene.name switch {
                        "Electrochemistry" => Step.CaptureCell,
                        "SolutionsPH" => Step.MeasureSolution,
                        _ => Step.CheckReturn
                    });
                }
                else if (step == Step.MeasureSolution)
                {
                    var solution = Object.FindFirstObjectByType<SolutionsPHLab>();
                    if (!solution.titration.Immersed) return;
                    var burette = solution.GetComponentsInChildren<SolutionTool>().Single(t => t.kind == ToolKind.Burette);
                    burette.transform.position += solution.mouths[2].position + Vector3.up * .06f - burette.tip.position;
                    for (int i = 0; i < 4; i++)
                        if (!solution.Use(burette)) throw new InvalidOperationException("A bureta não dosou na amostra.");
                    burette.transform.SetPositionAndRotation(burette.home.position, burette.home.rotation);
                    if (Math.Abs(solution.titration.PH - 7) > .0001 || solution.titration.Curve.Count < 5)
                        throw new InvalidOperationException("A medição da equivalência não foi registrada.");
                    Canvas.ForceUpdateCanvases();
                    Capture("SolutionsPH-ph", new Vector3(1.5f, 1.64f, -2.35f), new Vector3(1.5f, 1.58f, .36f));
                    solution.back.onClick.Invoke();
                    solution.confirm.onClick.Invoke();
                    Next(Step.CheckReturn);
                }
                else if (step == Step.CaptureCell)
                {
                    // Cable geometry follows both plugs in LateUpdate, after a settled frame.
                    if (EditorApplication.timeSinceStartup - since < .4) return;
                    Capture("Electrochemistry-pilha", new Vector3(-.08f, 1.88f, -2.05f), new Vector3(0, 1.22f, .12f));
                    Object.FindFirstObjectByType<ElectrochemistryLab>().back.onClick.Invoke();
                    Next(Step.CheckReturn);
                }
                else if (scene.name == "Hub" && Object.FindFirstObjectByType<HubEntryController>())
                {
                    File.AppendAllText(Report, rooms[index].title + " · entrada, atividade, saída e retorno ao Hub OK\n");
                    if (++index < rooms.Length) Next(Step.Open);
                    else
                    {
                        EditorApplication.update -= Tick;
                        Application.logMessageReceived -= ObserveLog;
                        File.AppendAllText(Report, "6/6 OK\n");
                        Debug.Log("Química · seis percursos verificados.");
                    }
                }
            }
            catch (Exception ex)
            {
                EditorApplication.update -= Tick;
                Application.logMessageReceived -= ObserveLog;
                File.AppendAllText(Report, "FALHA · " + rooms[index].title + " · " + ex + "\n");
                Debug.LogException(ex);
            }
        }

        static void CheckAndLeave(string name)
        {
            if (name == "SolutionsPH")
            {
                Capture(name, new Vector3(0, 1.85f, -4.15f), new Vector3(0, 1.5f, .36f));
            }
            else if (name == "MixtureSeparation")
            {
                Capture(name, new Vector3(.15f, 1.65f, -3.45f), new Vector3(.15f, 1.28f, 0));
                Capture(name + "-encaixe", new Vector3(-.3f, 1.7f, -1.35f), new Vector3(-.14f, 1.22f, .31f));
            }
            switch (name)
            {
                case "AtomicModels":
                    var atom = Object.FindFirstObjectByType<AtomicModelsLab>();
                    atom.Change(0, 1);
                    atom.Change(2, 1);
                    atom.SetView(true);
                    if (!atom.cloud || atom.protons != 1 || atom.electrons != 1) throw new Exception("Montagem do hidrogênio.");
                    atom.Back();
                    break;
                case "PeriodicBonds":
                    var table = Object.FindFirstObjectByType<PeriodicTableExplorer>();
                    table.Select(92);
                    table.SetPage(1);
                    if (table.SelectedNumber != 92 || table.cubes.Length != 118) throw new Exception("Consulta do urânio.");
                    table.back.onClick.Invoke();
                    break;
                case "Reactions":
                    var bench = Object.FindFirstObjectByType<ReactionsBench>();
                    var reagents = bench.instruments.Where(t => !t.spoon && !t.indicator).ToArray();
                    if (reagents.Select(t => t.reagentId).Distinct().Count() != 12)
                        throw new Exception("Inventário de reagentes.");
                    bench.Dock(0, reagents.Single(t => t.reagentId == "hcl"));
                    bench.Dock(1, reagents.Single(t => t.reagentId == "naoh"));
                    bench.OpenSheet();
                    if (!bench.Model.Ready || !bench.SheetOpen) throw new Exception("Seleção A/B e consulta da bancada.");
                    bench.CloseSheet();
                    bench.back.onClick.Invoke();
                    if (bench.Modal) bench.confirm.onClick.Invoke();
                    break;
                case "SolutionsPH":
                    SolutionsPHValidation.Run();
                    var solution = Object.FindFirstObjectByType<SolutionsPHLab>();
                    var probe = solution.probe;
                    var dock = probe.probeStand.attachTransform;
                    probe.transform.SetPositionAndRotation(dock.position, dock.rotation);
                    probe.GetComponent<Rigidbody>().position = dock.position;
                    probe.GetComponent<Rigidbody>().rotation = dock.rotation;
                    break;
                case "Electrochemistry":
                    ElectrochemistryValidation.Run();
                    Capture("Electrochemistry", new Vector3(0, 2f, -3.45f), new Vector3(-.32f, 1.14f, .05f));
                    ElectrochemistryValidation.Demonstrate();
                    break;
                case "MixtureSeparation":
                    MixtureSeparationSightLines.CheckLabels();
                    MixtureSeparationValidation.CheckModel();
                    MixtureSeparationValidation.CheckPlay();
                    var mixtures = Object.FindFirstObjectByType<MixtureSeparationLab>();
                    mixtures.hub.onClick.Invoke();
                    if (mixtures.Modal) mixtures.confirm.onClick.Invoke();
                    break;
                default:
                    throw new InvalidOperationException("Falta o percurso de " + name);
            }
        }

        static void Capture(string name, Vector3 position, Vector3 target)
        {
            var go = new GameObject("Captura de revisão") { hideFlags = HideFlags.HideAndDontSave };
            var view = go.AddComponent<Camera>();
            view.CopyFrom(Camera.main);
            view.enabled = false;
            view.stereoTargetEye = StereoTargetEyeMask.None;
            view.transform.position = position;
            view.transform.LookAt(target);
            view.nearClipPlane = .03f;
            view.fieldOfView = 51;
            view.aspect = 1.6f;
            var active = RenderTexture.active;
            var texture = RenderTexture.GetTemporary(1280, 800, 24, RenderTextureFormat.ARGB32);
            var image = new Texture2D(1280, 800, TextureFormat.RGB24, false);
            try
            {
                view.targetTexture = texture;
                view.Render();
                RenderTexture.active = texture;
                image.ReadPixels(new Rect(0, 0, 1280, 800), 0, 0);
                image.Apply();
                var directory = Directory.CreateDirectory("GeneratedMedia/ChemistryReview");
                File.WriteAllBytes(Path.Combine(directory.FullName, name + ".png"), image.EncodeToPNG());
            }
            finally
            {
                view.targetTexture = null;
                RenderTexture.active = active;
                RenderTexture.ReleaseTemporary(texture);
                Object.DestroyImmediate(image);
                Object.DestroyImmediate(go);
            }
        }
    }
}
