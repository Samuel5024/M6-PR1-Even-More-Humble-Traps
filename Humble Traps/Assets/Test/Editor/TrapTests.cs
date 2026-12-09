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
        // characterMover.IsPlayer.Returns(true);
        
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
}
