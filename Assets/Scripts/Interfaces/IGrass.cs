public interface IGrass
{
    int Amount { get; }
    void OnMowing(int value);
    void OnGrassEnd();
    void SetAmount(int value);
}