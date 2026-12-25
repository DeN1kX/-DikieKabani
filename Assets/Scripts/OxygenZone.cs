using UnityEngine;

public class OxygenZone : MonoBehaviour
{
    private PlayerCondition _playerCondition;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            _playerCondition = other.GetComponent<PlayerCondition>();
            _playerCondition.depletedZoneOxygen = true;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        _playerCondition.depletedZoneOxygen = false;
        _playerCondition = null;
    }
}
