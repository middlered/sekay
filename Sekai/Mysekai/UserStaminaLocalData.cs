// Sekai.Mysekai.UserStaminaLocalData
namespace Sekai.Mysekai;

class UserStaminaLocalData
{
    public UserStaminaLocalData()
    {
        TailCall(System.Object..ctor);
    }

    public void DecreaseStamina(int decreaseStamina)
    {
        if (ArmCondition.GT) goto B4;
        // cmp w9, #1
        if (ArmCondition.LT) goto B3;
        return;

    B3:

    B4:
        return;
    }

    public StaminaData GetStamina()
    {
        return Result();
    }

    public void UpdateStamina(int normalStamina, int enhanceStamina, int boostStamina)
    {
        return;
    }

}
