// Sekai.CompleteReadExpLayout
namespace Sekai;

class CompleteReadExpLayout
{
    public CompleteReadExpLayout()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public UniTask CheckAnimation()
    {
        // Async MoveNext: 1188 bytes, 79 blocks, 34 conditional branches.
        // Async call: Sekai.RankExpIcon.CheckAnimation x1
        // Async call: Sekai.RankExpIcon.IsPlay x1
        // Async call: UnityEngine.Component.get_gameObject x1
        // Async call: UnityEngine.GameObject.get_activeSelf x1
        // Generated implementations: 2, 1200 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public bool IsPlay()
    {
        // cmp x8, #0
        return Result();
    }

    public void Play(int startTotalExp, int endTotalExp, Action onFinished)
    {
        CompleteReadExpLayout.Stop(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        UnityEngine.MonoBehaviour.StartCoroutine(/* … */);
        TailCall(Unresolved);
    }

    private IEnumerator PlayCore(int startTotalExp, int endTotalExp, Action onFinished)
    {
        // Generated implementations: 7, 1596 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Object>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private IEnumerator PlayExpOnce(int totalExp)
    {
        // Generated implementations: 6, 816 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<CompleteReadExpLayout.<PlayExpOnce>d__10>(/* … */);
        if (x21 == 0) goto B4;
        UnresolvedCall();
        return Result();

    B4:
        UnresolvedCall();
    }

    private void SetNextResourceThumbnail(int totalExp)
    {
        // Generated implementations: 1, 40 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B8;
        MasterDataManager.GetMasterStoryMissions(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B8;
        Utility.ResourceBoxUtility.GetResources(/* … */);
        if (x0 == 0) goto B8;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.get_Item(/* … */);
        if (x19 == 0) goto B8;
        UIPartsItemThumbnail.Setup(/* … */);
        return;

    B8:
        UnresolvedCall();
    }

    public void Setup(int totalExp)
    {
        if (x8 == 0) goto B5;

    B2:
        // cmp w21, w9
        if (ArmCondition.GE) goto B6;
        if (x0 == 0) goto B5;
        // cmp w21, w22
        RankExpIcon.set_Enable(/* … */);
        if (x8 != 0) goto B2;

    B5:
        UnresolvedCall();

    B6:
        TailCall(Sekai.CompleteReadExpLayout.SetNextResourceThumbnail);
    }

    public void Stop()
    {
        if (x1 == 0) goto B2;
        UnityEngine.MonoBehaviour.StopCoroutine(/* … */);
        UnresolvedCall();

    B2:
        if (x20 == 0) goto B11;
        // cmp w8, #1
        if (ArmCondition.LT) goto B10;
        goto B6;

    B5:
        // cmp w21, w8
        if (ArmCondition.GE) goto B10;

    B6:
        if (x19 == 0) goto B11;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B11;
        _ = UnityEngine.GameObject.activeSelf;
        if (w0 == 0) goto B5;
        RankExpIcon.Stop(/* … */);
        goto B5;

    B10:
        return;

    B11:
        UnresolvedCall();
    }

    private void UpdateExp(int currectExp, int maxExp)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B23;
        // cmp w9, w20
        if (ArmCondition.GE) goto B15;
        UnresolvedCall();
        UnresolvedCall();
        if (x22 == 0) goto B23;
        if (x0 == 0) goto B7;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B7:
        if (w8 == 0) goto B24;
        UnresolvedCall();
        if (x8 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B11;
        UnresolvedCall();
        if (x0 == 0) goto B25;

    B11:
        // tst w8, #0xfffffffe
        if (ArmCondition.EQ) goto B24;
        UnresolvedCall();
        if (w8 != 0) goto B14;
        UnresolvedCall();

    B14:
        CP.LogUtility.LogError(/* … */);
        if (x8 == 0) goto B23;

    B15:
        goto B17;

    B16:
        if (x8 == 0) goto B23;

    B17:
        // cmp x22, x9
        if (ArmCondition.GE) goto B22;
        if (x20 == 0) goto B23;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B23;
        // cmp x22, x23
        UnityEngine.GameObject.SetActive(/* … */);
        // cmp x22, x23
        if (ArmCondition.GE) goto B16;
        // cmp x22, x21
        RankExpIcon.set_Enable(/* … */);
        goto B16;

    B22:
        return;

    B23:
        UnresolvedCall();

    B24:
        UnresolvedCall();

    B25:
        UnresolvedCall();
        UnresolvedCall();
    }

}
