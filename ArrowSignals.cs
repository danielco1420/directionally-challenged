using System;
using BepInEx;
using Menu.Remix.MixedUI;
using Rewired;
using UnityEngine;

namespace ArrowSignals
{
    [BepInPlugin(Id, "Directionally Challenged", "1.3.0")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Id = "directionallychallenged"; // must match modinfo.json; never change once published

        const float HoldTime = 0.6f;   // seconds at full strength after the button is let go
        const float FadeTime = 0.5f;   // seconds to fade out after that
        const float MaxAlpha = 0.55f;  // how solid the arrow gets (0 to 1)
        const float HalfWidth = 130f;  // half the width of the V
        const float Depth = 42f;       // how far the point sticks out from the two ends
        const float Thickness = 6f;    // thickness of the line
        const float EdgeGap = 25f;     // space between the point and the screen edge

        const float StackSpacing = 18f; // space between arrows pointing the same way

        // Indexed by direction, then player.
        readonly TriangleMesh[,] arrows = new TriangleMesh[4, 4];
        readonly float[,] timeLeft = new float[4, 4];
        readonly Color?[] colors = new Color?[4];
        static readonly Color Yellow = new Color(1f, 0.9f, 0.2f); // for a player not seen yet
        RainWorldGame lastGame;
        Options options;
        bool registered;

        public void OnEnable()
        {
            On.RainWorld.OnModsInit += OnModsInit;
            On.RainWorld.Update += OnUpdate;
        }

        void OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
        {
            orig(self);
            if (registered) return;
            registered = true;
            options = new Options();
            MachineConnector.SetRegisteredOI(Id, options);
        }

        // Runs every frame whatever is on screen, so it works when the slugcat is dead.
        void OnUpdate(On.RainWorld.orig_Update orig, RainWorld self)
        {
            orig(self);
            if (options == null) return;

            float width = self.options.ScreenSize.x;
            float height = self.options.ScreenSize.y;

            UpdateColors(self);
            int fallback = Logic.PlayerIndex(Options.PlayerNames, options.ColorOf.Value);

            // Order: up, right, down, left (clockwise).
            for (int dir = 0; dir < 4; dir++)
            {
                bool[] pressed = new bool[4]; // which players are pointing this way

                if (Input.GetKey(options.Keys[dir].Value))
                    pressed[KeyboardPlayer(self, fallback)] = true;

                string input = options.Pad[dir].Value;
                if (input != Options.None && ReInput.isReady)
                {
                    foreach (Joystick joystick in ReInput.controllers.Joysticks)
                    {
                        IGamepadTemplate pad = joystick.GetTemplate<IGamepadTemplate>();
                        if (pad != null && Read(pad, input))
                            pressed[ControllerPlayer(self, joystick, fallback)] = true;
                    }
                }

                int stacked = 0; // arrows already showing on this side
                for (int p = 0; p < 4; p++)
                {
                    timeLeft[dir, p] = Logic.Advance(timeLeft[dir, p], pressed[p], Time.unscaledDeltaTime, HoldTime, FadeTime);

                    TriangleMesh arrow = arrows[dir, p];
                    if (timeLeft[dir, p] <= 0f)
                    {
                        if (arrow != null) arrow.isVisible = false;
                        continue;
                    }
                    if (arrow == null) arrow = arrows[dir, p] = MakeArrow(dir * 90f);

                    arrow.isVisible = true;
                    if (arrow.container == null) Futile.stage.AddChild(arrow);
                    arrow.MoveToFront();
                    arrow.color = colors[p] ?? Yellow; // set before alpha, which is applied on top

                    // Extra arrows on the same side sit a little further in.
                    float gap = EdgeGap + stacked++ * StackSpacing;
                    float x, y;
                    Logic.Position(dir, width, height, gap, out x, out y);
                    arrow.x = x;
                    arrow.y = y;
                    arrow.alpha = Logic.Alpha(timeLeft[dir, p], FadeTime, MaxAlpha);
                }
            }
        }

        // Remembers each player's color while a game is running, and keeps it
        // afterwards so death and menu screens still use it.
        void UpdateColors(RainWorld self)
        {
            RainWorldGame game = self.processManager == null ? null : self.processManager.currentMainLoop as RainWorldGame;
            if (game == null) return;

            if (game != lastGame)
            {
                lastGame = game;
                Array.Clear(colors, 0, colors.Length);
            }

            foreach (AbstractCreature creature in game.Players)
            {
                Player player = creature.realizedCreature as Player;
                if (player == null) continue;

                int number = player.playerState.playerNumber;
                PlayerGraphics graphics = player.graphicsModule as PlayerGraphics;
                if (number >= 0 && number < 4 && graphics != null)
                    colors[number] = PlayerGraphics.SlugcatColor(graphics.CharacterForColor);
            }
        }

        // The first player in the game who plays on the keyboard.
        int KeyboardPlayer(RainWorld self, int fallback)
        {
            bool[] inGame = new bool[4], onGamepad = new bool[4];
            for (int p = 0; p < 4 && p < self.options.controls.Length; p++)
            {
                inGame[p] = colors[p] != null;
                onGamepad[p] = self.options.controls[p].gamePad;
            }
            return Logic.KeyboardPlayer(inGame, onGamepad, fallback);
        }

        // The player in the game who is using this controller. A spare controller
        // that no player is using gets the fallback color.
        int ControllerPlayer(RainWorld self, Joystick joystick, int fallback)
        {
            bool[] inGame = new bool[4], onGamepad = new bool[4], owns = new bool[4];
            for (int p = 0; p < 4 && p < self.options.controls.Length; p++)
            {
                global::Options.ControlSetup setup = self.options.controls[p];
                inGame[p] = colors[p] != null;
                onGamepad[p] = setup.gamePad;
                owns[p] = setup.player != null && setup.player.controllers.ContainsController(joystick);
            }
            return Logic.ControllerPlayer(inGame, onGamepad, owns, fallback);
        }

        static bool Read(IGamepadTemplate pad, string input)
        {
            const float Push = 0.6f; // how far a stick has to be pushed
            switch (input)
            {
                case "Right stick up": return pad.rightStick.value.y > Push;
                case "Right stick right": return pad.rightStick.value.x > Push;
                case "Right stick down": return pad.rightStick.value.y < -Push;
                case "Right stick left": return pad.rightStick.value.x < -Push;
                case "D-pad up": return pad.dPad.up.value;
                case "D-pad right": return pad.dPad.right.value;
                case "D-pad down": return pad.dPad.down.value;
                case "D-pad left": return pad.dPad.left.value;
                case "A / Cross": return pad.actionBottomRow1.value;
                case "B / Circle": return pad.actionBottomRow2.value;
                case "X / Square": return pad.actionTopRow1.value;
                case "Y / Triangle": return pad.actionTopRow2.value;
                case "Left bumper": return pad.leftShoulder1.value;
                case "Right bumper": return pad.rightShoulder1.value;
                case "Left trigger": return pad.leftShoulder2.value > 0.5f; // triggers are analog
                case "Right trigger": return pad.rightShoulder2.value > 0.5f;
                case "Left stick click": return pad.leftStick.press.value;
                case "Right stick click": return pad.rightStick.press.value;
                case "View / Share": return pad.center1.value;
                case "Menu / Options": return pad.center2.value;
                default: return false;
            }
        }

        // A thin, wide V whose point is at (0, 0) and faces up before rotation.
        static TriangleMesh MakeArrow(float rotation)
        {
            TriangleMesh.Triangle[] triangles =
            {
                new TriangleMesh.Triangle(0, 1, 4), // left arm
                new TriangleMesh.Triangle(0, 4, 3),
                new TriangleMesh.Triangle(0, 3, 5), // right arm
                new TriangleMesh.Triangle(0, 5, 2)
            };
            TriangleMesh mesh = new TriangleMesh("Futile_White", triangles, false, false);
            Vector2[] points =
            {
                new Vector2(0f, 0f), new Vector2(-HalfWidth, -Depth), new Vector2(HalfWidth, -Depth),
                new Vector2(0f, -Thickness),
                new Vector2(-HalfWidth, -Depth - Thickness), new Vector2(HalfWidth, -Depth - Thickness)
            };
            for (int i = 0; i < points.Length; i++) mesh.MoveVertice(i, points[i]);
            mesh.rotation = rotation;
            Futile.stage.AddChild(mesh);
            return mesh;
        }
    }

