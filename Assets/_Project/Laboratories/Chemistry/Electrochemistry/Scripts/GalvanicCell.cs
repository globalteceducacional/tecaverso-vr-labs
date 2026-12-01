using System.Globalization;

namespace Tecaverso.Labs.Chemistry.Electrochemistry
{
    public enum Metal { None, Zn, Fe, Cu }
    public enum PieceKind { Electrode, Cartridge, Bridge, Plug }
    public enum Dock { PlateA, SaltA, PlateB, SaltB, Bridge, TerminalA, TerminalB, Black, Red }

    // The high-impedance meter is in parallel with the switchable load.
    public readonly struct CellReading
    {
        public readonly bool measurable, conducting, anodeAtA;
        public readonly int centivolts;
        public readonly string instruction;
        public CellReading(bool measurable, bool conducting, bool anodeAtA, int centivolts, string instruction)
        {
            this.measurable = measurable;
            this.conducting = conducting;
            this.anodeAtA = anodeAtA;
            this.centivolts = centivolts;
            this.instruction = instruction;
        }
        public string Display => measurable ? (centivolts / 100f).ToString("+0.00;−0.00;0.00", CultureInfo.GetCultureInfo("pt-BR")) + " V" : "— V";
    }

    public static class GalvanicCell
    {
        static int Potential(Metal metal) => metal == Metal.Cu ? 34 : metal == Metal.Fe ? -44 : -76;
        static CellReading Missing(string hint) => new CellReading(false, false, false, 0, hint);

        public static CellReading Evaluate(Metal a, Metal b, Metal solutionA, Metal solutionB, bool bridge,
            bool cablesComplete, bool loadClosed, bool redOnB, bool reversed)
        {
            if (a == Metal.None || b == Metal.None || solutionA == Metal.None || solutionB == Metal.None)
                return Missing("Encaixe um eletrodo e seu cartucho de sulfato em cada semicélula.");
            if (a != solutionA || b != solutionB)
                return Missing("Confira a correspondência entre as placas e os cartuchos.");
            if (!bridge) return Missing("Encaixe a ponte salina entre os recipientes.");
            if (!cablesComplete) return Missing("Ligue cada semicélula a um borne diferente usando os dois cabos.");
            int difference = Potential(b) - Potential(a);
            int signed = redOnB != reversed ? difference : -difference;
            bool running = loadClosed && difference != 0;
            string hint = difference == 0 ? "Semicélulas iguais. A diferença de potencial ideal é zero."
                : running ? "Circuito fechado. Observe a lâmpada e compare o sentido das cargas."
                : "A tensão aparece em circuito aberto. Feche a alavanca para acender a lâmpada.";
            return new CellReading(true, running, difference > 0, signed, hint);
        }

        // The two cable ends may be swapped or crossed independently.
        public static bool TryRoute(Dock? a, Dock? b, out bool stationRed, out bool terminalB)
        {
            stationRed = a == Dock.Red || b == Dock.Red;
            terminalB = a == Dock.TerminalB || b == Dock.TerminalB;
            return (stationRed || a == Dock.Black || b == Dock.Black) &&
                   (terminalB || a == Dock.TerminalA || b == Dock.TerminalA);
        }
    }
}
