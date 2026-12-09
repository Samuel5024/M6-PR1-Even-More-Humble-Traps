using System;
using UnityEngine;
using UnityEngine.Serialization;

public class TrapBehaviour : MonoBehaviour
{
    [FormerlySerializedAs("trapType")] [SerializeField]
    private TrapTargetType trapTargetType;
    
    private Trap trap;

    private void Awake()
    {
        trap = new Trap();
    }
    private void OnTriggerEnter(Collider other)
    {
        var characterMover = other.GetComponent<ICharacterMover>();
        trap.HandleCharacterEntered(characterMover, trapTargetType);
    }
}

public class Trap
{
    public void HandleCharacterEntered(ICharacterMover characterMover, TrapTargetType trapTargetType)
    {
        if (characterMover.IsPlayer)
        {
            if (trapTargetType == TrapTargetType.Player)
                characterMover.Health--;
        }
        else
        {
            if (trapTargetType == TrapTargetType.Npc)
                characterMover.Health--;
        }
        
        characterMover.Health--;
    }
}

public enum TrapTargetType {Player, Npc}