using System;
using System.Collections.Generic;

/// <summary>
/// Caretaker of the Memento pattern: keeps a snapshot of the wallet and inventory from before each purchase,
/// so purchases can be undone one by one, most recent first. It never looks inside the snapshots.
/// </summary>
public class PurchaseHistory
{
    private readonly Stack<Entry> entries = new();
    private readonly PlayerWallet wallet;
    private readonly PlayerInventory inventory;

    public PurchaseHistory(PlayerWallet wallet, PlayerInventory inventory)
    {
        this.wallet = wallet;
        this.inventory = inventory;
    }

    public event Action Changed;

    public bool CanUndo => entries.Count > 0;

    /// <summary>
    /// The item bought most recently that can still be undone, or null when there is nothing to undo.
    /// </summary>
    public CosmeticItem LastPurchase => CanUndo ? entries.Peek().Item : null;

    /// <summary>
    /// Snapshots the current state. Pass the result to Record once the purchase has gone through.
    /// </summary>
    public Entry Capture(CosmeticItem item) => new(item, wallet.CreateMemento(), inventory.CreateMemento());

    public void Record(Entry entry)
    {
        entries.Push(entry);
        Changed?.Invoke();
    }

    /// <summary>
    /// Puts the wallet and inventory back to how they were before the most recent purchase.
    /// </summary>
    public bool Undo()
    {
        if (!CanUndo)
            return false;

        var entry = entries.Pop();
        inventory.Restore(entry.Inventory);
        wallet.Restore(entry.Wallet);
        Changed?.Invoke();
        return true;
    }

    public class Entry
    {
        public Entry(CosmeticItem item, PlayerWallet.Memento wallet, PlayerInventory.Memento inventory)
        {
            Item = item;
            Wallet = wallet;
            Inventory = inventory;
        }

        public CosmeticItem Item { get; }
        public PlayerWallet.Memento Wallet { get; }
        public PlayerInventory.Memento Inventory { get; }
    }
}
