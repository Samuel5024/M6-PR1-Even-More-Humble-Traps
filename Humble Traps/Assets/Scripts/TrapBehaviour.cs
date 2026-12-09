using System;
using System.Collections.Generic;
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
    private readonly Dictionary<ICharacterMover, float> stickyTrapSpeeds = new Dictionary<ICharacterMover, float>();

    public void HandleCharacterEntered(ICharacterMover characterMover, TrapTargetType trapTargetType)
    {
        HandleCharacterEntered(characterMover, trapTargetType, TrapEffectType.Damage);
    }

    public void HandleCharacterEntered(ICharacterMover characterMover, TrapTargetType trapTargetType,
        TrapEffectType trapEffectType)
    {
        if (!IsTargetedCharacter(characterMover, trapTargetType))
            return;

        switch (trapEffectType)
        {
            case TrapEffectType.Damage:
                characterMover.Health--;
                break;
            case TrapEffectType.Sticky:
                if (!stickyTrapSpeeds.ContainsKey(characterMover))
                {
                    stickyTrapSpeeds.Add(characterMover, characterMover.Speed);
                    characterMover.Speed *= 0.5f;
                }
                break;
            case TrapEffectType.Launch:
                if (!characterMover.HasProtection)
                    characterMover.Launch();
                break;
        }
    }

    public void HandleCharacterExited(ICharacterMover characterMover, TrapTargetType trapTargetType,
        TrapEffectType trapEffectType)
    {
        if (trapEffectType == TrapEffectType.Sticky
            && IsTargetedCharacter(characterMover, trapTargetType)
            && stickyTrapSpeeds.TryGetValue(characterMover, out var originalSpeed))
        {
            characterMover.Speed = originalSpeed;
            stickyTrapSpeeds.Remove(characterMover);
        }
    }

    private static bool IsTargetedCharacter(ICharacterMover characterMover, TrapTargetType trapTargetType)
    {
        return characterMover.IsPlayer
            ? trapTargetType == TrapTargetType.Player
            : trapTargetType == TrapTargetType.Npc;
    }
}

public enum TrapTargetType {Player, Npc}
public enum TrapEffectType {Damage, Sticky, Launch}