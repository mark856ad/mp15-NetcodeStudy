using System;
using System.Collections;
using UnityEngine;
using Unity.Netcode;
public class Projectile : NetworkBehaviour
{
    [SerializeField] private float _speed;
    [SerializeField] private float _lifeTime;
    [SerializeField] private int _damage;

    private ulong _shooterClientID;

    private void OnTriggerEnter(Collider other) => TryHit(other);
    public override void OnNetworkSpawn() => StartLifeTime();
    private void Update() => MoveForward();
    public override void OnNetworkDespawn()
    {
        
    }

    public void Init(ulong shooterId)
    {
        _shooterClientID = shooterId;
    }

    private void TryHit(Collider other)
    {
        if(!IsServer || !IsSpawned) return;
        if(other.isTrigger) return;
        if (other.TryGetComponent(out PlayerStats stats))
        {
            if(stats.OwnerClientId == _shooterClientID) return;
            stats.TakeDamage(_damage);
            Debug.Log($"{_shooterClientID} 공격 => {stats.OwnerClientId}");
            // 피격효과 출력
            other.GetComponent<PlayerHitEffect>().PlayEffectRpc();
        }
        NetworkObject.Despawn();
    }

    private void MoveForward()
    {
        if(!IsServer) return;
        transform.position += transform.forward * _speed * Time.deltaTime;
    }

    private void StartLifeTime()
    {
        if(!IsServer) return;
        // 코루틴으로 일정 시간 이후 파괴
        StartCoroutine(DespawnAfterLifeTime());
    }
    
    private IEnumerator DespawnAfterLifeTime()
    {
        yield return new WaitForSeconds(_lifeTime);
        if(!IsSpawned) yield break;
        NetworkObject.Despawn();
    }
}
