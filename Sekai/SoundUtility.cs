// Sekai.SoundUtility
namespace Sekai;

class SoundUtility
{
    static SoundUtility()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B5:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x19 == 0) goto B4;
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add(/* … */);
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public static void FadePlaySe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B26;
        UnresolvedCall();

    B26:
        if (x0 == 0) goto B19;
        System.String.Split(/* … */);
        if (x0 == 0) goto B19;
        // cmp w8, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B19;
        System.String.Trim(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B20;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B9:
        // cmp w9, #3
        if (ArmCondition.NE) goto B21;
        // cmp w8, #1
        if (ArmCondition.LS) goto B20;
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B29;
        // cmp w8, #2
        if (ArmCondition.LS) goto B20;
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        SoundManager.FadePlaySE(/* … */);
        return;

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();

    B21:
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B29:
        UnresolvedCall();
        UnresolvedCall();
        goto B23;

    B22:
        UnresolvedCall();
        UnresolvedCall();

    B23:
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void FadeSeVolume(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B25;
        UnresolvedCall();

    B25:
        if (x0 == 0) goto B18;
        System.String.Split(/* … */);
        if (x0 == 0) goto B18;
        // cmp w8, #1
        if (ArmCondition.LT) goto B27;

    B6:
        if (x0 == 0) goto B18;
        System.String.Trim(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B19;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B27:
        // cmp w8, #2
        if (ArmCondition.NE) goto B20;
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B28;
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B19;
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B21;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        SoundManager.FadeSEVolume(/* … */);
        return;

    B18:
        UnresolvedCall();

    B19:
        UnresolvedCall();

    B20:
        UnresolvedCall();
        UnresolvedCall();
        goto B22;

    B28:
        UnresolvedCall();
        UnresolvedCall();
        goto B22;

    B21:
        UnresolvedCall();
        UnresolvedCall();

    B22:
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static void FadeStopSe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B22;
        UnresolvedCall();

    B22:
        if (x0 == 0) goto B16;
        System.String.Split(/* … */);
        if (x0 == 0) goto B16;
        // cmp w8, #1
        if (ArmCondition.LT) goto B24;

    B6:
        if (x0 == 0) goto B16;
        System.String.Trim(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B17;
        UnresolvedCall();
        // cmp w22, w8
        if (ArmCondition.LT) goto B6;

    B24:
        // cmp w8, #1
        if (ArmCondition.NE) goto B15;
        System.Single.TryParse(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        SoundManager.FadeStopSE(/* … */);
        return;

    B16:
        UnresolvedCall();

    B17:
        UnresolvedCall();

    B15:
        UnresolvedCall();
        UnresolvedCall();
        goto B19;

    B18:
        UnresolvedCall();
        UnresolvedCall();

    B19:
        UnresolvedCall();
        CallConstructor<System.ArgumentException>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
    }

    public static uint PlayRandomSe(string input)
    {
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        if (x0 == 0) goto B12;
        System.String.Split(/* … */);
        if (x0 == 0) goto B12;
        // cmp w1, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B12;
        System.String.Trim(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B13;
        UnresolvedCall();
        // cmp w22, w1
        if (ArmCondition.LT) goto B6;

    B9:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B13;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B12;
        TailCall(Sekai.SoundManager.PlaySE);

    B12:
        UnresolvedCall();

    B13:
        UnresolvedCall();
    }

    public static uint PlayRandomSe3d(string input, Vector3 position)
    {
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();
        UnresolvedCall();

    B18:
        if (x0 == 0) goto B15;
        System.String.Split(/* … */);
        if (x0 == 0) goto B15;
        // cmp w1, #1
        if (ArmCondition.LT) goto B9;

    B6:
        if (x0 == 0) goto B15;
        System.String.Trim(/* … */);
        // cmp w22, w8
        if (ArmCondition.HS) goto B16;
        UnresolvedCall();
        // cmp w22, w1
        if (ArmCondition.LT) goto B6;

    B9:
        UnityEngine.Random.Range(/* … */);
        // cmp w0, w8
        if (ArmCondition.HS) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x8 == 0) goto B15;
        if (x20 == 0) goto B15;
        TailCall(Sekai.SoundManager.Play3DSE);

    B15:
        UnresolvedCall();

    B16:
        UnresolvedCall();
    }

    public static void SetupGlobalSeSettings(GlobalSeSettings settings)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #1
        if (ArmCondition.EQ) goto B18;
        if (w19 != 0) goto B12;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B16;
        UnresolvedCall();

    B16:
        if (x0 == 0) goto B13;
        TailCall(Unresolved);

    B18:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (w9 != 0) goto B20;
        UnresolvedCall();

    B20:
        if (x0 == 0) goto B13;
        TailCall(Unresolved);

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public static void StopSe(uint seId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        TailCall(Sekai.SoundManager.StopSE);

    B4:
        UnresolvedCall();
    }

}
