// Sekai.LotteryGame.LotteryResultView
namespace Sekai.LotteryGame;

class LotteryResultView
{
    public LotteryResultView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Setup(MasterOmikuji masterData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B9;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B69;
        System.String.Format(/* … */);
        if (x22 == 0) goto B69;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x21 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);

    B9:
        if (w8 == 0) goto B16;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B17;

    B11:
        if (w8 == 0) goto B21;

    B12:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B22;

    B13:
        if (w8 == 0) goto B26;

    B14:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B30;

    B16:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B11;

    B17:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x21 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w8 != 0) goto B12;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B22:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        AssetManager.LoadAssetBundle<object>(/* … */);
        if (x21 == 0) goto B69;
        UnityEngine.UI.Image.set_sprite(/* … */);
        if (w8 != 0) goto B14;

    B26:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B30;

    B27:
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        CallIndirect(x9);

    B30:
        UnresolvedCall();
        if (x19 == 0) goto B69;
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B69;
        if (w8 == 0) goto B70;
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B70;
        UnresolvedCall();
        CallConstructor<System.ValueTuple<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        // cmp w8, #2
        if (ArmCondition.LS) goto B70;
        UnresolvedCall();
        // cmp w8, #1
        if (ArmCondition.LT) goto B47;

    B37:
        if (x8 == 0) goto B69;
        // cmp w25, w9
        if (ArmCondition.GE) goto B47;
        if (x8 == 0) goto B69;
        if (x0 == 0) goto B69;
        CallIndirect(x9);
        if (x8 == 0) goto B69;
        // cmp w25, w9
        if (ArmCondition.HS) goto B70;
        if (x8 == 0) goto B69;
        // cmp w25, w9
        if (ArmCondition.HS) goto B70;
        if (x0 == 0) goto B69;
        CallIndirect(x9);
        // cmp w9, w8
        if (ArmCondition.LT) goto B37;

    B47:
        if (x8 == 0) goto B69;
        goto B75;

    B73:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w8 == 0) goto B84;
        UnitUtility.GetUnitColor(/* … */);
        if (x22 == 0) goto B69;

    B50:

    B51:
        CallIndirect(x9);

    B52:
        if (x8 == 0) goto B69;

    B75:
        // cmp x23, x9
        if (ArmCondition.GE) goto B85;
        if (w8 == 0) goto B57;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;
        goto B76;

    B57:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B52;

    B76:
        if ((w8 & (1UL << 0)) != 0) goto B78;
        UnresolvedCall();

    B78:
        CP.Extensions.StringExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B64;
        UnityEngine.ColorUtility.TryParseHtmlString(/* … */);
        if (w0 == 0) goto B64;
        if (x8 == 0) goto B69;
        // cmp x23, x9
        if (ArmCondition.HS) goto B70;
        if (x0 == 0) goto B69;
        goto B51;

    B64:
        if (x8 == 0) goto B69;
        // cmp x23, x9
        if (ArmCondition.HS) goto B70;
        if ((w8 & (1UL << 0)) != 0) goto B73;
        UnresolvedCall();
        goto B73;

    B84:
        UnresolvedCall();
        UnitUtility.GetUnitColor(/* … */);
        if (x22 != 0) goto B50;

    B69:
        UnresolvedCall();

    B85:
        return;

    B70:
        UnresolvedCall();
    }

    public void Teardown()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        AssetManager.Dispose(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        AssetManager.Dispose(/* … */);
        TailCall(Unresolved);

    B9:
        UnresolvedCall();
    }

}
