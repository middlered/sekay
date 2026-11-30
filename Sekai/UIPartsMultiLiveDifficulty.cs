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

    public void SetViewDifficulty(string difficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B10;
        System.String.ToUpper(/* … */);
        if (x21 == 0) goto B10;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B8;

    B6:
        return;

    B7:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B6;

    B8:
        if (x0 == 0) goto B10;
        UIPartsMusicDifficulty.Setup(/* … */);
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
