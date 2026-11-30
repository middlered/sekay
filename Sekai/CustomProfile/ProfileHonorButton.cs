// Sekai.CustomProfile.ProfileHonorButton
namespace Sekai.CustomProfile;

class ProfileHonorButton
{
    public ProfileHonorButton()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        UnresolvedCall();
        CallConstructor<System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>>(/* … */);
        UnresolvedCall();
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    private void Awake()
    {
        // Generated implementations: 1, 108 bytes total.
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B5;
        UnresolvedCall();
        CallConstructor<UnityEngine.Events.UnityAction>(/* … */);
        if (x20 == 0) goto B5;
        TailCall(UnityEngine.Events.UnityEvent.AddListener);

    B5:
        UnresolvedCall();
    }

    public UniTask RefreshAsync(int dataIndex, ProfileHonorButton.ViewData viewData, bool enableButton)
    {
        // Async MoveNext: 3136 bytes, 204 blocks, 74 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Cysharp.Threading.Tasks.UniTask.Yield x1
        // Async call: Sekai.BondsUtility.GetMasterBondsHonor x1
        // Async call: Sekai.CustomProfile.ProfileHonorButton.SetShowLoadIndicator x2
        // Async call: Sekai.HonorUtility.GetMasterHonor x1
        // Async call: Sekai.HonorUtility.GetMasterHonorGroup x1
        // Async call: Sekai.HonorUtility.Instantiate x2
        // Async call: Sekai.HonorUtility.InstantiateEmpty x1
        // Async call: Sekai.HonorUtility.TryFindUserHonorMissionProgress x1
        // Async call: Sekai.RankLive.UIPartsRankLiveHonorImage.Refresh x1
        // Async call: Sekai.RankMatchUtility.GetMasterRankMatchTier x1
        // Async call: Sekai.UIPartsBondsHonorImage.Refresh x1
        // Async call: Sekai.UIPartsHonorImage.Refresh x1
        // Async call: Sekai.UserDataManager.GetHonorMissionMap x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>..ctor x1
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.Add x4
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.TryGetValue x4
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Item x4
        // Async call: System.Collections.Generic.Dictionary<__Il2CppFullySharedGenericType, __Il2CppFullySharedGenericType>.get_Values x1
        // Async call: System.Linq.Enumerable.ToArray<__Il2CppFullySharedGenericType> x1
        // Async call: UnityEngine.Behaviour.set_enabled x1
        // Generated implementations: 2, 3148 bytes total.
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

    public void SetShowLoadIndicator(bool show)
    {
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        UnityEngine.GameObject.SetActive(/* … */);
        if (x0 == 0) goto B5;
        _ = UnityEngine.Component.gameObject;
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.GameObject.SetActive);

    B5:
        UnresolvedCall();
    }

    public IUIPartsHonor get_ActiveHonor()
    {
        return Result();
    }

    public Action<int> get_OnSelected()
    {
        return Result();
    }

    public void set_OnSelected(Action<int> value)
    {
        TailCall(Unresolved);
    }

}
