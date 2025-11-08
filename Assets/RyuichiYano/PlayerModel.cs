using R3;

public class PlayerModel
{
    public ReactiveProperty<long> currentMoney { get; private set;} 
    
    public ReactiveProperty<int> currentTurn { get; private set;}
    
    public PlayerModel()
    {
        Initialize();
    }

    public long ChangeMoney(long money)
    {
        currentMoney.Value += money;
        return currentMoney.Value;
    }

    public void Initialize()
    {
        currentMoney = new ReactiveProperty<long>();
        currentTurn = new ReactiveProperty<int>();
        currentMoney.Value = PlayerInitParameter.InitMoney;
        currentTurn.Value = 0;
    }
}
