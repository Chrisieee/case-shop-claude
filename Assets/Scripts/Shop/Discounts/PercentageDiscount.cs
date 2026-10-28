using UnityEngine;

/// <summary>
/// Takes a percentage off the price, rounded to the nearest gem.
/// </summary>
[CreateAssetMenu(fileName = "PercentageDiscount", menuName = "Shop/Discounts/Percentage")]
public class PercentageDiscount : DiscountStrategy
{
    [SerializeField, Range(0, 100)] private int percentage = 20;

    public override int Apply(int price) => Mathf.Max(0, Mathf.RoundToInt(price * (100 - percentage) / 100f));

    public override string Label => $"-{percentage}%";
}
