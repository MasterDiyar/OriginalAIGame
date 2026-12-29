namespace ItsAllAI.scripts.units;

public interface IDamagable
{
    float Hp { get; set; }
    void TakeDamage(float damage);
    void Heal(float heal);
}