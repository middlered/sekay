// Sekai.Result.EventResultRewardPanelViewBase
namespace Sekai.Result;

class EventResultRewardPanelViewBase
{
    protected EventResultRewardPanelViewBase()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private Vector2 GetHoldedAspectScaleSize(CustomRawImage image)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B7;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B7;
        _ = UnityEngine.RectTransform.rect;
        _ = UnityEngine.RectTransform.rect;
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (x0 == 0) goto B7;
        CallIndirect(x9);
        if (w9 != 0) goto B13;
        UnresolvedCall();

    B13:
        TailCall(Sekai.UIUtility.GetHoldedAspectScaleSize);

    B7:
        UnresolvedCall();
    }

    private void SetupEventPointIconImage(CustomRawImage image, MasterEvent masterEvent, EventUtility.EventIconSize iconSize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        EventUtility.GetIconTexture(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (x20 == 0) goto B23;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        _ = UnityEngine.Component.transform;
        Result.EventResultRewardPanelViewBase.GetHoldedAspectScaleSize(/* … */);
        if (x19 == 0) goto B23;
        TailCall(UnityEngine.Transform.set_localScale);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        if (x21 == 0) goto B23;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetEventIconBundleName(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B19;
        if ((w8 & (1UL << 0)) == 0) goto B20;

    B13:
        if (w8 == 0) goto B21;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);
        return;

    B19:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B20:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B21:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B23:
        UnresolvedCall();
    }

    private void SetupIconTexture(MasterEvent masterEvent, Nullable<int> gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        Result.EventResultRewardPanelViewBase.SetupEventPointIconImage(/* … */);
        Result.EventResultRewardPanelViewBase.SetupEventPointIconImage(/* … */);
        EventUtility.GetIconTexture(/* … */);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B4:
        if (x0 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B45;
        CallIndirect(x9);
        goto B19;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B4;

    B8:
        if (x20 == 0) goto B45;
        if (w8 != 0) goto B11;
        UnresolvedCall();

    B11:
        AssetBundleNames.GetEventIconBundleName(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B37;
        if ((w8 & (1UL << 0)) == 0) goto B38;

    B13:
        if (w8 == 0) goto B39;

    B14:
        if ((w8 & (1UL << 0)) != 0) goto B16;

    B15:
        UnresolvedCall();

    B16:
        if (w8 != 0) goto B18;
        UnresolvedCall();

    B18:
        CP.LogUtility.LogError(/* … */);

    B19:
        EventUtility.GetIconTexture(/* … */);
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B26;

    B21:
        if (x0 == 0) goto B45;
        UnityEngine.UI.RawImage.set_texture(/* … */);
        if (x0 == 0) goto B45;
        _ = UnityEngine.Component.transform;
        Result.EventResultRewardPanelViewBase.GetHoldedAspectScaleSize(/* … */);
        if (x20 == 0) goto B45;
        UnityEngine.Transform.set_localScale(/* … */);
        return;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B21;

    B26:
        if (x20 == 0) goto B45;
        if (w9 != 0) goto B48;
        UnresolvedCall();

    B48:
        AssetBundleNames.GetEventIconBundleName(/* … */);
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B41;
        if ((w8 & (1UL << 0)) == 0) goto B42;

    B31:
        if (w8 == 0) goto B43;

    B32:
        if ((w8 & (1UL << 0)) != 0) goto B34;

    B33:
        UnresolvedCall();

    B34:
        if (w8 != 0) goto B50;
        UnresolvedCall();

    B50:
        CP.LogUtility.LogError(/* … */);
        return;

    B37:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B13;

    B38:
        UnresolvedCall();
        if (w8 != 0) goto B14;

    B39:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B15;
        goto B16;

    B41:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B31;

    B42:
        UnresolvedCall();
        if (w8 != 0) goto B32;

    B43:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B33;
        goto B34;

    B45:
        UnresolvedCall();
    }

    protected void SetupInternal(int getPoint, int totalPoint, int getBadge, int totalBadge, bool isInBreakTime, MasterEvent masterEvent, Nullable<int> gameCharacterId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B24;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B24:
        if (w22 == 0) goto B2;
        if (w8 != 0) goto B27;
        UnresolvedCall();

    B27:
        WordingManager.Get(/* … */);
        if (x0 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        goto B32;

    B2:
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B21;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B21;

    B32:
        CallIndirect(x9);
        if (w8 != 0) goto B5;
        UnresolvedCall();

    B5:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x22 == 0) goto B21;
        CallIndirect(x9);
        System.Int32.ToString(/* … */);
        if (x22 == 0) goto B21;
        CallIndirect(x9);
        if (x0 == 0) goto B21;
        _ = UI.CustomTextMesh.Text;
        if (x0 == 0) goto B21;
        // cmp w8, #5
        if (ArmCondition.GT) goto B17;
        if (x0 == 0) goto B21;
        _ = UI.CustomTextMesh.Text;
        if (x0 == 0) goto B21;
        // cmp w8, #6
        if (ArmCondition.GE) goto B17;
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (x0 == 0) goto B21;
        goto B20;

    B17:
        if (x0 == 0) goto B21;
        UI.CustomTextMesh.set_FontSize(/* … */);
        if (x0 == 0) goto B21;

    B20:
        UI.CustomTextMesh.set_FontSize(/* … */);
        Result.EventResultRewardPanelViewBase.SetupIconTexture(/* … */);
        return;

    B21:
        UnresolvedCall();
    }

}
