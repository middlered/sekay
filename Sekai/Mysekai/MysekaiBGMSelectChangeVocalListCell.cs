// Sekai.Mysekai.MysekaiBGMSelectChangeVocalListCell
namespace Sekai.Mysekai;

class MysekaiBGMSelectChangeVocalListCell
{
    public MysekaiBGMSelectChangeVocalListCell()
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(FancyScrollView.FancyScrollRectCell<__Il2CppFullySharedGenericType>..ctor);
    }

    private void OnClickLock(MasterReleaseCondition releaseCondition)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B13;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B13;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x20 == 0) goto B13;
        _ = MasterReleaseCondition.ReleaseConditionType;
        // cmp w0, #3
        if (ArmCondition.NE) goto B7;
        goto B10;

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        WordingManager.Get(/* … */);

    B10:
        UnresolvedCall();
        CallConstructor<UI.UIPartsReleaseConditionsBalloon.ViewData>(/* … */);
        if (x0 == 0) goto B13;
        UI.UIPartsReleaseConditionsBalloon.Setup(/* … */);
        if (x0 == 0) goto B13;
        TailCall(Sekai.UI.UIPartsCommonBalloon.Show);

    B13:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);
        TailCall(Sekai.Extensions.ButtonExtensions.RemoveAllListeners);
    }

    private void SetVocalText(string vocalStr)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B14;
        if (x0 == 0) goto B14;
        _ = UI.CustomTextMesh.FontSize;
        if (x0 == 0) goto B14;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B14;
        _ = UnityEngine.RectTransform.rect;
        // fcmp s0, s2
        if (ArmCondition.LS) goto B11;
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        MusicUtility.ConvertNamesTextToMultiLineText(/* … */);
        if (x20 == 0) goto B14;
        goto B13;

    B11:
        if (x20 == 0) goto B14;

    B13:
        TailCall(Sekai.UI.CustomTextMesh.SetText);

    B14:
        UnresolvedCall();
    }

    public override void UpdateContent(MysekaiBGMSelectChangeVocalListCellData cellData)
    {
        // Generated implementations: 1, 32 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B16;
        UnresolvedCall();
        if (x19 == 0) goto B16;
        if (x0 == 0) goto B16;
        UI.CustomTextMesh.SetText(/* … */);
        Mysekai.MysekaiBGMSelectChangeVocalListCell.SetVocalText(/* … */);
        // cmp w8, #1
        if (ArmCondition.NE) goto B9;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        goto B20;

    B9:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B16;
        MasterDataManager.GetMasterReleaseCondition(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B16;
        UI.UIPartsCommonBalloon.Initialize(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B16;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B16;
        UnityEngine.GameObject.SetActive(/* … */);
        Extensions.ButtonExtensions.RemoveAllListeners(/* … */);

    B20:
        if (x0 == 0) goto B16;
        TailCall(UnityEngine.GameObject.SetActive);

    B16:
        UnresolvedCall();
    }

}
