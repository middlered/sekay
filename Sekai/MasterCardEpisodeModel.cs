// Sekai.MasterCardEpisodeModel
namespace Sekai;

class MasterCardEpisodeModel
{
    public MasterCardEpisodeModel(MasterCardEpisode master)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        CallConstructor<System.Object>(/* … */);
        if (x19 == 0) goto B4;
        TailCall(Unresolved);

    B4:
        if (w8 != 0) goto B6;
        UnresolvedCall();

    B6:
        TailCall(UnityEngine.Debug.LogError);
    }

    public MasterCardEpisodeModel(int cardEpisodeId)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        _ = CP.SingletonMonoBehaviour<object>.Instance;
        if (x0 == 0) goto B10;
        MasterDataManager.GetMasterCardEpisode(/* … */);
        if ((w8 & (1UL << 0)) != 0) goto B5;
        UnresolvedCall();
        UnresolvedCall();

    B5:
        CallConstructor<System.Object>(/* … */);
        if (x20 == 0) goto B7;
        TailCall(Unresolved);

    B7:
        if (w8 != 0) goto B9;
        UnresolvedCall();

    B9:
        TailCall(UnityEngine.Debug.LogError);

    B10:
        UnresolvedCall();
    }

    public string get_AssetbundleName()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public CardEpisodePartType get_CardEpisodePartType()
    {
        if (x19 == 0) goto B4;
        if ((w8 & (1UL << 0)) != 0) goto B3;
        UnresolvedCall();

    B3:
        CP.TextUtility.StringToEnum<__Il2CppFullySharedGenericStructType>(/* … */);
        return Result();

    B4:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public UserResource[] get_Costs()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Id()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Power1BonusFixed()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Power2BonusFixed()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_Power3BonusFixed()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int get_ReleaseConditionId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public int[] get_RewardResourceBoxIds()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_ScenarioId()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

    public string get_Title()
    {
        if (x8 == 0) goto B2;
        return Result();

    B2:
        UnresolvedCall();
    }

}
