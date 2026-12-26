using System;

namespace Skyrill
{
    // A live game and a read-only input tour share Step, never the Run instance.
    // Keep fractional time and short taps between render frames. No engine API
    // is needed to test this adapter with different render cadences.
    public sealed class Playback
    {
        public readonly Run Player = new Run();
        public Run Demo { get; private set; }
        public int Index { get; private set; }
        public bool Held { get; private set; }
        public Keys Displayed { get; private set; }
        public Run Active { get { return Demo ?? Player; } }
        double fraction, savedFraction;
        Keys pending, savedPending;

        public void Toggle()
        {
            if (Demo == null) {
                savedFraction = fraction;
                savedPending = pending;
                Demo = new Run();
                pending = Keys.None;
                fraction = 0;
            } else {
                Demo = null;
                pending = savedPending;
                fraction = savedFraction;
            }
            Index = 0;
            Held = false;
            Displayed = Keys.None;
        }

        public bool LoseFocus()
        {
            if (Demo != null) {
                if (Demo.Finished) return false;
                Held = true;
                savedPending = Keys.None;
            } else {
                if (Player.Started && !Player.Finished) Player.Paused = true;
            }
            fraction = 0;
            pending = Keys.None;
            return true;
        }

        bool Next()
        {
            if (Demo == null || Index >= Tour.Demo.Length) return false;
            Displayed = Tour.Demo[Index++];
            Demo.Step(Displayed);
            return true;
        }

        // Pause and single-step are controls for the viewer. They are never
        // inserted in the tape, nor forwarded to the player's suspended run.
        public bool Advance(double delta, Keys held, Keys pressed, bool step = false)
        {
            if (Demo != null) {
                if ((pressed & Keys.Pause) != 0 && !Demo.Finished) {
                    Held = !Held;
                    fraction = 0;
                    return true;
                }
                if (Held) return step && Next();
                if (Demo.Finished) return false;
            } else {
                pending |= pressed;
            }
            if (delta < 0 || double.IsNaN(delta) || double.IsInfinity(delta)) return false;
            // The focus callback handles going away. Do not run through a
            // debugger/OS stall when the window becomes interactive again.
            if (delta > 1.0) return LoseFocus();
            fraction += delta * 60.0;
            int count = (int)Math.Floor(fraction + 1e-8);
            fraction -= count;
            if (count == 0) return false;
            for (int i=0; i<count; i++) {
                if (Demo != null) {
                    if (!Next()) break;
                } else {
                    Player.Step(held | pending);
                    pending = Keys.None;
                }
            }
            return true;
        }
    }
}
