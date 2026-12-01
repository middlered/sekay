// Sekai.LiveDeckMember
namespace Sekai;

class LiveDeckMember
{
    public LiveDeckMember(UserCard userCard, MasterCard[] deckInfo, CardUtility.MultiUnitBonusEvaluation multiUnitEval = (CardUtility.MultiUnitBonusEvaluation)0)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public LiveDeckMember(int cardId)
    {
        CallConstructor<CardViewDataBase>(/* … */);
        return Result();
    }

    public string GetMemberCutOutAssetBundleName()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x8 == 0) goto B6;
        if (w8 == 0) goto B5;
        TailCall(Sekai.AssetBundleNames.GetMemberCutOutName);

    B5:
        UnresolvedCall();
        TailCall(Sekai.AssetBundleNames.GetMemberCutOutName);

    B6:
        UnresolvedCall();
    }

    public int get_FormationIndex()
    {
        return Result();
    }

    public bool get_IsLeader()
    {
        return Result();
    }

    public bool get_IsSubLeader()
    {
        return Result();
    }

    public bool get_UseDoubleSkill()
    {
        if (x0 == 0) goto B4;
        _ = MasterCard.HasSpecialTrainingSkill;
        if (w0 == 0) goto B6;
        return Result();

    B6:
        return Result();

    B4:
        UnresolvedCall();
    }

    public void set_FormationIndex(int value)
    {
        return;
    }

    public void set_IsLeader(bool value)
    {
        return;
    }

    public void set_IsSubLeader(bool value)
    {
        return;
    }

}
