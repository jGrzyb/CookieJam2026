using UnityEngine;

public abstract class NoiseMaker : MonoBehaviour
{
    [SerializeField] protected float noiseRadius = 5f;
    private Collider2D[] noiseListeners = new Collider2D[16];
    private ContactFilter2D enemyContactFilter;

    protected virtual void Awake()
    {
        enemyContactFilter = new ContactFilter2D()
        {
            useLayerMask = true,
            layerMask = LayerMask.GetMask("Enemy")
        };
    }

    protected void NotifyEnemies(Vector2 position)
    {
        int colCount = Physics2D.OverlapCircle(position, noiseRadius, enemyContactFilter, noiseListeners);
        for (int i = 0; i < colCount; i++)
        {
            if (noiseListeners[i].TryGetComponent(out EnemyMovement enemyMovement))
            {
                enemyMovement.OnNoiseHeard(position);
            }
        }
    }
}
