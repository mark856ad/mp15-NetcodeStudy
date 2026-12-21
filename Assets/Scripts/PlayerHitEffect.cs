using UnityEngine;
using Unity.Netcode;
public class PlayerHitEffect : NetworkBehaviour
{
    [Rpc(SendTo.ClientsAndHost)]
    public void PlayEffectRpc()
    {
        // 파티클 / 렌더러
        // 코루틴 / 애니메이션
        
        Debug.Log($"{OwnerClientId}-{gameObject.name} : 피격, 효과 출력");
    }
}
