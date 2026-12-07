# Fool Game

A single-player, 36-card game of throw-in Durak against a simple bot.

Open `Fool-CardGame` in **Unity 2020.1.17f1**, open `Assets/Scenes/SampleScene.unity`,
and press Play. Select **Start**. Tap or drag a highlighted card onto the table,
**Take** an uncovered attack, **Pass** when done attacking, or **Restart** at any time.

The low trump opens; the last stock card is the exposed trump. Additional attacks
must match a rank already on the table, capped by the defender's opening hand
and six cards. Successful defense switches turns, while picking up leaves the
same attacker. Refills go attacker first; a player wins by clearing their hand
once the stock is empty.

## Project map

- `Match`, `CardValue`, and `RoundPair` hold rules and state independently of Unity.
- `BotStrategy` finds the cheapest legal card without depending on the scene.
- `Deck` coordinates user/bot turns; `RoundView`, `Card` and `Table` render and handle input.
- `Assets/Tests/EditMode` covers dealing, trumps, role changes, and a full simulated game.

## Manual smoke check

1. Start and check visible trump, six cards per hand, hidden opponent cards, and 24 stock cards.
2. Tap a legal card or drag it into the table; drop another outside the table to confirm it returns.
3. Let the bot attack, then cover it or click Take. Play on until the stock is empty.
4. Check the game result and restart from both an active round and the end screen.

The original Unity version and scene/prefab asset IDs are retained. Legacy
generated caches already tracked in the initial repository were left untouched.
