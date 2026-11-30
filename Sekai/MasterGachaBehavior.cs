// Sekai.MasterGachaBehavior
namespace Sekai;

class MasterGachaBehavior
{
    public MasterGachaBehavior()
    {
        TailCall(System.Object..ctor);
    }

    public bool IsAvailable()
    {
        // Generated implementations: 1, 44 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w20 == 0) goto B18;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B20;
        // cmp w8, #4
        if (ArmCondition.NE) goto B22;
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        _ = UserDataManager.UserColorfulPassV2;
        if (x0 == 0) goto B19;
        _ = UserColorfulPassV2.HasColorfulPass;
        if (w0 == 0) goto B19;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        if (w8 != 0) goto B12;
        UnresolvedCall();

    B12:
        if (x20 != 0) goto B16;
        if (w9 != 0) goto B15;
        UnresolvedCall();

    B15:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B16:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x0 == 0) goto B28;
        _ = UserGachaFreeResource.LastSpinAt;
        goto B31;

    B18:

    B19:
        return Result();

    B20:
        // cmp w8, #1
        if (ArmCondition.NE) goto B22;
        if (w8 == 0) goto B27;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B36;
        UserDataManager.GetGacha(/* … */);
        if (x0 == 0) goto B25;
        goto B26;

    B25:

    B26:
        // cmp w20, w8
        return Result();

    B27:
        GachaUtility.CanExecuteColorfulPassDailyFreeSpinGacha(/* … */);
        return Result();

    B28:
        if (w8 != 0) goto B30;
        UnresolvedCall();

    B30:

    B31:
        if (w8 != 0) goto B33;
        UnresolvedCall();

    B33:
        TimeUtility.GetNextChangeWeekDateTime(/* … */);
        TimeUtility.GetCurrentTime(/* … */);
        if (w8 != 0) goto B35;
        UnresolvedCall();

    B35:
        System.DateTime.op_LessThan(/* … */);
        return Result();

    B36:
        UnresolvedCall();
    }

    public bool IsExecutable()
    {
        if ((w8 & (1UL << 0)) == 0) goto B3;
        MasterGachaBehavior.IsAvailable(/* … */);
        if (w0 != 0) goto B4;

    B2:
        return Result();

    B3:
        UnresolvedCall();
        MasterGachaBehavior.IsAvailable(/* … */);
        if (w0 == 0) goto B2;

    B4:
        if ((w9 & (1UL << 0)) != 0) goto B7;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B8;
        goto B9;

    B7:
        if ((w9 & (1UL << 0)) != 0) goto B9;

    B8:
        UnresolvedCall();

    B9:
        UnresolvedCall();
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B11;
        UnresolvedCall();

    B11:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B13;
        goto B14;

    B13:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);

    B14:
        GachaUtility.GetHaveGachaResourceQuantity(/* … */);
        // cmp w0, w20
        return Result();
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnAfterDeserialize()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return;
    }

    private void MessagePack.IMessagePackSerializationCallbackReceiver.OnBeforeSerialize()
    {
        return;
    }

    public ResourceType get_CostResourceType()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B4;
        return Result();

    B4:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();
    }

    public GachaBehaviourType get_GachaBehaviourType()
    {
        return Result();
    }

    public GachaSpinnableType get_GachaSpinnableType()
    {
        return Result();
    }

    public ResourceCategory get_ResourceCategory()
    {
        return Result();
    }

    private void set_GachaBehaviourType(GachaBehaviourType value)
    {
        return;
    }

    private void set_GachaSpinnableType(GachaSpinnableType value)
    {
        return;
    }

    private void set_ResourceCategory(ResourceCategory value)
    {
        return;
    }

}
