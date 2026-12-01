using UnityEngine;

public class PlayerHit : MonoBehaviour
{
    [SerializeField] float pickupScore = 50f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hazard"))
        {
            Haptics.Pulse();
            Sfx.Play("hit");
            GameManager.Instance.SetState(GameManager.State.Lost);
        }
        else if (other.CompareTag("Pickup"))
        {
            GameManager.Instance.AddScore(pickupScore);
            Sfx.Play("coin", 0.7f);
            if (Wallet.Instance != null) Wallet.Instance.Earn(Wallet.Instance.CoinValue);
            MissionManager.Instance?.Report(MissionType.Pickups);
            if (other.TryGetComponent(out Hazard h)) h.Despawn();
        }
    }
}