    public class Options : OptionInterface
    {
        public const string None = "None";

        static readonly string[] PadInputs =
        {
            None,
            "Right stick up", "Right stick right", "Right stick down", "Right stick left",
            "D-pad up", "D-pad right", "D-pad down", "D-pad left",
            "A / Cross", "B / Circle", "X / Square", "Y / Triangle",
            "Left bumper", "Right bumper", "Left trigger", "Right trigger",
            "Left stick click", "Right stick click", "View / Share", "Menu / Options"
        };

        public static readonly string[] PlayerNames = { "Player 1", "Player 2", "Player 3", "Player 4" };

        public readonly Configurable<string> ColorOf;
        public readonly Configurable<KeyCode>[] Keys;
        public readonly Configurable<string>[] Pad;

        public Options()
        {
            ColorOf = config.Bind("colorOf", "Player 1", (ConfigurableInfo)null);
            Keys = new[]
            {
                config.Bind("up", KeyCode.I, (ConfigurableInfo)null),
                config.Bind("right", KeyCode.L, (ConfigurableInfo)null),
                config.Bind("down", KeyCode.K, (ConfigurableInfo)null),
                config.Bind("left", KeyCode.J, (ConfigurableInfo)null)
            };
            Pad = new[]
            {
                config.Bind("padUp", "Right stick up", (ConfigurableInfo)null),
                config.Bind("padRight", "Right stick right", (ConfigurableInfo)null),
                config.Bind("padDown", "Right stick down", (ConfigurableInfo)null),
                config.Bind("padLeft", "Right stick left", (ConfigurableInfo)null)
            };
        }

        public override void Initialize()
        {
            base.Initialize();
            OpTab tab = new OpTab(this, "Arrows");
            Tabs = new[] { tab };
            tab.AddItems(
                new OpLabel(170f, 540f, "Directionally Challenged", true),
                new OpLabel(200f, 480f, "Keyboard", false),
                new OpLabel(390f, 480f, "Controller", false));
            string[] names = { "Up", "Right", "Down", "Left" };

            tab.AddItems(
                new OpLabel(80f, 165f, "Spare color", false),
                new OpComboBox(ColorOf, new Vector2(200f, 162f), 150f, PlayerNames));

            // Added bottom row first so an open dropdown draws over the rows below it.
            for (int i = 3; i >= 0; i--)
            {
                float y = 430f - i * 60f;
                tab.AddItems(
                    new OpLabel(80f, y + 5f, names[i] + " arrow", false),
                    new OpKeyBinder(Keys[i], new Vector2(200f, y), new Vector2(150f, 30f), false),
                    new OpComboBox(Pad[i], new Vector2(390f, y + 3f), 180f, PadInputs));
            }
        }
    }
}
