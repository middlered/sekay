// Sekai.Mysekai.MysekaiMissionSheetCell
namespace Sekai.Mysekai;

class MysekaiMissionSheetCell
{
    public MysekaiMissionSheetCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    private void OnClickInfoButton()
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B6;
        goto B9;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B9;

    B6:
        ScreenManager.Show2ButtonDialog<object>(/* … */);
        if (x8 == 0) goto B9;
        if (x0 == 0) goto B9;
        TailCall(Sekai.Mysekai.MysekaiMissionDetailDialog.SetupInformation);

    B9:
        UnresolvedCall();
    }

    public void Setup(MysekaiMissionListViewData data)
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
        if (x21 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B46;
        CallIndirect(x9);
        if (x0 == 0) goto B46;
        _ = UnityEngine.UI.Graphic.rectTransform;
        if (x0 == 0) goto B46;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x22 == 0) goto B46;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        if (x0 == 0) goto B46;
        // cmp w8, #2
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action>(/* … */);
        Extensions.ButtonExtensions.RemoveAllAndAddListener(/* … */);
        if (x0 == 0) goto B46;
        UI.CustomTextMesh.SetActive(/* … */);
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        CP.GameObjectUtility.DestroyInTransform(/* … */);
        if (x8 == 0) goto B46;
        if (x8 == 0) goto B46;
        Mysekai.MysekaiMissionUtility.ConvertRewardDataToDetailData(/* … */);
        if (x0 == 0) goto B46;
        // cmp w8, #1
        if (ArmCondition.LT) goto B45;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        // cmp w8, #2
        if (ArmCondition.EQ) goto B25;
        // cmp w8, #1
        if (ArmCondition.EQ) goto B29;
        if (w8 != 0) goto B36;
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        Utility.ResourceBoxUtility.GetResourceName(/* … */);
        if (x22 == 0) goto B46;
        goto B32;

    B29:
        Utility.ResourceBoxUtility.CreateThumbnail(/* … */);
        if (x22 == 0) goto B46;
        if (x0 == 0) goto B46;
        goto B32;

    B25:
        if (x0 == 0) goto B46;
        _ = UnityEngine.Component.transform;
        Mysekai.MysekaiResourceUtility.CreatePlayerStatusThumbnail(/* … */);
        if (x22 == 0) goto B46;
        Mysekai.MysekaiResourceUtility.GetPlayerStatusWord(/* … */);
        if (x23 == 0) goto B46;

    B32:
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 == 0) goto B37;

    B33:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B38;

    B34:
        // cmp w8, #2
        if (ArmCondition.GE) goto B40;
        goto B45;

    B36:
        if (w8 != 0) goto B33;

    B37:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B34;

    B38:
        if (x21 == 0) goto B46;
        UIPartsThumbnail.Stretch(/* … */);
        // cmp w8, #2
        if (ArmCondition.LT) goto B45;

    B40:
        if (w8 != 0) goto B42;
        UnresolvedCall();

    B42:
        WordingManager.Get(/* … */);
        System.Int32.ToString(/* … */);
        System.String.Format(/* … */);
        if (x21 == 0) goto B46;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B46;
        UI.CustomTextMesh.SetActive(/* … */);

    B45:
        return;

    B46:
        UnresolvedCall();
    }

}
