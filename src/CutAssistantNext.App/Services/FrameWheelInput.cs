namespace CutAssistantNext.App.Services;

internal sealed class FrameWheelInput
{
    private const int DeltaPerDetent = 120;
    private const int MaxPendingSteps = 4;
    private int _direction;
    private int _partialDelta;
    private int _pendingSteps;

    internal void Add(int delta)
    {
        if (delta == 0) return;
        var direction = Math.Sign(delta);
        if (direction != _direction) Clear();
        _direction = direction;
        var total = _partialDelta + Math.Abs((long)delta);
        _partialDelta = (int)(total % DeltaPerDetent);
        _pendingSteps = (int)Math.Min(MaxPendingSteps, _pendingSteps + total / DeltaPerDetent);
    }

    internal bool TryTake(out int direction)
    {
        direction = _direction;
        if (_pendingSteps == 0) return false;
        _pendingSteps--;
        return true;
    }

    internal void Clear() => _direction = _partialDelta = _pendingSteps = 0;
}
