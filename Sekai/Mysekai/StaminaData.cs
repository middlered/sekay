// Sekai.Mysekai.StaminaData
namespace Sekai.Mysekai;

class StaminaData
{
    public StaminaData(int normal, int enhance, int boost)
    {
        return Result();
    }

    public bool get_IsEmptyStamina()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        if (ArmCondition.LE) goto B4;
        return Result();

    B4:
        // cmp w8, #1
        return Result();
    }

    public bool get_IsHasBoostStaminaOrEnhanceStamina()
    {
        // cmp w8, #0
        if (ArmCondition.LE) goto B2;
        return Result();

    B2:
        // cmp w8, #0
        return Result();
    }

    public int get_SumStamina()
    {
        return Result();
    }

    public static StaminaData get_Zero()
    {
        return Result();
    }

    public static StaminaData op_Addition(StaminaData a, StaminaData b)
    {
        return Result();
    }

    public static StaminaData op_Subtraction(StaminaData a, StaminaData b)
    {
        return Result();
    }

}
