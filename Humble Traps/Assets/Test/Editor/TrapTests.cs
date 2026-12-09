using NSubstitute;
using NUnit.Framework;
using UnityEngine;

public class TrapTests
{
    [Test]
    public void PlayerEntering_PlayerTargetedTrap_ReducesHealthByOne()
    {
        Trap trap = new Trap();
        ICharacterMover characterMover = Substitute.For<ICharacterMover>();
        characterMover.IsPlayer.Returns(true);
        
        trap.HandleCharacterEntered(characterMover, TrapTargetType.Player);
        
        Assert.AreEqual(-1, characterMover.Health);
    }
    
    [Test]
    public void NpcEntering_NpcTargetedTrap_ReducesHealthByOne()
    {
        Trap trap = new Trap();
        ICharacterMover characterMover = Substitute.For<ICharacterMover>();
        trap.HandleCharacterEntered(characterMover, TrapTargetType.Npc);
        Assert.AreEqual(-1, characterMover.Health);
    }

    [Test]
    public void PlayerEntering_PlayerTargetedTrap_ReducesSpeedBy1()
    {
        Trap trap = new Trap();
        ICharacterMover characterMover = new TestCharacterMover { IsPlayer = true, Speed = 3 };

        trap.HandleCharacterEntered(characterMover, TrapTargetType.Player, TrapEffectType.Sticky);

        Assert.AreEqual(2, characterMover.Speed);
    }

    [Test]
    public void PlayerExiting_PlayerTargetedStickyTrap_RestoresSpeed()
    {
        Trap trap = new Trap();
        ICharacterMover characterMover = new TestCharacterMover { IsPlayer = true, Speed = 3 };

        trap.HandleCharacterEntered(characterMover, TrapTargetType.Player, TrapEffectType.Sticky);
        trap.HandleCharacterExited(characterMover, TrapTargetType.Player, TrapEffectType.Sticky);

        Assert.AreEqual(3, characterMover.Speed);
    }

    private class TestCharacterMover : ICharacterMover
    {
        public int Health { get; set; }
        public bool IsPlayer { get; set; }
        public float Speed { get; set; }
    }
}
