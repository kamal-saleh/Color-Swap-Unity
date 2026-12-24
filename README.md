# Color Swap

A small colour-swap puzzle game built in Unity (C#). Two levels, drag-and-drop input, DOTween transitions.

## How it plays

Nodes on the board are joined by connections. Drag one node onto another to swap their colours. A connection is satisfied when the two nodes it joins end up with different colours. When every connection is satisfied, the level is solved and the result panel opens.

Levels: `Assets/Scenes/Level_1.unity` and `Assets/Scenes/Level_2.unity`.

## How it's built

- `Gameplay/SwapController` — validates a swap (only connected nodes can swap) and applies it.
- `Gameplay/CircleNode` — a node's colour and its base slot; DOTween tweens it back into place.
- `Gameplay/Connection` — an edge between two nodes; valid when their colours differ.
- `Core/LevelValidator` — checks every connection to decide whether the level is solved.
- `Input/DragHandler` — pointer drag input.
- `UI/ResultPanel` — the level-complete panel.

## Running it

Unity 6000.2.10f1 (Unity 6). Open the project, open `Level_1`, press Play.

## Notes

Personal prototype. Third-party packages: DOTween (Demigiant) and TextMesh Pro.
