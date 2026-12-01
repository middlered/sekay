// Sekai.UIPartsGaugeExp
namespace Sekai;

class UIPartsGaugeExp
{
    public UIPartsGaugeExp()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UniTask IncreaseExpGaugeAsync(int from, int to, int max, string restWordingKey, UIPartsGaugeExp.EaseInfo easeInfo, CancellationToken token)
    {
        // Async MoveNext: 884 bytes, 43 blocks, 13 conditional branches.
        // Async call: DG.Tweening.DOVirtual.Float x1
        // Async call: DG.Tweening.TweenCallback<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: DG.Tweening.TweenSettingsExtensions.SetEase<object> x1
        // Async call: Sekai.TweenAwaiter.GetAwaiter x1
        // Async call: Sekai.TweenAwaiterExtention.ToAwaiter x1
        // Async call: System.Object..ctor x1
        // Generated implementations: 3, 984 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SetMaxLevelView()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x0 == 0) goto B14;
        CallIndirect(x9);
        if (w8 == 0) goto B7;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B5:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B5;

    B8:
        if (w8 == 0) goto B12;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B13;

    B10:
        if (x0 == 0) goto B14;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B12:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B10;

    B13:
        return;

    B14:
        UnresolvedCall();
    }

    public void Setup(int lvNow, int expNow, int lvMax, string levelType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterLevel(/* … */);
        // cmp w20, w19
        if (ArmCondition.GE) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        MasterDataManager.GetMasterLevel(/* … */);

    B6:
        if (x24 == 0) goto B11;
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        TailCall(Sekai.UIPartsGaugeExp.Setup);

    B11:
        UnresolvedCall();
    }

    public void Setup(int lvNow, int expNow, string levelType)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterLevel(/* … */);
        if (w8 == 0) goto B6;
        if (x24 != 0) goto B10;
        goto B7;

    B6:
        UnresolvedCall();
        if (x24 != 0) goto B10;

    B7:
        if (w9 != 0) goto B9;
        UnresolvedCall();

    B9:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B10:
        System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterLevel(/* … */);
        // cmp w23, w19
        if (ArmCondition.LE) goto B14;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B19;
        MasterDataManager.GetMasterLevel(/* … */);

    B14:
        if (x24 == 0) goto B19;
        if (x0 == 0) goto B19;
        if ((w8 & (1UL << 0)) != 0) goto B18;
        UnresolvedCall();

    B18:
        TailCall(Sekai.UIPartsGaugeExp.Setup);

