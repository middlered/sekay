// Sekai.CustomProfile.HonorDeckContentView
namespace Sekai.CustomProfile;

class HonorDeckContentView
{
    public HonorDeckContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override void Release()
    {
        return;
    }

    public override void Setup(GetAnotherProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B23;
        if (x8 == 0) goto B22;
        if (x8 == 0) goto B7;
        if (x8 == 0) goto B23;
        Utility.UserDataUtility.IsOwnBlockedUser(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        HonorSettingEntrance.Setup(/* … */);
        if (x8 != 0) goto B12;
        goto B23;

    B10:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x22 == 0) goto B23;
        HonorSettingEntrance.Setup(/* … */);
        if (x8 == 0) goto B23;

    B12:
        goto B14;

    B13:
        if (x8 == 0) goto B23;

    B14:
        // cmp w20, w9
        if (ArmCondition.GE) goto B22;
        if (x0 == 0) goto B23;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x21 == 0) goto B23;
        // cmp w8, #1
        if (ArmCondition.LT) goto B13;

    B19:
        if (x0 == 0) goto B23;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B19;
        goto B13;

    B22:
        return;

    B23:
        UnresolvedCall();
    }

    public override void Setup(GetUserProfileResponse source)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B22;
        if (x8 == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        UserDataManager.GetHonorMissionMap(/* … */);
        if (x0 == 0) goto B22;
        _ = System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Values;
        System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        if (x23 == 0) goto B9;
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 != 0) goto B10;
        goto B22;

    B9:
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B22;

    B10:
        HonorSettingEntrance.Setup(/* … */);
        if (x8 == 0) goto B22;
        goto B13;

    B12:
        if (x8 == 0) goto B22;

    B13:
        // cmp w20, w9
        if (ArmCondition.GE) goto B21;
        if (x0 == 0) goto B22;
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (x21 == 0) goto B22;
        // cmp w8, #1
        if (ArmCondition.LT) goto B12;

    B18:
        if (x0 == 0) goto B22;
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp w22, w8
        if (ArmCondition.LT) goto B18;
        goto B12;

    B21:
        return;

    B22:
        UnresolvedCall();
    }

}
