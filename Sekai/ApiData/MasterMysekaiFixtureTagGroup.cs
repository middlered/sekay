// Sekai.ApiData.MasterMysekaiFixtureTagGroup
namespace Sekai.ApiData;

class MasterMysekaiFixtureTagGroup
{
    public MasterMysekaiFixtureTagGroup()
    {
        TailCall(System.Object..ctor);
    }

    public int[] GetFixtureTagIds()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B5;
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B5:
        if (w8 == 0) goto B8;
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B8:
        if (w8 == 0) goto B11;
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B11:
        if (w8 == 0) goto B14;
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B14:
        if (w8 == 0) goto B17;
        if (x20 == 0) goto B19;
        UnresolvedCall();
        goto B18;

    B17:
        if (x20 == 0) goto B19;

    B18:
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray(/* … */);
        return Result();

    B19:
        UnresolvedCall();
    }

    public string[] GetFixtureTagNames()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B24;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #2
        if (ArmCondition.LS) goto B24;
        // cmp w8, #3
        if (ArmCondition.EQ) goto B24;
        // cmp w8, #4
        if (ArmCondition.LS) goto B24;
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #1
        if (ArmCondition.LT) goto B21;
        if (x20 == 0) goto B17;
        goto B12;

    B27:
        // cmp x23, x8
        if (ArmCondition.GE) goto B21;

    B12:
        if (w21 == 0) goto B27;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        if (x0 == 0) goto B27;
        UnresolvedCall();
        goto B27;

    B28:
        // cmp x23, w8, sxtw
        if (ArmCondition.GE) goto B21;

    B17:
        if (w21 == 0) goto B28;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        if (x0 != 0) goto B23;
        goto B28;

    B21:
        if (x20 == 0) goto B23;
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
    }

    public MasterMysekaiFixtureTag[] GetFixtureTags()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (w8 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B6:
        if (w8 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B10:
        if (w8 == 0) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B14:
        if (w8 == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();

    B18:
        if (w8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B24;
        MasterDataManager.GetMysekaiFixtureTag(/* … */);
        if (x20 == 0) goto B24;
        UnresolvedCall();
        goto B23;

    B22:
        if (x20 == 0) goto B24;

    B23:
        TailCall(System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray);

    B24:
        UnresolvedCall();
    }

    public void OnAfterDeserialize()
    {
        return;
    }

    public void OnBeforeSerialize()
    {
        return;
    }

}
