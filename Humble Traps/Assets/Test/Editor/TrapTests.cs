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
    public void PlayerEntering_PlayerTargetedTrap_HalvesSpeed()
    {
        Trap trap = new Trap();
        ICharacterMover characterMover = new TestCharacterMover { IsPlayer = true, Speed = 3 };

        trap.HandleCharacterEntered(characterMover, TrapTargetType.Player, TrapEffectType.Sticky);

        Assert.AreEqual(1.5f, characterMover.Speed);
    }

    [Test]
    public void PlayerExiting_PlayerTargetedStickyTrap_RestoresSpeed()
    {
        Trap trap = new Trap();
        ICharacterMover characterMover = new TestCharacterMover { IsPlayer = true, Speed = 3 };

        trap.HandleCharacterEntered(characterMover, TrapTargetType.Player, TrapEffectType.Sticky);
        trap.HandleCharacterExited(characterMover, TrapTargetType.Player, TrapEffectType.Sticky);

        Assert.AreEqual(3f, characterMover.Speed);
    }

    [Test]
    public void UnprotectedPlayerEntering_LaunchTrap_LaunchesPlayer()
    {
        Trap trap = new Trap();
        TestCharacterMover characterMover = new TestCharacterMover { IsPlayer = true };

        trap.HandleCharacterEntered(characterMover, TrapTargetType.Player, TrapEffectType.Launch);

        Assert.AreEqual(1, characterMover.LaunchCount);
    }

    [Test]
    public void ProtectedPlayerEntering_LaunchTrap_DoesNotLaunchPlayer()
    {
        Trap trap = new Trap();
        TestCharacterMover characterMover = new TestCharacterMover { IsPlayer = true, HasProtection = true };

        trap.HandleCharacterEntered(characterMover, TrapTargetType.Player, TrapEffectType.Launch);

        Assert.AreEqual(0, characterMover.LaunchCount);
    }

    private class TestCharacterMover : ICharacterMover
    {
        public int Health { get; set; }
        public bool IsPlayer { get; set; }
        public float Speed { get; set; }
        public bool HasProtection { get; set; }
        public int LaunchCount { get; private set; }

        public void Launch()
        {
            LaunchCount++;
        }
    }
}
