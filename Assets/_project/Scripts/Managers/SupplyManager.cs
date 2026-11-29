using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SupplyManager : MonoBehaviour
{
    [Header("Supply Settings")]
    [SerializeField] float _supplyDuration = 5f;
    [SerializeField] float _completeMessageDuration = 2f;

    [Header("References")]
    [SerializeField] SupplyUI _supplyUI;

    HashSet<Collider> _playerColliders = new HashSet<Collider>();

    ShipResupply _currentPlayer;
    Coroutine _supplyCoroutine;

    bool _alreadySupplied;

    private void OnTriggerEnter(Collider other)
    {
        ShipResupply player =other.GetComponentInParent<ShipResupply>();

        if (player == null || !player.gameObject.CompareTag("Player"))return;
        _playerColliders.Add(other);
        _currentPlayer = player;
        if (_alreadySupplied)
        {
            return;
        }

        if (_supplyCoroutine == null)
        {
            _supplyCoroutine = StartCoroutine(SupplyRoutine());
        }
    }

    private void OnTriggerExit(Collider other)
    {
        ShipResupply player = other.GetComponentInParent<ShipResupply>();
        if (player == null || player != _currentPlayer) return;
        _playerColliders.Remove(other);

        if (_playerColliders.Count > 0) return;
        if (_supplyCoroutine != null)
        {
            StopCoroutine(_supplyCoroutine);
            _supplyCoroutine = null;
        }
        _supplyUI.Hide();
        _alreadySupplied = false;
        _currentPlayer = null;
    }

    IEnumerator SupplyRoutine()
    {

        if (_supplyUI == null)
        {
            _supplyCoroutine = null;
            yield break;
        }

        _supplyUI.Show();
        float timer = 0f;
        while (timer < _supplyDuration)
        {
            timer += Time.deltaTime;
            float progress = Mathf.Clamp01(timer / _supplyDuration);
            _supplyUI.UpdateProgress(progress);
            yield return null;
        }

        if (_currentPlayer != null && _playerColliders.Count > 0)
        {
            _currentPlayer.Resupply();
            _alreadySupplied = true;
            _supplyUI.Complete();
            yield return new WaitForSeconds(_completeMessageDuration);
        }
        _supplyUI.Hide();
        _supplyCoroutine = null;
    }
}