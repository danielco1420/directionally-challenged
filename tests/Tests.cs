using System;
using ArrowSignals;

static class Tests
{
    static int passed, failed;

    static void Check(string name, bool ok)
    {
        if (ok) passed++;
        else
        {
            failed++;
            Console.WriteLine("FAIL: " + name);
        }
    }

    static bool Near(float a, float b)
    {
        return Math.Abs(a - b) < 0.0001f;
    }

    static int Main()
    {
        Timing();
        Placement();
        Shape();
        Players();
        Console.WriteLine(passed + " passed, " + failed + " failed");
        return failed == 0 ? 0 : 1;
    }

    static void Timing()
    {
        Check("a press starts a full timer", Near(Logic.Advance(0f, true, 0.1f, 0.6f, 0.5f), 1.1f));
        Check("holding keeps the timer full", Near(Logic.Advance(0.2f, true, 0.1f, 0.6f, 0.5f), 1.1f));
        Check("letting go counts down", Near(Logic.Advance(1.1f, false, 0.1f, 0.6f, 0.5f), 1.0f));
        Check("a finished timer stays put", Near(Logic.Advance(0f, false, 0.1f, 0.6f, 0.5f), 0f));

        Check("full strength before the fade", Near(Logic.Alpha(1.1f, 0.5f, 0.55f), 0.55f));
        Check("half strength halfway through", Near(Logic.Alpha(0.25f, 0.5f, 0.55f), 0.275f));
        Check("gone when time is up", Near(Logic.Alpha(0f, 0.5f, 0.55f), 0f));
        Check("never below zero", Near(Logic.Alpha(-0.1f, 0.5f, 0.55f), 0f));
    }

    static void Placement()
    {
        CheckPosition("up is at the top", 0, 683f, 743f);
        CheckPosition("right is at the right", 1, 1341f, 384f);
        CheckPosition("down is at the bottom", 2, 683f, 25f);
        CheckPosition("left is at the left", 3, 25f, 384f);
    }

    static void CheckPosition(string name, int direction, float wantX, float wantY)
    {
        float x, y;
        Logic.Position(direction, 1366f, 768f, 25f, out x, out y);
        Check(name, Near(x, wantX) && Near(y, wantY));
    }

    // Both ends of each V must lie toward the middle of the screen from its point.
    static void Shape()
    {
        CheckTurn("up arrow ends hang below", 0, -130f, -42f);
        CheckTurn("right arrow ends sit to the left", 1, -42f, -130f);
        CheckTurn("down arrow ends sit above", 2, -130f, 42f);
        CheckTurn("left arrow ends sit to the right", 3, 42f, 130f);
    }

    static void CheckTurn(string name, int direction, float wantX, float wantY)
    {
        float x, y;
        Logic.Turn(direction, 130f, -42f, out x, out y);
        float otherX, otherY;
        Logic.Turn(direction, -130f, -42f, out otherX, out otherY);
        bool sideways = direction == 1 || direction == 3;
        Check(name, sideways
            ? Near(x, wantX) && Near(otherX, wantX) && Near(Math.Abs(y), 130f) && Near(y, -otherY)
            : Near(y, wantY) && Near(otherY, wantY) && Near(Math.Abs(x), 130f) && Near(x, -otherX));
    }

    static void Players()
    {
        string[] names = { "Player 1", "Player 2", "Player 3", "Player 4" };
        Check("a saved player name is found", Logic.PlayerIndex(names, "Player 3") == 2);
        Check("an unknown name means player 1", Logic.PlayerIndex(names, "nobody") == 0);

        bool[] two = { true, true, false, false };
        bool[] secondOnPad = { false, true, false, false };
        bool[] firstOnPad = { true, false, false, false };
        bool[] bothOnPad = { true, true, false, false };
        bool[] none = new bool[4];

        Check("keyboard goes to the keyboard player", Logic.KeyboardPlayer(two, firstOnPad, 3) == 1);
        Check("two keyboard players: the first wins", Logic.KeyboardPlayer(two, none, 3) == 0);
        Check("no keyboard player: spare color", Logic.KeyboardPlayer(two, bothOnPad, 3) == 3);
        Check("no game yet: spare color", Logic.KeyboardPlayer(none, none, 2) == 2);

        Check("controller goes to its owner", Logic.ControllerPlayer(two, bothOnPad, secondOnPad, 3) == 1);
        Check("spare controller: spare color", Logic.ControllerPlayer(two, bothOnPad, none, 3) == 3);
        Check("owner on keyboard: spare color", Logic.ControllerPlayer(two, none, secondOnPad, 3) == 3);
        Check("owner not in game: spare color", Logic.ControllerPlayer(none, bothOnPad, secondOnPad, 3) == 3);
    }
}
