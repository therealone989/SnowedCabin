using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHotbar : MonoBehaviour
{
    [Header("Hotbar Slots")]
    [SerializeField] private HotbarSlot[] slots = new HotbarSlot[6];

    [Header("Input")]
    [SerializeField] private InputActionReference[] slotInputs;
    public int SelectedSlot { get; private set; }

    public event Action OnSlotChanged;
    public event Action OnHotbarChanged;

    private void Awake()
    {
        for (int i = 0; i < slots.Length; i++)
        {
            if (slots[i] == null)
            {
                slots[i] = new HotbarSlot();
            }
        }
    }

    private void Start()
    {
        SelectSlot(0);
    }

    private void OnEnable()
    {
        foreach (InputActionReference input in slotInputs)
        {
            input.action.Enable();
        }
    }

    private void OnDisable()
    {
        foreach (InputActionReference input in slotInputs)
        {
            input.action.Disable();
        }
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;
        for (int i = 0; i < slotInputs.Length; i++)
        {
            if (slotInputs[i].action.WasPressedThisFrame())
            {
                SelectSlot(i);
            }
        }
    }

    public int AddItem(ItemData item, int amount = 1)
    {
        if (item == null || amount <= 0) return 0;

        int remainingAmount = amount;

        int maxStack = item.stackable
            ? Mathf.Max(1, item.maxStack)
            : 1;

        // 1. Vorhandene Stacks auff�llen
        if (item.stackable)
        {
            foreach (HotbarSlot slot in slots)
            {
                if (slot.item == item && slot.amount < maxStack)
                {
                    int freeSpace = maxStack - slot.amount;

                    int amountToAdd = Mathf.Min(
                        freeSpace, remainingAmount
                    );

                    slot.amount += amountToAdd;

                    remainingAmount -= amountToAdd;

                    if (remainingAmount <= 0) break;
                }
            }
        }

        // 2. Freie Slots suchen
        foreach (HotbarSlot slot in slots)
        {
            if (remainingAmount <= 0) break;

            if (slot.item == null || slot.amount <= 0)
            {
                int amountToAdd = Mathf.Min(
                    maxStack, remainingAmount
                );

                slot.item = item;
                slot.amount = amountToAdd;

                remainingAmount -= amountToAdd;
            }
        }

        int addedAmount = amount - remainingAmount;

        if (addedAmount > 0)
        {
            OnHotbarChanged?.Invoke();
        }

        return addedAmount;
    }

    public void SelectSlot(int index)
    {
        if (index < 0 || index >= slots.Length) return;

        SelectedSlot = index;

        OnSlotChanged?.Invoke();
    }

    public HotbarSlot GetSlot(int index)
    {
        return slots[index];
    }

    public ItemData GetSelectedItem()
    {
        return slots[SelectedSlot].item;
    }
    
    public bool RemoveSelectedItem(int amount = 1)
    {
        HotbarSlot slot = slots[SelectedSlot];

        if (slot.item == null || amount <= 0)
            return false;

        if (slot.amount < amount)
            return false;

        slot.amount -= amount;

        if (slot.amount <= 0)
        {
            slot.item = null;
            slot.amount = 0;
        }

        OnHotbarChanged?.Invoke();

        return true;
    }
}