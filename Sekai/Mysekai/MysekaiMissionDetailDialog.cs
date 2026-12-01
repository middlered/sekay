// Sekai.Mysekai.MysekaiMissionDetailDialog
namespace Sekai.Mysekai;

class MysekaiMissionDetailDialog
{
    public MysekaiMissionDetailDialog()
    {
        TailCall(Sekai.Common2ButtonDialog..ctor);
    }

    private void DoNextScreen(MenuScreenType type)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        _ = ScreenManager.Instance;
        if (x0 == 0) goto B6;

    B3:
        TailCall(Sekai.ScreenManager.PushUIScreen);

    B4:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        _ = ScreenManager.Instance;
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x9 == 0) goto B5;
        CallIndirect(x10);

    B5:
        TailJumpIndirect(x2);
    }

    private void OnSetupCell(ListViewItem item, int index)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x21 == 0) goto B5;
        // cmp w12, w11
        if (ArmCondition.HS) goto B8;

    B5:
        if (w8 == 0) goto B9;

    B6:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B10;

    B7:
        return;

    B8:
        // cmp x10, x9
        if (w8 != 0) goto B6;

    B9:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;

    B10:
        if (x0 == 0) goto B13;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x21 == 0) goto B13;
        Mysekai.MysekaiMissionRewardCell.Setup(/* … */);
        return;

    B13:
        UnresolvedCall();
    }

    private UniTask SetupContentElement(int baseHeight, int rewardCount)
    {
        // Async MoveNext: 1216 bytes, 85 blocks, 33 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.UI.ListView.SetContentFirstIndex x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
        // Generated implementations: 2, 1228 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetupInformation(MysekaiMissionViewData viewData, MasterMysekaiNormalMissionSheet sheet)
    {
        if ((w8 & (1UL << 0)) != 0) goto B29;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B29:
        UnresolvedCall();
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        Mysekai.MysekaiMissionUtility.ConvertRewardDataToDetailData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B31;
        UnresolvedCall();

    B31:
        WordingManager.Get(/* … */);
        if (x21 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        CallIndirect(x9);
        if (x0 == 0) goto B27;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B27;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x21 == 0) goto B27;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x20 == 0) goto B27;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B27;
        if ((w8 & (1UL << 0)) != 0) goto B33;
        UnresolvedCall();

    B33:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B27;
        UnresolvedCall();
        if (x8 == 0) goto B27;
        if (x0 == 0) goto B27;
        UI.ListView.CreateViewItem(/* … */);
        if (x20 == 0) goto B27;
        _ = UnityEngine.RectTransform.offsetMax;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public void SetupProgress(MysekaiMissionViewData viewData)
    {
        if ((w8 & (1UL << 0)) != 0) goto B31;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B31:
        UnresolvedCall();
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B28;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x8 == 0) goto B28;
        Mysekai.MysekaiMissionUtility.ConvertRewardDataToDetailData(/* … */);
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        // cmp w9, w21
        // cmp w9, #0
        CallIndirect(x9);
        UnresolvedCall();
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x20 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        if (x8 == 0) goto B28;
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UI.CustomTextMesh.SetText(/* … */);
        if (w8 != 0) goto B34;
        UnresolvedCall();

    B34:
        WordingManager.Get(/* … */);
        if (x20 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        CallIndirect(x9);
        if (x0 == 0) goto B28;
        _ = TMPro.TMP_Text.rectTransform;
        if (x0 == 0) goto B28;
        _ = UnityEngine.RectTransform.sizeDelta;
        if (x20 == 0) goto B28;
        UnityEngine.RectTransform.set_sizeDelta(/* … */);
        if (x8 == 0) goto B28;
        if ((w8 & (1UL << 0)) != 0) goto B36;
        UnresolvedCall();

    B36:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B28;
        UnresolvedCall();
        if (x8 == 0) goto B28;
        if (x0 == 0) goto B28;
        UI.ListView.CreateViewItem(/* … */);
        if (x20 == 0) goto B28;
        _ = UnityEngine.RectTransform.offsetMax;
        UnityEngine.RectTransform.set_offsetMax(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B28;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B28;
        // cmp x8, #0
        UnityEngine.GameObject.SetActive(/* … */);
        return;

    B28:
        UnresolvedCall();
    }

    public void SetupTransition()
    {
        TailCall(Unresolved);
    }

    public MysekaiMissionViewData get_ViewData()
    {
        return Result();
    }

    private void set_ViewData(MysekaiMissionViewData value)
    {
        TailCall(Unresolved);
    }

}
