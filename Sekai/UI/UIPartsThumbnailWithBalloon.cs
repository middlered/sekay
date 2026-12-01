// Sekai.UI.UIPartsThumbnailWithBalloon
namespace Sekai.UI;

class UIPartsThumbnailWithBalloon
{
    public UIPartsThumbnailWithBalloon()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void OnClick()
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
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
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B43;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterCard(/* … */);
        if (x0 == 0) goto B51;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterGameCharacter(/* … */);
        if (x0 == 0) goto B51;
        _ = MasterGameCharacter.FullName;
        System.String.Concat(/* … */);
        goto B45;

    B10:
        if (x8 == 0) goto B43;
        System.String.op_Equality(/* … */);
        if (w0 == 0) goto B15;
        if (w8 != 0) goto B44;
        UnresolvedCall();

    B44:
        WordingManager.Get(/* … */);
        System.String.Concat(/* … */);

    B45:

    B51:
        if (x19 == 0) goto B43;
        if (x0 == 0) goto B43;
        UI.CustomTextMesh.SetText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B55;
        CallIndirect(x9);

    B55:
        UI.UIPartsCommonBalloon.SetCanvas(/* … */);
        if (x0 == 0) goto B43;
        UnityEngine.CanvasGroup.set_blocksRaycasts(/* … */);
        if (x0 == 0) goto B58;
        DG.Tweening.TweenExtensions.Kill(/* … */);

    B58:
        DG.Tweening.ShortcutExtensions46.DOFade(/* … */);
        UnresolvedCall();
        return;

    B15:
        if (x0 == 0) goto B43;
        _ = UserResource.ResourceType;
        // cmp w0, #5
        if (ArmCondition.NE) goto B25;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x8 == 0) goto B43;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterMusicVocal(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x20 == 0) goto B43;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMasterMusicAll(/* … */);
        if (x0 == 0) goto B43;
        if (x8 == 0) goto B43;
        goto B51;

    B25:
        if (x0 == 0) goto B43;
        _ = UserResource.ResourceType;
        // cmp w0, #0x27
        if (ArmCondition.NE) goto B49;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B43;
        MasterDataManager.GetMysekaiFixtures(/* … */);
        if (x0 == 0) goto B32;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B50;
        goto B50;

    B49:
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        goto B45;

    B32:

    B50:
        // cmp x8, #0
        goto B51;

    B43:
        UnresolvedCall();
    }

    public void SetBaloonPosition(Vector2 anchoredPosition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B6;
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        TailCall(UnityEngine.RectTransform.set_anchoredPosition);

    B6:
        UnresolvedCall();
    }

    public void SetSizeDelta(Vector2 size)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = UnityEngine.Component.transform;
        if (x0 == 0) goto B6;
        // cmp x9, x8
        if (ArmCondition.NE) goto B6;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x0 == 0) goto B6;
        TailCall(Sekai.UIPartsThumbnail.SetSizeDelta);

    B6:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if ((w19 & (1UL << 0)) == 0) goto B6;
        if (x20 == 0) goto B9;
        goto B8;

    B6:
        if (x20 == 0) goto B9;
        _ = UIPartsThumbnail.VisibleInnerText;

    B8:
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B9:
        UnresolvedCall();
    }

    public void Setup(UserResource userResource, string assetBundleName, string fileName, bool isForceShowInnerText = false)
    {
        if ((w8 & (1UL << 0)) != 0) goto B13;
        UnresolvedCall();
        UnresolvedCall();

    B13:
        UnresolvedCall();
        if (x0 == 0) goto B9;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        UnresolvedCall();
        if ((w19 & (1UL << 0)) == 0) goto B6;
        if (x20 == 0) goto B9;
        goto B8;

    B6:
        if (x20 == 0) goto B9;
        _ = UIPartsThumbnail.VisibleInnerText;

    B8:
        TailCall(Sekai.UIPartsThumbnail.set_VisibleInnerText);

    B9:
        UnresolvedCall();
    }

    public void SetupFontAsset()
    {
        if (x8 == 0) goto B3;
        if (x0 == 0) goto B3;
        TailCall(Sekai.UI.CustomTextMesh.SetDefaultFontDB);

    B3:
        UnresolvedCall();
    }

    public UIPartsThumbnail get_Thumbnail()
    {
        return Result();
    }

}
