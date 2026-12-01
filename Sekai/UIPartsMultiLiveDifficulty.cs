// Sekai.UIPartsMultiLiveDifficulty
namespace Sekai;

class UIPartsMultiLiveDifficulty
{
    public UIPartsMultiLiveDifficulty()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void SetViewDifficulty(string difficulty, bool showIcon = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B13:
        if (x21 == 0) goto B10;
        System.String.ToUpper(/* … */);
        if (x22 == 0) goto B10;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B8;

    B15:
        if (w9 == 0) goto B18;

    B16:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B19;

    B6:
        return;

    B7:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B15;

    B8:
        if (x0 == 0) goto B10;
        UIPartsMusicDifficulty.Setup(/* … */);
        if (w9 != 0) goto B16;

    B18:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B19:
        if (x0 == 0) goto B10;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B10;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B10:
        UnresolvedCall();
    }

    public void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
