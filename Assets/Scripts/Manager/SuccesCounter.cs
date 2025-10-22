using UniRx;

public class SuccesCounter : SingletonMonoBehaviour<SuccesCounter>
{
    public IReadOnlyReactiveProperty<int> SuccesCount => _succesCount;
    private ReactiveProperty<int> _succesCount = new ReactiveProperty<int>();
    protected override void Awake()
    {
        if (CheckInstance() == false) return;
        _succesCount.Value = 0;
    }
    public void AddSuccesCount() => _succesCount.Value++;
}
