// Sekai.MasterOneTimeBehavior
namespace Sekai;

class MasterOneTimeBehavior
{
    public MasterOneTimeBehavior()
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

    public bool get_IsReleased()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UserDataManager.GetReleaseCondition(/* … */);
        if (x0 == 0) goto B5;
        return Result();

    B5:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        UserDataManager.GetReleaseCondition(/* … */);
        // cmp x0, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public OneTimeBehaviorType get_OneTimeBehaviorType()
    {
        return Result();
    }

    private void set_OneTimeBehaviorType(OneTimeBehaviorType value)
    {
        return;
    }

}
