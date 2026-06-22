public interface IHealth
{
    public float GetCurrentValue();
    public float GetMinValue();
    public float GetMaxValue();
    public void UpdateValue(float addedValue);
    public void SetValue(float newValue);
}