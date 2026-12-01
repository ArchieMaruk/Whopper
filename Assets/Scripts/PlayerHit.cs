using UnityEngine;

public class PlayerHit : MonoBehaviour
{
    [SerializeField] float pickupScore = 50f;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Hazard"))
        {
            // shield takes the hit: break the hazard and keep running
            if (PowerUps.Instance != null && PowerUps.Instance.TryAbsorbHit())
            {
                Haptics.Pulse();
                if (other.TryGetComponent(out Hazard hz)) hz.Despawn();
                return;
            }
            Haptics.Pulse();
            Sfx.Play("hit");
            GameManager.Instance.SetState(GameManager.State.Lost);
        }
        else if (other.CompareTag("Pickup"))
        {
            GameManager.Instance.AddScore(pickupScore);
            Sfx.Play("coin");
            if (Wallet.Instance != null) Wallet.Instance.Earn(Wallet.Instance.CoinValue);
            MissionManager.Instance?.Report(MissionType.Pickups);
            if (other.TryGetComponent(out Hazard h)) h.Despawn();
        }
    }
}