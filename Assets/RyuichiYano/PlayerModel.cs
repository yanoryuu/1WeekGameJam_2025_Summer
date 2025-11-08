using R3;

public class PlayerModel
{
    public ReactiveProperty<int> currentMoney { get; private set;} 
    
    public ReactiveProperty<int> currentTurn { get; private set;}
    
    public PlayerModel()
    {
        Initialize();
    }

    public int ChangeMoney(int money)
    {
        currentMoney.Value += money;
        return money;
    }

    public void Initialize()
    {
        currentMoney = new ReactiveProperty<int>();
        currentTurn = new ReactiveProperty<int>();
        currentMoney.Value = PlayerInitParameter.InitMoney;
        currentTurn.Value = 0;
    }
}
