using System;
using UnityEngine;
using UnityEngine.Serialization;

public class TrapBehaviour : MonoBehaviour
{
    [FormerlySerializedAs("trapType")] [SerializeField]
    private TrapTargetType trapTargetType;
    [SerializeField]
    private TrapEffectType trapEffectType;
    
    private Trap trap;

    private void Awake()
    {
        trap = new Trap();
    }
    private void OnTriggerEnter(Collider other)
    {
        var characterMover = other.GetComponentInParent<ICharacterMover>();
        if (characterMover == null)
            return;

        trap.HandleCharacterEntered(characterMover, trapTargetType, trapEffectType);
    }

    private void OnTriggerExit(Collider other)
    {
        var characterMover = other.GetComponentInParent<ICharacterMover>();
        if (characterMover == null)
            return;

        trap.HandleCharacterExited(characterMover, trapTargetType, trapEffectType);
    }
}

public class Trap
{
    public void HandleCharacterEntered(ICharacterMover characterMover, TrapTargetType trapTargetType)
    {
        HandleCharacterEntered(characterMover, trapTargetType, TrapEffectType.Damage);
    }

    public void HandleCharacterEntered(ICharacterMover characterMover, TrapTargetType trapTargetType,
        TrapEffectType trapEffectType)
    {
        if (!IsTargetedCharacter(characterMover, trapTargetType))
            return;

        if (trapEffectType == TrapEffectType.Damage)
        {
            characterMover.Health--;
        }
        else
        {
            characterMover.Speed -= 4;
        }
    }

    public void HandleCharacterExited(ICharacterMover characterMover, TrapTargetType trapTargetType,
        TrapEffectType trapEffectType)
    {
        if (trapEffectType == TrapEffectType.Sticky && IsTargetedCharacter(characterMover, trapTargetType))
            characterMover.Speed += 4;
    }

    private static bool IsTargetedCharacter(ICharacterMover characterMover, TrapTargetType trapTargetType)
    {
        return characterMover.IsPlayer
            ? trapTargetType == TrapTargetType.Player
            : trapTargetType == TrapTargetType.Npc;
    }
}

public enum TrapTargetType {Player, Npc}
public enum TrapEffectType {Damage, Sticky}