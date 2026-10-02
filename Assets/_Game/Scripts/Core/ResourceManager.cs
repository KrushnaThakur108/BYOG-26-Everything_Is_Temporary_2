using UnityEngine;

public class ResourceManager : MonoBehaviour
{
    public GameState State { get; private set; }

    public void Initialize(GameState gameState)
    {
        State = gameState;
    }

    // ENERGY
    public bool CanSpendEnergy(int amount)
    {
        return State.energy >= amount;
    }

    public bool SpendEnergy(int amount)
    {
        if (!CanSpendEnergy(amount))
            return false;

        State.energy -= amount;
        return true;
    }

    public void AddEnergy(int amount)
    {
        State.energy = Mathf.Min(20, State.energy + amount);
    }

    // GOLD
    public void AddCarryingGold(int amount)
    {
        State.carryingGold += amount;
    }

    public bool DepositGold(int amount)
    {
        if (amount > State.carryingGold)
            return false;

        State.carryingGold -= amount;
        State.depositedGold += amount;

        return true;
    }

    // TIME
    public void AddTime(int minutes)
    {
        GameManager.Instance.GetComponent<TimeManager>().AdvanceTime(minutes);
    }

    //private void Start ()
    //{
    //    Debug.Log("Starting Energy: " + State.energy);
    //    Debug.Log("Starting Carrying Gold: " + State.carryingGold);
    //    Debug.Log("Starting Deposited Gold: " + State.depositedGold);

    //    SpendEnergy(2);
    //    Debug.Log("After spending 2 energy: " + State.energy);

    //    AddEnergy(4);
    //    Debug.Log("After restoring 4 energy: " + State.energy);

    //    AddCarryingGold(10);
    //    Debug.Log("Carrying Gold after finding 10: " + State.carryingGold);

    //    DepositGold(10);

    //    Debug.Log("Carrying Gold after deposit: " + State.carryingGold);
    //    Debug.Log("Deposited Gold after deposit: " + State.depositedGold);
    //}

}
