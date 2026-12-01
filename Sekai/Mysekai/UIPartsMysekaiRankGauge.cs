// Sekai.Mysekai.UIPartsMysekaiRankGauge
namespace Sekai.Mysekai;

class UIPartsMysekaiRankGauge
{
    public UIPartsMysekaiRankGauge()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private UIPartsGaugeExp.GaugeLevelData GetCurrentGaugeLevelData(int rank)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.GetMasterMysekaiRank(/* … */);
        if (x0 == 0) goto B6;

    B3:
        CallConstructor<UIPartsGaugeExp.GaugeLevelData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMasterMysekaiRank(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private UIPartsGaugeExp.GaugeLevelData GetNextGaugeLevelData(int rank)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        Mysekai.MysekaiUtility.GetMasterMysekaiRank(/* … */);
        if (x0 == 0) goto B6;

    B3:
        CallConstructor<UIPartsGaugeExp.GaugeLevelData>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        Mysekai.MysekaiUtility.GetMasterMysekaiRank(/* … */);
        if (x0 != 0) goto B3;

    B6:
        UnresolvedCall();
        System.String.Format(/* … */);
        if (x8 == 0) goto B14;
        if ((w8 & (1UL << 0)) == 0) goto B15;

    B8:
        if (w8 == 0) goto B16;

    B9:
        if ((w8 & (1UL << 0)) != 0) goto B11;

    B10:
        UnresolvedCall();

    B11:
        if (w8 != 0) goto B13;
        UnresolvedCall();

    B13:
        CP.LogUtility.LogError(/* … */);
        return Result();

    B14:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) != 0) goto B8;

    B15:
        UnresolvedCall();
        if (w8 != 0) goto B9;

    B16:
        UnresolvedCall();
        if ((w8 & (1UL << 0)) == 0) goto B10;
        goto B11;
    }

    private void OnRankUp(int rank)
    {
        System.Int32.ToString(/* … */);
        if (x19 == 0) goto B2;
        UI.CustomTextMesh.SetText(/* … */);
        return;

    B2:
        UnresolvedCall();
    }

    public void Setup(MysekaiRankGaugeViewDataModel viewDataModel)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B6;
        System.Int32.ToString(/* … */);
        if (x21 == 0) goto B6;
        UI.CustomTextMesh.SetText(/* … */);
        if (x0 == 0) goto B6;
        UIPartsGaugeExp.Setup(/* … */);
        return;

    B6:
        UnresolvedCall();
    }

    public UniTask SetupAsync(int startTotalExp, int afterTotalExp, CancellationToken token)
    {
        // Async MoveNext: 1424 bytes, 71 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMaxMysekaiRank x1
        // Async call: Sekai.Mysekai.MysekaiUtility.GetMysekaiRank x2
        // Async call: Sekai.UIPartsGaugeExp.SetupAsync x1
        // Async call: Sekai.UIPartsGaugeExp.EaseInfo..ctor x1
        // Async call: Sekai.UIPartsGaugeExp.SetupData..ctor x1
        // Async call: System.Action<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x2
        // Generated implementations: 2, 1436 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B4;
        UnresolvedCall();

    B4:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

}