    B19:
        UnresolvedCall();
    }

    public void Setup(int lvNow, int lvMax, int afterTotalExp, int expNeedNowLv, int expNeedNextLv)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIPartsGaugeExp.Setup);
    }

    public void Setup(int lvNow, int lvMax, int afterTotalExp, int expNeedNowLv, int expNeedNextLv, string restWordingKey)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w25, w24
        if (ArmCondition.NE) goto B8;
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (w8 == 0) goto B17;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B18;

    B6:
        if (x0 == 0) goto B36;
        TailCall(Sekai.UI.CustomText.SetWordingText);

    B8:
        if (x0 == 0) goto B36;
        CallIndirect(x9);
        if (w8 == 0) goto B21;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B22;

    B11:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B36;
        if (x0 == 0) goto B14;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B14:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        UI.CustomText.SetWordingText(/* … */);
        goto B35;

    B17:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B6;

    B18:
        if (w8 == 0) goto B25;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B26;
        goto B35;

    B21:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B11;

    B22:
        if (w8 == 0) goto B28;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B29;
        goto B35;

    B25:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B26:
        if (x0 == 0) goto B36;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B28:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B35;

    B29:
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B36;
        if (x0 == 0) goto B32;
        UnresolvedCall();
        if (x0 == 0) goto B38;

    B32:
        if (w8 == 0) goto B37;
        UnresolvedCall();
        if (x20 == 0) goto B36;
        UI.CustomTextMesh.SetWordingText(/* … */);

    B35:
        return;

    B36:
        UnresolvedCall();

    B37:
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
    }

    public UniTask SetupAsync(UIPartsGaugeExp.SetupData setupData, UIPartsGaugeExp.EaseInfo easeInfo, int afterLevel, Func<int, UIPartsGaugeExp.GaugeLevelData> getCurrentGaugeLevelData, Func<int, UIPartsGaugeExp.GaugeLevelData> getNextGaugeLevelData, Action<int> onRankUp, CancellationToken token)
    {
        // Async MoveNext: 1488 bytes, 88 blocks, 30 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x1
        // Async call: Sekai.UIPartsGaugeExp.IncreaseExpGaugeAsync x1
        // Async call: Sekai.UIPartsGaugeExp.SetMaxLevelView x2
        // Async call: Sekai.UIPartsGaugeExp.UpdateView x1
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        return Result();
    }

    public UniTask SetupAsync(UIPartsGaugeExp.SetupData setupData, UIPartsGaugeExp.EaseInfo easeInfo, string levelType, Action<int> onRankUp, CancellationToken token)
    {
        // Async MoveNext: 1196 bytes, 67 blocks, 26 conditional branches.
        // Async call: Sekai.LevelUtility.GetLvFromTotalExp x1
        // Async call: Sekai.UIPartsGaugeExp.SetupAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask SetupAsync(UpdateExpResult updateExpResult, UIPartsGaugeExp.EaseInfo easeInfo, string levelType, Action<int> onRankUp, CancellationToken token, string restWordingKey = "MSG_REST_VALUE")
    {
        // Async MoveNext: 1352 bytes, 76 blocks, 30 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.MasterDataManager.GetMasterLevel x1
        // Async call: Sekai.UIPartsGaugeExp.SetupAsync x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.Max<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x1
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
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
        return Result();
    }

    private void UpdateView(float currentPoint, float maxPoint, string restWordingKey, bool lvMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w21 == 0) goto B7;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B6:
        return;

    B7:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (x0 == 0) goto B22;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B15:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x21 == 0) goto B22;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B19:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (x20 == 0) goto B22;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public void UpdateView(int currentPoint, int maxPoint, bool lvMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();

    B5:
        TailCall(Sekai.UIPartsGaugeExp.UpdateView);
    }

    public void UpdateView(int currentPoint, int maxPoint, string restWordingKey, bool lvMax)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (w23 == 0) goto B7;
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (w8 == 0) goto B11;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B12;

    B6:
        return;

    B7:
        if (x0 == 0) goto B22;
        CallIndirect(x9);
        if (w8 == 0) goto B14;
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;
        goto B15;

    B11:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B12:
        if (x0 == 0) goto B22;
        TailCall(Sekai.UI.CustomTextMesh.SetWordingText);

    B14:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B6;

    B15:
        System.String.IsNullOrEmpty(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();
        UnresolvedCall();
        if (x23 == 0) goto B22;
        if (x0 == 0) goto B19;
        UnresolvedCall();
        if (x0 == 0) goto B24;

    B19:
        if (w8 == 0) goto B23;
        UnresolvedCall();
        if (x20 == 0) goto B22;
        UI.CustomTextMesh.SetWordingText(/* … */);
        return;

    B22:
        UnresolvedCall();

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();
        UnresolvedCall();
    }

    public bool get_VisibleRestTextMesh()
    {
        if ((w8 & (1UL << 0)) == 0) goto B6;
        if (w8 == 0) goto B7;

    B2:
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 == 0) goto B8;

    B3:
        if (x0 == 0) goto B9;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B9;
        TailCall(UnityEngine.GameObject.get_activeSelf);

    B6:
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B7:
        UnresolvedCall();
        UnityEngine.Object.op_Inequality(/* … */);
        if (w0 != 0) goto B3;

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    public void set_VisibleRestTextMesh(bool value)
    {
        if (x0 == 0) goto B3;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.GameObject.SetActive);

    B3:
        return;

    B4:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 10.
}
