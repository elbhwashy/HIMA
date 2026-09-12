using System.Collections.Generic;
using Unity.Collections;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : NetworkBehaviour
{
    [Header("Camera")]
    [SerializeField] private Camera playerCamera;

    [Header("Movement")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private float moveSpeed = 5f;

    [Header("Rotation")]
    [SerializeField] private InputActionReference lookAction;
    [SerializeField] private float rotationSensitivity = 0.2f;

    [Header("Material Change")]
    [SerializeField] private InputActionReference changeMaterialAction;
    [SerializeField] private Renderer playerRenderer;
    [SerializeField] private List<Material> materials = new List<Material>();

    [Header("Player Name")]
    [SerializeField] private TextMeshProUGUI playerNameText;

    private NetworkVariable<int> materialIndex = new NetworkVariable<int>(
        0,
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Server
    );

    private NetworkVariable<FixedString128Bytes> playerName = new NetworkVariable<FixedString128Bytes>(
        new FixedString128Bytes("Player"),
        NetworkVariableReadPermission.Everyone,
        NetworkVariableWritePermission.Owner
    );

    private void Start()
    {
        GameObject.FindGameObjectWithTag("Local Player")?.SetActive(false);
    }

    public override void OnNetworkSpawn()
    {
        materialIndex.OnValueChanged += OnMaterialChanged;
        playerName.OnValueChanged += OnPlayerNameChanged;

        ApplyMaterial(materialIndex.Value);

        if (IsOwner)
        {
            // Set player name based on host or client
            if (IsHost)
            {
                playerName.Value = new FixedString128Bytes("Host");
                gameObject.name = "Host";
            }
            else
            {
                string clientName = $"Client #{OwnerClientId}";
                playerName.Value = new FixedString128Bytes(clientName);
                gameObject.name = clientName;
            }

            moveAction.action.Enable();
            lookAction.action.Enable();
            changeMaterialAction.action.Enable();

            if (playerCamera != null)
                playerCamera.gameObject.SetActive(true);
        }
        else
        {
            if (playerCamera != null)
                playerCamera.gameObject.SetActive(false);
        }

        UpdatePlayerNameDisplay();
    }

    private void OnPlayerNameChanged(FixedString128Bytes previousValue, FixedString128Bytes newValue)
    {
        gameObject.name = newValue.ToString();
        UpdatePlayerNameDisplay();
    }

    private void UpdatePlayerNameDisplay()
    {
        if (playerNameText != null)
        {
            playerNameText.text = playerName.Value.ToString();
        }
    }

    private void Update()
    {
        if (!IsOwner)
            return;

        HandleMovement();
        HandleRotation();
        HandleMaterialInput();
    }

    private void HandleMovement()
    {
        Vector2 input = moveAction.action.ReadValue<Vector2>();

        Vector3 movement = transform.forward * input.y + transform.right * input.x;

        transform.position += movement * moveSpeed * Time.deltaTime;
    }

    private void HandleRotation()
    {
        if (!Input.GetMouseButton(1))
            return;

        Vector2 lookDelta = lookAction.action.ReadValue<Vector2>();

        float rotationAmount = lookDelta.x * rotationSensitivity;

        transform.Rotate(
            0f,
            rotationAmount,
            0f,
            Space.World
        );
    }

    private void HandleMaterialInput()
    {
        if (changeMaterialAction.action.WasPressedThisFrame())
        {
            ChangeMaterialRpc();
        }
    }

    [Rpc(SendTo.Server)]
    private void ChangeMaterialRpc()
    {
        if (materials == null || materials.Count == 0)
            return;

        int nextIndex = materialIndex.Value + 1;

        if (nextIndex >= materials.Count)
        {
            nextIndex = 0;
        }

        materialIndex.Value = nextIndex;
    }

    private void OnMaterialChanged(int previousValue, int newValue)
    {
        ApplyMaterial(newValue);
    }

    private void ApplyMaterial(int index)
    {
        if (playerRenderer == null)
            return;

        if (materials == null || materials.Count == 0)
            return;

        if (index < 0 || index >= materials.Count)
            return;

        playerRenderer.sharedMaterial = materials[index];
    }

    public override void OnNetworkDespawn()
    {
        materialIndex.OnValueChanged -= OnMaterialChanged;
        playerName.OnValueChanged -= OnPlayerNameChanged;

        if (IsOwner)
        {
            moveAction.action.Disable();
            lookAction.action.Disable();
            changeMaterialAction.action.Disable();
        }
    }
}