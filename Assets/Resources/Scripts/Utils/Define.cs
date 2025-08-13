using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Define
{
    public enum WorldObject
    {
        Unknown,
        Player,
        Monster,
        Item,
    }
    public enum State
    {
        Die,
        Moving,
        Idle,
        Skill,
    }

    public enum UIEvent
    {
        Click,
        Drag,
    }

    public enum Scene
    {
        Unknown,
        LobbyScene,
        Game,
        EvoShooter,
    }

    public enum EvolutionState
    {
        Fish,
        Shark,
    }
}
