using System;
using System.Threading.Tasks;
using TMPro;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class NetworkStartUI : MonoBehaviour
{
    private const int MAX_CONNECTIONS = 3;
    private const string CONNECTION_TYPE = "dtls";
    [SerializeField] private TMP_InputField _joinCodeInput;
    [SerializeField] private Button _hostButton;
    [SerializeField] private Button _clientButton;
    private UnityTransport _transport;
    
    private void OnEnable() => BindButtonEvents();
    private void Start()
    {
        CacheComponents();
        BindNetworkEvents();
    } 
    private void OnDisable() => UnbindButtonEvents();
    private void OnDestroy() => UnbindNetworkEvents();

    private void BindButtonEvents()
    {
        _hostButton.onClick.AddListener(OnHostButtonClicked);
        _clientButton.onClick.AddListener(OnClientButtonClicked);
    }

    private void UnbindButtonEvents()
    {
        _hostButton.onClick.RemoveListener(OnHostButtonClicked);
        _clientButton.onClick.RemoveListener(OnClientButtonClicked);
    }

    private async void OnHostButtonClicked()
    {
        SetButtonInteractable(false);

        try
        {
            await SignInAsync();
            string joinCode = await StartHostWithRelayAsync();
            _joinCodeInput.text = $"join code: {joinCode}";
            HideStartButton();
            Debug.Log($"NetworkStartUI : 호스트 시작, 조인코드 - [{joinCode}]");
        }
        catch (ServicesInitializationException e)
        {
            // 프로젝트가 Unity Cloud / Service에 연결되지 않았을 때
            Debug.LogError($"NetworkStartUI : 서비스 초기화 실패 [{e.Message}]");
            SetButtonInteractable(true);
        }
        catch (RequestFailedException e)
        {
            Debug.LogError($"NetworkStartUI : 호스트 시작 실패 [{e.Message}]");
            SetButtonInteractable(true);
        }
    }

    private async void OnClientButtonClicked()
    {
        string joinCode = _joinCodeInput.text.Trim();
        if (string.IsNullOrEmpty(joinCode))
        {
            Debug.LogWarning($"참가 코드를 입력해야 함.");
            
        }
        
        SetButtonInteractable(false);

        try
        {
            await SignInAsync();
            await StartClientWithRelayAsync(joinCode);
            _joinCodeInput.text = $"join code: {joinCode}";
            HideStartButton();
        }
        catch(ServicesInitializationException e)
        {
            Debug.LogError($"NetworkStartUI : 서비스 초기화 실패");
        }
        catch(RelayServiceException e)
        {
            Debug.LogError($"NetworkStartUI : 시작 실패 [{e.Message}]");
            SetButtonInteractable(true);
        }
        catch(RequestFailedException e)
        {
            Debug.LogError($"NetworkStartUI : 클라이언트 시작 실패 [{e.Message}]");
            SetButtonInteractable(true);
        }
    }

    private async Task<string> StartHostWithRelayAsync()
    {
        Allocation allocation = await RelayService.Instance.CreateAllocationAsync(MAX_CONNECTIONS);
        string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);
        
        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation,CONNECTION_TYPE));
        NetworkManager.Singleton.StartHost();
        return joinCode;
    }

    private async Task StartClientWithRelayAsync(string joinCode)
    {
        JoinAllocation allocation = await RelayService.Instance.JoinAllocationAsync(joinCode);
        _transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation,CONNECTION_TYPE));
        NetworkManager.Singleton.StartClient();
    }
    private async Task SignInAsync()
    {
        if (UnityServices.State != ServicesInitializationState.Initialized)
        {
            await UnityServices.InitializeAsync();
        }
        
        if (!AuthenticationService.Instance.IsSignedIn)
        {
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
            Debug.Log($"NetworkStartUI : 로그인 완료 - [PlayerID : {AuthenticationService.Instance.PlayerId}");
        }
    }
    private void CacheComponents()
    {
        _transport = NetworkManager.Singleton.GetComponent<UnityTransport>();
    }

    private void SetButtonInteractable(bool isInteractable)
    {
        _hostButton.interactable = isInteractable;
        _clientButton.interactable = isInteractable;
    }

    private void HideStartButton()
    {
        _hostButton.gameObject.SetActive(false);
        _clientButton.gameObject.SetActive(false);
    }

    private void BindNetworkEvents()
    {
        NetworkManager.Singleton.OnConnectionEvent += HandleConnetionEvent;
    }

    private void UnbindNetworkEvents()
    {
        if (NetworkManager.Singleton == null) return;
        NetworkManager.Singleton.OnConnectionEvent -= HandleConnetionEvent;
    }

    private void HandleConnetionEvent(NetworkManager networkManager, ConnectionEventData eventData)
    {
        Debug.Log($"NetworkStartUI : 접속 - {eventData.EventType}, 클라이언트 {eventData.ClientId}");
    }
}















