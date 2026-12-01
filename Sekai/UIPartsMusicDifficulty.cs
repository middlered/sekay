// Sekai.UIPartsMusicDifficulty
namespace Sekai;

class UIPartsMusicDifficulty
{
    public UIPartsMusicDifficulty()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public virtual void Hide()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

    public void Setup(MusicDifficulty musicDifficulty)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        Extensions.MusicDifficultyExtensions.IsAppend(/* … */);
        if (w0 == 0) goto B6;
        if (x20 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B6:
        if (w8 != 0) goto B8;
        UnresolvedCall();

    B8:
        ColorUtility.GetDifficultyColor(/* … */);
        if (x20 == 0) goto B12;
        CallIndirect(x9);
        if (x0 == 0) goto B12;
        UI.CustomImage.SetActive(/* … */);
        if (x0 == 0) goto B12;
        TailCall(UnityEngine.GameObject.SetActive);

    B12:
        UnresolvedCall();
    }

    public void Setup(string musicDifficulty)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 != 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        System.Enum.TryParse<__Il2CppFullySharedGenericStructType>(/* … */);
        if (w0 == 0) goto B3;

    B6:
        UIPartsMusicDifficulty.Setup(/* … */);
        return;
    }

    public virtual void Show()
    {
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B2;
        TailCall(UnityEngine.GameObject.SetActive);

    B2:
        UnresolvedCall();
    }

}
