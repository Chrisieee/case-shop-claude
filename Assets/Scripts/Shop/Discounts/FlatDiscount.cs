using UnityEngine;

/// <summary>
/// Takes a fixed amount of gems off the price.
/// </summary>
[CreateAssetMenu(fileName = "FlatDiscount", menuName = "Shop/Discounts/Flat Amount")]
public class FlatDiscount : DiscountStrategy
{
    [SerializeField, Min(0)] private int amount = 50;

    public override int Apply(int price) => Mathf.Max(0, price - amount);

    public override string Label => $"-{amount} gems";
}
