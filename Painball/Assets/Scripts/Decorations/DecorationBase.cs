using UnityEngine;

public class DecorationBase : MonoBehaviour
{
    public DecorationSO decoSO;
    public BoxCollider[] solidLimiters;
    public BoxCollider[] airLimiters;
    public GameObject placement;
    public bool CanPlace()
    {
        for (int i = 0; i < solidLimiters.Length; i++)
        {
            if (Physics.OverlapSphere(solidLimiters[i].transform.position, 0.25f, LayerMask.GetMask("Placement")).Length < 1)
            {
                Debug.Log("Solid -> Place");
                return false;
            }
            else if (Physics.OverlapSphere(solidLimiters[i].transform.position, 0.25f, LayerMask.GetMask("Wall")).Length > 0)
            {
                Debug.Log("Solid -> Wall");
                return false;
            }
            else if (Physics.OverlapSphere(solidLimiters[i].transform.position, 0.25f, LayerMask.GetMask("Air")).Length > 0)
            {
                Debug.Log("Solid -> Air");
                return false;
            }
            else if (Physics.OverlapSphere(solidLimiters[i].transform.position, 0.25f, LayerMask.GetMask("Solid")).Length > 1)
            {
                Debug.Log("Solid -> Solid");
                return false;
            }
        }

        for (int i = 0; i < airLimiters.Length; i++)
        {
            if (Physics.OverlapSphere(airLimiters[i].transform.position, 0.25f, LayerMask.GetMask("Wall")).Length > 0)
            {
                Debug.Log("Air -> Wall");
                return false;
            }
            else if (Physics.OverlapSphere(airLimiters[i].transform.position, 0.25f, LayerMask.GetMask("Solid")).Length > 0)
            {
                Debug.Log("Air -> Solid");
                return false;
            }
        }
        return true;
    }
}
