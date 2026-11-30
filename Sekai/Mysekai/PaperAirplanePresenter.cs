// Sekai.Mysekai.PaperAirplanePresenter
namespace Sekai.Mysekai;

class PaperAirplanePresenter
{
    public PaperAirplanePresenter()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void CreateTreasureBox(UserMysekaiTreasureBox userMysekaiTreasureBox, Vector3 endPosition, UserMysekaiHarvestMap targetAreaFixture, Transform siteTransform, int siteId)
    {
        // Generated implementations: 2, 124 bytes total.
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
        CallConstructor<System.Object>(/* … */);
        if (x21 == 0) goto B17;
        UnresolvedCall();
        if (x22 == 0) goto B17;
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectPresenter>(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B6;
        UnresolvedCall();

    B6:
        if (x24 != 0) goto B8;
        UnresolvedCall();
        CallConstructor<Mysekai.HarvestObjectDataManager>(/* … */);
        UnresolvedCall();
        if (x24 == 0) goto B17;

    B8:
        if ((w8 & (1UL << 0)) != 0) goto B10;
        UnresolvedCall();

    B10:
        if (x22 == 0) goto B13;
        if (x0 == 0) goto B17;
        UnresolvedCall();

    B13:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        MasterDataManager.GetMasterMysekaiSiteHarvestFixtures(/* … */);
        System.Linq.Enumerable.ToList<__Il2CppFullySharedGenericType>(/* … */);
        UnresolvedCall();
        CallConstructor<System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType>(/* … */);
        if (x22 == 0) goto B17;
        Mysekai.HarvestObjectPresenter.Setup(/* … */);
        Mysekai.HarvestObjectPresenter.SetPosition(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B17;
        SoundManager.PlaySEOneShot(/* … */);
        return;

    B17:
        UnresolvedCall();
    }

    private bool IsPlayerOnHarvestSite()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B14;
        _ = Mysekai.GameStateManager.CurrentType;
        // cmp w0, #0xa
        if (ArmCondition.NE) goto B5;
        return Result();

    B5:
        _ = Mysekai.Site.SiteManager.Instance;
        if (x0 == 0) goto B14;
        Mysekai.Site.SiteManager.GetCurrentSite(/* … */);
        if (x0 == 0) goto B14;
        if (x9 == 0) goto B11;

    B9:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B13;
        if (ArmCondition.NE) goto B9;

    B11:
        UnresolvedCall();
        CallIndirect(x8);
        if (x0 == 0) goto B14;

    B12:
        _ = Mysekai.MysekaiSiteModel.SiteCategory;
        // cmp w0, #2
        return Result();

    B13:
        CallIndirect(x8);
        if (x0 != 0) goto B12;

    B14:
        UnresolvedCall();
    }

    private void OnDestroy()
    {
        TailCall(Sekai.Extensions.CancellationTokenSourceExtensions.SafeDispose);
    }

    public UniTask Setup(MysekaiUniqueID uniqueID, UserMysekaiTreasureBox userMysekaiTreasureBox, Transform siteTransform, int siteId)
    {
        // Async MoveNext: 5828 bytes, 352 blocks, 119 conditional branches.
        // Async call: CP.LogUtility.LogError x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x4
        // Async call: Cysharp.Threading.Tasks.UniTask.SuppressCancellationThrow x2
        // Async call: Cysharp.Threading.Tasks.UniTask.WaitUntil x1
        // Async call: ImprovedLinq.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: Sekai.Extensions.CancellationTokenSourceExtensions.SafeCreate x1
        // Async call: Sekai.Mysekai.GameStateManager.get_CurrentType x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.SyncTresureBoxSpawned x1
        // Async call: Sekai.Mysekai.HarvestUserDataManager.get_Instance x1
        // Async call: Sekai.Mysekai.PaperAirplaneView.AppearAirplane x1
        // Async call: Sekai.Mysekai.PaperAirplaneView.Setup x1
        // Async call: Sekai.Mysekai.PlayerAvatarPresenter.get_Position x1
        // Async call: System.Action..ctor x1
        // Async call: System.Func<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x3
        // Async call: System.Func<__Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Linq.Enumerable.FirstOrDefault<__Il2CppFullySharedGenericType> x1
        // Async call: System.Linq.Enumerable.Where<__Il2CppFullySharedGenericType> x1
        // Async call: System.Object..ctor x2
        // Async call: System.OperationCanceledException..ctor x2
        // Async call: System.Single.ToString x3
        // Async call: System.String.Concat x1
        // Async call: System.String.Format x2
        // Async call: System.Threading.CancellationTokenSource.get_Token x2
        // Async call: UnityEngine.Physics.Raycast x1
        // Async call: UnityEngine.RaycastHit.get_point x1
        // Async call: UnityEngine.Transform.get_position x6
        // Generated implementations: 6, 6048 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    private UniTask WaitUpdatePaperComeTime(int siteId, float transportSeconds, CancellationToken cancellationToken)
    {
        // Async MoveNext: 1304 bytes, 87 blocks, 38 conditional branches.
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.Mysekai.MysekaiSiteModel.get_SiteId x1
        // Async call: Sekai.Mysekai.PaperAirplanePresenter.IsPlayerOnHarvestSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.GetCurrentSite x1
        // Async call: Sekai.Mysekai.Site.SiteManager.get_Instance x1
        // Async call: System.Threading.CancellationToken.get_IsCancellationRequested x1
        // Async call: UnityEngine.Time.get_deltaTime x1
        // Generated implementations: 2, 1316 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        UnresolvedCall();
        return Result();
    }

    public PaperAirplaneView get_PaperAirplaneView()
    {
        return Result();
    }

}
