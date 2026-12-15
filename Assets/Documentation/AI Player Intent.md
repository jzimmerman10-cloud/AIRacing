# Assignment 4: AI Player Intent

## Purpose

The supplied Assignment 4 project replaces Player 2 from the previous two-player hex-road game with an AI-controlled competitor.

This document describes the intended high-level behaviour of that AI player. It is provided to help you interpret whether the implemented State Machine makes reasonable decisions.

## Player 2 Goal

Player 2 has the same goal as the human player: reach its destination first.

Player 2 may use its modifications to improve its own position, make Player 1's position worse, achieve both at the same time, or preserve a modification by passing.

## Intended Strategic Behaviour

The AI should be capable of using the following strategies depending on the current game state:

- **Improve its own route:** Prefer a legal road modification that reduces the cost of Player 2's current route.
- **Interfere with Player 1:** Prefer a legal road modification that increases the cost of Player 1's current route while still leaving Player 1 with a valid path.
- **Balance both priorities:** Consider modifications that improve Player 2's route, interfere with Player 1's route, or accomplish both at the same time.
- **Pass:** Preserve a road modification when no useful legal modification is available or when spending a modification is not beneficial.

## Urgent Situations

The AI should respond to the current state of the race rather than treating every turn the same way.

When Player 1 is close to reaching its goal, Player 2 should prioritize **interfering with Player 1's route** rather than voluntarily giving up the opportunity to act.

When Player 2's route is significantly worse than Player 1's route, improving Player 2's own route is a reasonable priority.

When neither player requires an urgent response, the AI may consider the relative benefit of changing both routes or preserve its remaining modifications.
