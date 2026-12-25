# Directionally Challenged

A Rain World mod by DannoBoy. Press a button and a faded V appears at that edge
of the screen, to point the other player the right way. It works while your
slugcat is dead.

- Four directions, each mappable to a keyboard key and a controller input
- In co-op, each player's arrows use their slugcat's color
- Defaults: `I` `J` `K` `L`, or the right stick

Arrows appear only on the computer running the mod: use it for couch co-op,
screen sharing or Steam Remote Play.

Made for Rain World v1.11.8. Still being tested; see [TEST_LATER.md](TEST_LATER.md).

## Build and install

Close the game, then run this in the repo folder:

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

It uses the C# compiler that comes with Windows and the libraries in your game
folder. If the game is not in the default Steam folder, add
`-Game "D:\path\to\Rain World"`.

Then enable the mod in the game's Remix menu.

## Publishing

See [WORKSHOP_UPLOAD_PLAN.md](WORKSHOP_UPLOAD_PLAN.md).

## License

[MIT](LICENSE)

## Tests

```powershell
powershell -ExecutionPolicy Bypass -File .\test.ps1
```

The tests run without the game. They cover arrow timing, fading, placement, which
player a press belongs to, and the mod's files (`modinfo.json`, thumbnail). They
do not cover drawing or controller input; use [TEST_LATER.md](TEST_LATER.md) for those.
