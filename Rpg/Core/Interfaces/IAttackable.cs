namespace RpgGame.Core.Interfaces;

/// <summary>
/// Entidades atacáveis no jogo (Player/Enemy).
/// </summary>
public interface IAttackable
{
    string Name { get; }
    Stats Stats { get; }
    void TakeDamage(int amount);
}