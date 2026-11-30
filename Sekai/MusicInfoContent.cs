// Sekai.MusicInfoContent
namespace Sekai;

class MusicInfoContent
{
    public MusicInfoContent()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B6;
        TailCall(Unresolved);

    B6:
        UnresolvedCall();
    }

    private float GetMarqueeTargetWidthOverwrite(RectTransform marqueeTarget)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        UnityEngine.Component.GetComponent<__Il2CppFullySharedGenericType>(/* … */);
        if (w8 == 0) goto B6;
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B7;

    B5:
        return Result();

    B6:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B5;

    B7:
        if (x19 == 0) goto B9;
        CallIndirect(x9);
        return Result();

    B9:
        UnresolvedCall();
    }

    public void SetMusicData(MasterMusicAll musicAll, int vocalId)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x22 == 0) goto B8;
        if (x20 == 0) goto B8;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<MasterMusicVocalModel>(/* … */);
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        MusicUtility.GetVocalText(/* … */);
        if (x8 == 0) goto B8;
        _ = MasterMusicAll.ArtistName;
        MusicInfoContent.SetupMusicInfo(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(MasterMusicAll musicAll, int vocalId)
    {
        TailCall(Sekai.MusicInfoContent.SetMusicData);
    }

    public void Setup(MusicInfoContent.ViewData viewData)
    {
        if (x1 == 0) goto B8;
        MusicInfoContent.SetupMusicInfo(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x21 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x21 == 0) goto B8;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B8;
        _ = UnityEngine.Component.gameObject;
        CP.Extensions.StringExtensions.IsNullOrEmpty(/* … */);
        if (x20 == 0) goto B8;
        TailCall(UnityEngine.GameObject.SetActive);

    B8:
        UnresolvedCall();
    }

    public void SetupEmpty()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        TailCall(Sekai.MusicInfoContent.SetupMusicInfo);
    }

    private void SetupMusicInfo(string title, string vocalName, string artistName)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B14;
        UI.CustomTextMesh.SetText(/* … */);
        _ = UnityEngine.Component.transform;
        if (w8 == 0) goto B9;
        if (x20 == 0) goto B10;

    B7:
        // cmp x9, x8
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 != 0) goto B11;
        goto B14;

    B9:
        UnresolvedCall();
        if (x20 != 0) goto B7;

    B10:
        UnityEngine.UI.LayoutRebuilder.ForceRebuildLayoutImmediate(/* … */);
        if (x0 == 0) goto B14;

    B11:
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B14;
        UI.UIPartsMarquee.Init(/* … */);
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.UIPartsMarquee.Init);

    B14:
        UnresolvedCall();
    }

}
