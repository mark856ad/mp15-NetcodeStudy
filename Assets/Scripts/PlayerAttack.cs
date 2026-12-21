using UnityEngine;
using Unity.Netcode;
using UnityEngine.InputSystem;

public class PlayerAttack : NetworkBehaviour
{
    [SerializeField] private float _fireCooldown;
    [SerializeField] private InputActionReference _attackAction;
    [SerializeField] private NetworkObject _projectilePrefab;
    [SerializeField] private Transform _muzzleTransform;
    public override void OnNetworkSpawn() => InitOwnerAttack();

    public override void OnNetworkDespawn() => ReleaseOwnerAttack();

    private float _nextFireTime;
    private void InitOwnerAttack()
    {
        if(!IsOwner) return;
        ActivateInputActions();
        BindInputEvents();
    }

    private void ReleaseOwnerAttack()
    {
        if(!IsOwner) return;
        DeactivateInputActions();
        UnbindInputEvents();
    }
    private void ActivateInputActions()
    {
        _attackAction.action.Enable();
    }

    private void DeactivateInputActions()
    {
        _attackAction.action.Disable();
    }

    private void BindInputEvents()
    {
        _attackAction.action.performed += HandleAttack;
    }

    private void UnbindInputEvents()
    {
        _attackAction.action.performed -= HandleAttack;
    }
    
    // 서버에서만 발사체를 생성하는 조건 ← 중요한 판정을 거를 때
    // 키 입력에 대한 반응이되, 로직은 서버에서 처리
    private void HandleAttack(InputAction.CallbackContext context)
    {
        FireRpc(_muzzleTransform.forward);
    }
    [Rpc(SendTo.Server, InvokePermission = RpcInvokePermission.Owner)]
    private void FireRpc(Vector3 direction)
    {
        //연사 제한에 걸리면 발사 불가
        if(!TryUseCooldown()) return;
        SpawnProjectile(direction);
    }

    private void SpawnProjectile(Vector3 direction)
    {
        //NetworkObject projectile = Instantiate(_projectilePrefab, direction, Quaternion.identity);
        //projectile.Spawn();

        NetworkObject projectile = _projectilePrefab.InstantiateAndSpawn(NetworkManager
            ,NetworkManager.ServerClientId,
            false,
            false,
            false,
            _muzzleTransform.position,
            Quaternion.LookRotation(direction));
        //projectile.GetComponent<프로젝타일>().초기화. 이동~~~
        
        projectile.GetComponent<Projectile>().Init(OwnerClientId);
    }
    private bool TryUseCooldown()
    {
        if (Time.deltaTime <_nextFireTime) return false;
        _nextFireTime = Time.deltaTime * _fireCooldown;
        return true;
    }
}

