using System;

namespace ArrowSignals
{
    // The rules behind the arrows. Nothing here touches the game, so it can be tested alone.
    public static class Logic
    {
        // Seconds of life an arrow has left after one frame.
        public static float Advance(float timeLeft, bool pressed, float deltaTime, float holdTime, float fadeTime)
        {
            if (pressed) return holdTime + fadeTime;
            return timeLeft > 0f ? timeLeft - deltaTime : timeLeft;
        }

        // Full strength until the last fadeTime seconds, then down to nothing.
        public static float Alpha(float timeLeft, float fadeTime, float maxAlpha)
        {
            return maxAlpha * Math.Max(0f, Math.Min(1f, timeLeft / fadeTime));
        }

        // Where the point of the arrow goes. Directions: 0 up, 1 right, 2 down, 3 left.
        public static void Position(int direction, float width, float height, float gap, out float x, out float y)
        {
            x = direction == 1 ? width - gap : direction == 3 ? gap : width / 2f;
            y = direction == 0 ? height - gap : direction == 2 ? gap : height / 2f;
        }

        // Turns a point drawn for the up arrow to face another direction (y counts upwards).
        public static void Turn(int direction, float x, float y, out float turnedX, out float turnedY)
        {
            turnedX = direction == 1 ? y : direction == 2 ? -x : direction == 3 ? -y : x;
            turnedY = direction == 1 ? -x : direction == 2 ? -y : direction == 3 ? x : y;
        }

        // The index of a name such as "Player 2", or 0 if it is not in the list.
        public static int PlayerIndex(string[] names, string name)
        {
            return Math.Max(0, Array.IndexOf(names, name));
        }

        // The first player in the game who is not on a gamepad.
        public static int KeyboardPlayer(bool[] inGame, bool[] onGamepad, int fallback)
        {
            for (int p = 0; p < inGame.Length; p++)
                if (inGame[p] && !onGamepad[p]) return p;
            return fallback;
        }

        // The player in the game who is using the controller that was pressed.
        public static int ControllerPlayer(bool[] inGame, bool[] onGamepad, bool[] ownsController, int fallback)
        {
            for (int p = 0; p < inGame.Length; p++)
                if (inGame[p] && onGamepad[p] && ownsController[p]) return p;
            return fallback;
        }
    }
}
