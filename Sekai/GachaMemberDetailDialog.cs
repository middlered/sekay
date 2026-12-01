// Sekai.GachaMemberDetailDialog
namespace Sekai;

class GachaMemberDetailDialog
{
    public GachaMemberDetailDialog()
    {
        TailCall(Sekai.Common1ButtonDialog..ctor);
    }

    protected override void Awake()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        DialogBase.Awake(/* … */);
        UnresolvedCall();
        CallConstructor<System.Action<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B4;
        UnresolvedCall();
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    private static bool HasBonusDetailContents(MasterCard card, List<MasterCardCostume3D> cardCostume3DList)
    {
        // Generated implementations: 1, 48 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B7;
        UnresolvedCall();
        if (x8 == 0) goto B7;
        // cmp w8, #4
        if (ArmCondition.NE) goto B6;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(ImprovedLinq.Any<__Il2CppFullySharedGenericType>);

    B6:
        return Result();

    B7:
        UnresolvedCall();
    }

    protected override void OnClickOK()
    {
        if (x0 == 0) goto B3;
        GachaMemberDetailContent.Unload(/* … */);
        if (x0 == 0) goto B3;
        GachaMemberDetailContent.Unload(/* … */);
        TailCall(Sekai.DialogBase.Close);

    B3:
        UnresolvedCall();
    }

    private void OnTabSelectedIndexChanged(int index)
    {
        if ((w8 & (1UL << 0)) == 0) goto B4;
        if (w8 == 0) goto B5;

    B2:
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B6;

    B3:
        return;

    B4:
        UnresolvedCall();
        UnresolvedCall();
        if (w8 != 0) goto B2;

    B5:
        UnresolvedCall();
        UnityEngine.Object.op_Equality(/* … */);
        if ((w0 & (1UL << 0)) != 0) goto B3;

    B6:
        Extensions.IntExtensions.TryGetEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        // cmp w21, w8
        if (ArmCondition.EQ) goto B3;
        // cmp w21, #1
        if (ArmCondition.EQ) goto B16;
        if (w21 != 0) goto B24;
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        goto B23;

    B16:
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B27;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B27;

    B23:
        UnityEngine.GameObject.SetActive(/* … */);
        UnresolvedCall();

    B24:
        if ((w8 & (1UL << 0)) != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return;

    B27:
        UnresolvedCall();
    }

    public override void Open()
    {
        return;
    }

    private void ResetScrollPosition()
    {
        if (x0 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B6;
        if (x0 == 0) goto B11;
        GachaMemberDetailContent.set_ScrollRectVerticalNormalizedPosition(/* … */);
        if (x0 != 0) goto B8;
        goto B11;

    B6:
        if (x0 == 0) goto B11;
        GachaMemberDetailContent.set_ScrollRectVerticalNormalizedPosition(/* … */);
        if (x0 == 0) goto B11;

    B8:
        GachaMemberDetailContent.set_ScrollbarValue(/* … */);
        if (x0 == 0) goto B11;
        GachaBonusDetailContent.set_ScrollRectVerticalNormalizedPosition(/* … */);
        if (x0 == 0) goto B11;
        TailCall(Sekai.GachaBonusDetailContent.set_ScrollbarValue);

    B11:
        UnresolvedCall();
    }

    private UniTask Select()
    {
        // Async MoveNext: 2056 bytes, 139 blocks, 62 conditional branches.
        // Async call: Sekai.GachaBonusDetailContent.OnSelect x1
        // Async call: Sekai.GachaMemberDetailContent.OnSelect x1
        // Async call: Sekai.GachaMemberDetailDialog.ResetScrollPosition x1
        // Generated implementations: 2, 2068 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public UniTask Setup(MasterGacha master)
    {
        // Async MoveNext: 1964 bytes, 143 blocks, 55 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Common1ButtonDialog.Open x1
        // Async call: Sekai.GachaMemberDetailDialog.ResetScrollPosition x1
        // Async call: Sekai.GachaMemberDetailDialog.ShouldHideBonusDetailContents x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: UnityEngine.Component.get_gameObject x4
        // Async call: UnityEngine.GameObject.SetActive x4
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

    public UniTask Setup(MasterGachaDetail detail)
    {
        // Async MoveNext: 1924 bytes, 136 blocks, 53 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.DelayFrame x1
        // Async call: Sekai.Common1ButtonDialog.Open x1
        // Async call: Sekai.Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.GachaMemberDetailContent.OnSelect x1
        // Async call: Sekai.GachaMemberDetailContent.set_ScrollRectVerticalNormalizedPosition x1
        // Async call: Sekai.GachaMemberDetailContent.set_ScrollbarValue x1
        // Async call: Sekai.MasterDataManager.GetMasterCardCostume3DList x1
        // Async call: Sekai.ScreenManager.DisableTapScreen x1
        // Async call: Sekai.ScreenManager.EnableTapScreen x1
        // Async call: Sekai.ScreenManager.get_Instance x2
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.SetActive x1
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

    private bool ShouldHideBonusDetailContents(MasterGacha master)
    {
        // Generated implementations: 2, 152 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B21;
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

    B21:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B18;
        MasterDataManager.GetMasterCardCostume3DList(/* … */);
        if (x19 == 0) goto B18;
        UnresolvedCall();
        Extensions.CollectionExtensions.IsNullOrEmpty<__Il2CppFullySharedGenericType>(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B25;
        return Result();

    B25:
        if (x20 == 0) goto B18;
        if (w8 == 0) goto B27;
        if (x1 != 0) goto B29;
        goto B7;

    B27:
        UnresolvedCall();
        if (x1 != 0) goto B29;

    B7:
        if (w9 != 0) goto B28;
        UnresolvedCall();

    B28:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();

    B29:
        System.Linq.Enumerable.Select<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        TailCall(System.Linq.Enumerable.All<__Il2CppFullySharedGenericType>);

    B18:
        UnresolvedCall();
    }

    // Generated implementations without a unique parent method: 5.
}
