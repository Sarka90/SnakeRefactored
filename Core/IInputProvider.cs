namespace SnakeRefactored.Core
{
    public interface IInputProvider
    {
        Direction GetMovementDirection(Direction currentDirection, int timeoutMilliseconds);
    }
}