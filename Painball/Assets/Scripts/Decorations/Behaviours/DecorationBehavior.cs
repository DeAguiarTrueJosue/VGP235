using UnityEngine;

public abstract class DecorationBehavior : MonoBehaviour
{
    protected DecorationBase decoBase;
    protected DecorationSO decoSO;
    protected virtual void Awake()
    {
        decoBase = GetComponentInParent<DecorationBase>();
        decoSO = decoBase.decoSO;
    }
}
