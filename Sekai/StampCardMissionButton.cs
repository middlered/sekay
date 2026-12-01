// Sekai.StampCardMissionButton
namespace Sekai;

class StampCardMissionButton
{
    public StampCardMissionButton()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void ChangeStatus(int progress, int missionTarget, bool isRecived)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (w22 == 0) goto B13;
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        goto B33;

    B13:
        // cmp w20, w21
        if (ArmCondition.LE) goto B17;
        if (w8 == 0) goto B29;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B30;
        goto B32;

    B17:
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B31;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B31;

    B33:
        UnityEngine.Behaviour.set_enabled(/* … */);
        if (w9 == 0) goto B35;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B27;
        goto B32;

    B35:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B27:
        PaletteUtility.GetColor(/* … */);
        if (x19 == 0) goto B31;

    B28:
        TailJumpIndirect(x2);

    B29:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B32;

    B30:
        PaletteUtility.GetColor(/* … */);
        if (x19 != 0) goto B28;

    B31:
        UnresolvedCall();

    B32:
        return;
    }

    public UniTask PlayAnimation()
    {
        // Async MoveNext: 1632 bytes, 100 blocks, 42 conditional branches.
        // Async call: Cysharp.Threading.Tasks.EnumeratorAsyncExtensions.GetAwaiter<__Il2CppFullySharedGenericType> x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Delay x1
        // Async call: System.Object..ctor x1
        // Async call: System.TimeSpan.FromSeconds x1
        // Generated implementations: 2, 1644 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void Setup(StampMissionData data, PanelMissionCompleteAnimation anim, Action<StampCardMissionButton> callBack)
    {
        // Generated implementations: 1, 40 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B11;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();
        StampCardMissionButton.UpdateView(/* … */);
        if (x8 == 0) goto B11;
        if (x0 == 0) goto B11;
        UnityEngine.Events.UnityEventBase.RemoveAllListeners(/* … */);
        if (x8 == 0) goto B11;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x19 == 0) goto B11;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B11:
        UnresolvedCall();
    }

    public void SetupRewardIcon(AssetBundleLoader loader, string assetBundleName)
    {
        if (x8 == 0) goto B5;
        // cmp w8, #1
        if (ArmCondition.NE) goto B4;
        if (x0 == 0) goto B5;
        TailCall(Sekai.StampCardCompleteMissionIcon.Setup);

    B4:
        return;

    B5:
        UnresolvedCall();
    }

    public void UpdateView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B7;
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetDefaultFontDB(/* … */);
        if (x8 == 0) goto B19;
        if (x0 == 0) goto B19;
        UI.CustomTextMesh.SetText(/* … */);

    B7:
        CP.GameObjectUtility.IsNull<object>(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B12;
        if (x0 == 0) goto B19;
        _ = StampMissionData.Progress;
        if (x0 == 0) goto B19;
        _ = StampMissionData.Requirement;
        if (x20 == 0) goto B19;
        CallIndirect(x9);

    B12:
        if (x0 == 0) goto B19;
        _ = StampMissionData.Progress;
        if (x0 == 0) goto B19;
        _ = StampMissionData.Requirement;
        if (x8 == 0) goto B19;
        StampCardMissionButton.ChangeStatus(/* … */);
        if (x8 == 0) goto B19;
        if (x9 == 0) goto B19;
        if (x0 == 0) goto B19;
        TailCall(UnityEngine.GameObject.SetActive);

    B19:
        UnresolvedCall();
    }

    public void UpdateView(StampMissionData data)
    {
        UnresolvedCall();
        TailCall(Sekai.StampCardMissionButton.UpdateView);
    }

    public bool get_IsPlayAnimation()
    {
        return Result();
    }

    public StampMissionData get_MissionData()
    {
        return Result();
    }

    private void set_IsPlayAnimation(bool value)
    {
        return;
    }

}
