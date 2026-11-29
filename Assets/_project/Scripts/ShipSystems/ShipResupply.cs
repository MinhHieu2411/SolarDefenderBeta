
using UnityEngine;

public class ShipResupply : MonoBehaviour
{
    ShipController _shipController;

    private void Awake()
    {
        _shipController = GetComponent<ShipController>();
    }

    public void Resupply()
    {
        if (_shipController == null) return;

        _shipController.Resupply();
    }
}
