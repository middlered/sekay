// Sekai.Mysekai.MysekaiTutorialManager
namespace Sekai.Mysekai;

class MysekaiTutorialManager
{
    public MysekaiTutorialManager()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        TailCall(CP.SingletonMonoBehaviour<object>..ctor);
    }

    public void CancelProcess()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B4;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public UserMysekaiResponse CreateTutorialMysekaiResponse()
    {
        // Generated implementations: 1, 24 bytes total.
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
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiResponse>(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x19 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiGateCharacterVisitResponse>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        if (x0 == 0) goto B23;
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<ApiData.UserMysekaiGate>(/* … */);
        if (x21 == 0) goto B23;
        UnresolvedCall();
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (x8 == 0) goto B22;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B23;
        if (w8 == 0) goto B26;
        if (x1 == 0) goto B15;

    B25:
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 != 0) goto B19;
        goto B22;

    B26:
        UnresolvedCall();
        if (x1 != 0) goto B25;

    B15:
        if (w9 != 0) goto B27;
        UnresolvedCall();

    B27:
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x8 == 0) goto B22;

    B19:
        if (x9 == 0) goto B23;
        if (x9 == 0) goto B23;

    B22:
        UnresolvedCall();
        return Result();

    B23:
        UnresolvedCall();
    }

    public UniTask ExecuteProcess(int sectionId, int seq, Object argObject)
    {
        // Async MoveNext: 1012 bytes, 64 blocks, 26 conditional branches.
        // Async call: Sekai.Mysekai.MysekaiTutorialProcessor.Execute x1
        // Async call: System.Threading.CancellationTokenSource.get_Token x1
        // Generated implementations: 2, 1024 bytes total.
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

    public void ExitMysekai()
    {
        if (x0 == 0) goto B3;
        System.Threading.CancellationTokenSource.Cancel(/* … */);
        if (x0 == 0) goto B6;
        System.Threading.CancellationTokenSource.Dispose(/* … */);

    B3:
        UnresolvedCall();
        if (x8 == 0) goto B5;
        TailCall(Unresolved);

    B5:
        return;

    B6:
        UnresolvedCall();
    }

    public void ForceSetSectionId(int sectionId)
    {
        return;
    }

    public void ForceSetSeq(int seq)
    {
        return;
    }

    public static void Initialize(int sectionId, List<UserMysekaiTutorialMysekaiStaminaLimit> staminaLimits, int staminaLimitGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w21, #1
        if (ArmCondition.LT) goto B16;
        if ((w8 & (1UL << 0)) != 0) goto B15;
        UnresolvedCall();

    B15:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if ((w0 & (1UL << 0)) != 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        CP.SingletonManager.Create<__Il2CppFullySharedGenericType>(/* … */);

    B8:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B13;
        TailCall(Sekai.Mysekai.MysekaiTutorialManager.InitializeManager);

    B16:
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        return;

    B13:
        UnresolvedCall();
    }

    public void InitializeManager(int sectionId, List<UserMysekaiTutorialMysekaiStaminaLimit> staminaLimits, int staminaLimitGroupId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTutorialProcessor>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<System.Threading.CancellationTokenSource>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.Service.MysekaiTutorialService>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.MysekaiTutorialStaminaLimited>(/* … */);
        UnresolvedCall();
        if (x0 == 0) goto B5;
        Mysekai.MysekaiTutorialStaminaLimited.Initialize(/* … */);
        if (x0 == 0) goto B5;
        TailCall(Sekai.Mysekai.MysekaiTutorialStaminaLimited.SetSection);

    B5:
        UnresolvedCall();
    }

    private void InitializeSection(int sectionId)
    {
        return;
    }

    public bool IsOpenChest()
    {
        // cmp w9, #3
        // ccmp w8, #0x11, #0, hs
        return Result();
    }

    public bool IsOpenMusicPlayer()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B8;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B9;
        if (x8 == 0) goto B9;
        if (x8 == 0) goto B8;
        return Result();

    B8:
        return Result();

    B9:
        UnresolvedCall();
    }

    private List<UserResource> RemoveIgnoreItemByObtains(List<UserResource> obtains)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.List<__Il2CppFullySharedGenericType>>(/* … */);
        if (x20 == 0) goto B25;
        System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator(/* … */);

    B4:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext(/* … */);
        if ((w0 & (1UL << 0)) == 0) goto B18;
        if ((w9 & (1UL << 0)) != 0) goto B39;
        UnresolvedCall();
        if ((w9 & (1UL << 0)) == 0) goto B9;
        goto B10;

    B39:
        if ((w9 & (1UL << 0)) != 0) goto B10;

    B9:
        UnresolvedCall();

    B10:
        UnresolvedCall();
        UnresolvedCall();
        if (x20 == 0) goto B20;
        _ = UserResource.ResourceType;
        // cmp w0, #0x2c
        if (ArmCondition.EQ) goto B4;
        _ = UserResource.ResourceType;
        // cmp w0, #0x29
        if (ArmCondition.NE) goto B16;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B22;
        MasterDataManager.GetMasterMysekaiMaterial(/* … */);
        if (x0 == 0) goto B23;
        // cmp w8, #4
        if (ArmCondition.EQ) goto B4;

    B16:
        if (x19 == 0) goto B21;
        UnresolvedCall();
        goto B4;

    B18:
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);

    B19:
        return Result();

    B20:
        UnresolvedCall();
        goto B24;

    B21:
        UnresolvedCall();
        goto B24;

    B22:
        UnresolvedCall();
        goto B24;

    B23:
        UnresolvedCall();

    B24:

    B25:
        UnresolvedCall();
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;
        goto B35;

    B35:
        // cmp w1, #1
        if (ArmCondition.NE) goto B38;
        UnresolvedCall();
        UnresolvedCall();
        System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose(/* … */);
        if (x20 == 0) goto B19;
        UnresolvedCall();

    B38:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
    }

    private void ResetSeq()
    {
        return;
    }

    public UniTask SectionNext()
    {
        // Async MoveNext: 5552 bytes, 385 blocks, 152 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x3
        // Async call: Cysharp.Threading.Tasks.UniTaskExtensions.Forget x1
        // Async call: Sekai.Mysekai.HarvestSiteController.RespawnFixtures x1
        // Async call: Sekai.Mysekai.MysekaiMissionUtility.ShowMissionComoplete x1
        // Async call: Sekai.Mysekai.MysekaiRankUtility.OpenMysekaiRankUpDialogAsync x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.MysekaiTutorialManager.RemoveIgnoreItemByObtains x2
        // Async call: Sekai.Mysekai.MysekaiTutorialStaminaLimited.Reset x1
        // Async call: Sekai.Mysekai.MysekaiTutorialStaminaLimited.SetSection x1
        // Async call: Sekai.Mysekai.MysekaiUtility.PlaySiteMapOpenDirectionIfNeeded x1
        // Async call: Sekai.Mysekai.Service.MysekaiTutorialService.Execute x1
        // Async call: Sekai.Mysekai.Service.MysekaiTutorialService.get_IsMissionComplete x1
        // Async call: Sekai.Mysekai.Service.MysekaiTutorialService.get_IsObtainResoureces x1
        // Async call: Sekai.Mysekai.Service.MysekaiTutorialService.get_IsSekaiRankUp x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: Sekai.UserDataManager.RemoveTemporaryCache x1
        // Async call: Sekai.UserDataManager.TryGetTemporaryCache<__Il2CppFullySharedGenericType> x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.Dispose x1
        // Async call: System.Collections.Generic.List.Enumerator<__Il2CppFullySharedGenericType>.MoveNext x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.AddRange x2
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.GetEnumerator x1
        // Async call: System.Collections.Generic.List<__Il2CppFullySharedGenericType>.ToArray x2
        // Async call: UnityEngine.Object.op_Inequality x1
        // Generated implementations: 2, 5564 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public void SeqNext()
    {
        return;
    }

    public void SetupMysekai()
    {
        return;
    }

    public bool TryExecuteProcess(int sectionId, int seq)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        // cmp w8, w20
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        // cmp w8, w19
        if (ArmCondition.NE) goto B10;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B11;
        if ((w8 & (1UL << 0)) != 0) goto B12;
        UnresolvedCall();

    B12:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        Cysharp.Threading.Tasks.UniTaskExtensions.Forget(/* … */);
        return Result();

    B10:
        return Result();

    B11:
        UnresolvedCall();
    }

    public bool get_IsRecoveryPoint()
    {
        // cmp w8, w9
        return Result();
    }

    public static bool get_IsTutorial()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return Result();
    }

    public int get_RecoverySectionId()
    {
        return Result();
    }

    public int get_SectionId()
    {
        return Result();
    }

    public int get_Seq()
    {
        return Result();
    }

    public MysekaiTutorialStaminaLimited get_StaminaLimited()
    {
        return Result();
    }

    private static void set_IsTutorial(bool value)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        return;
    }

    private void set_RecoverySectionId(int value)
    {
        return;
    }

    private void set_SectionId(int value)
    {
        return;
    }

    private void set_Seq(int value)
    {
        return;
    }

}
