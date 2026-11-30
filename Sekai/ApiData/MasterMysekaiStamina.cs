// Sekai.ApiData.MasterMysekaiStamina
namespace Sekai.ApiData;

class MasterMysekaiStamina
{
    public MasterMysekaiStamina()
    {
        TailCall(System.Object..ctor);
    }

    public void OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

    public MysekaiStaminaType get_StaminaType()
    {
        return Result();
    }

    private void set_StaminaType(MysekaiStaminaType value)
    {
        return;
    }

}
