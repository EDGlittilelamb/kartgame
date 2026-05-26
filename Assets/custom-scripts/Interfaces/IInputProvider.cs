public interface IInputProvider
{
    float HorizontalInput { get; }
    float VerticalInput { get; }
    void UpdateInput();
}
