// Sekai.Mysekai.ScreenLayerMysekaiHomeModel
namespace Sekai.Mysekai;

class ScreenLayerMysekaiHomeModel
{
    public ScreenLayerMysekaiHomeModel()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        Mysekai.Multi.MysekaiMultiplayRoomController.IsOwner(/* … */);
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B4;
        _ = Mysekai.MysekaiMultiplayController.MysekaiUserName;
        TailCall(Unresolved);

    B4:
        UnresolvedCall();
    }

    public void ChangeReviewStatus()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiHousingCompetition.SubmitEntryData.ChangeReviewStatus);

    B6:
        return;

    B7:
        UnresolvedCall();
    }

    public UniTask ExecuteReviewAPI(Action onFinish)
    {
        // Async MoveNext: 1168 bytes, 72 blocks, 31 conditional branches.
        // Async call: CP.SingletonMonoBehaviour<object>.get_ExistsInstance x1
        // Async call: CP.SingletonMonoBehaviour<object>.get_Instance x1
        // Async call: Sekai.Mysekai.MysekaiMultiplayController.get_SubmitEntryData x1
        // Async call: Sekai.MysekaiHousingCompetitionVisitedBehaviour..ctor x1
        // Async call: Sekai.MysekaiHousingCompetitionVisitedBehaviour.ExecuteReview x1
        // Generated implementations: 2, 1180 bytes total.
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

    public SubmitEntryData GetMysekaiHousingCompetitionSubmitData()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        TailCall(Sekai.Mysekai.MysekaiMultiplayController.get_SubmitEntryData);

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public bool IsAllowedToEdit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B6;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B7;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        if (x0 == 0) goto B6;
        return Result();

    B6:
        // cmp w8, #0
        return Result();

    B7:
        UnresolvedCall();
    }

    public bool IsMysekaiHousingCompetitionSubmit()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.ExistsInstance;
        if (w0 == 0) goto B5;
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B6;
        _ = Mysekai.MysekaiMultiplayController.SubmitEntryData;
        // cmp x0, #0

    B5:
        return Result();

    B6:
        UnresolvedCall();
    }

    public void SetSelectUID(MysekaiUniqueID uniqueID)
    {
        TailCall(Unresolved);
    }

    public bool get_IsOwner()
    {
        return Result();
    }

    public MysekaiUniqueID get_SelectUID()
    {
        return Result();
    }

    public string get_UserName()
    {
        return Result();
    }

    private void set_IsOwner(bool value)
    {
        return;
    }

    private void set_SelectUID(MysekaiUniqueID value)
    {
        TailCall(Unresolved);
    }

    private void set_UserName(string value)
    {
        TailCall(Unresolved);
    }

}
