public interface ICharacterMover
{
    int Health { get; set; }
    bool IsPlayer { get; }
    float Speed { get; set; }
    bool HasProtection { get; set; }
    void Launch();
}