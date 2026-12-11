// Sekai.CustomProfile.CardMemberContentViewBase
namespace Sekai.CustomProfile;

class CardMemberContentViewBase
{
    protected CardMemberContentViewBase()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public void Refresh(UserCard userCard, CardMemberType type, bool useAfterSpecialTraining, bool showDetail, bool useMemorial)
    {
        if (x1 == 0) goto B5;
        TailJumpIndirect(x7);

    B5:
        UnresolvedCall();
    }

    public void SetOtherUserMemorializations(UserCardMemorialization[] memorializations)
    {
        TailCall(Unresolved);
    }

    public override float get_Alpha()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B5:
        UnresolvedCall();
    }

    public int get_CardId()
    {
        return Result();
    }

    public CardMemberType get_CardType()
    {
        return Result();
    }

    public override bool get_Editable()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    protected bool get_IsOtherUserCard()
    {
        return Result();
    }

    protected UserCardMemorialization[] get_OtherUserMemorializations()
    {
        return Result();
    }

    public bool get_ShowDetail()
    {
        return Result();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

    public bool get_UseAfterSpecialTraining()
    {
        return Result();
    }

    public bool get_UseMemorial()
    {
        return Result();
    }

    public override void set_Alpha(float value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_alpha);

    B5:
        UnresolvedCall();
    }

    private void set_CardId(int value)
    {
        return;
    }

    private void set_CardType(CardMemberType value)
    {
        return;
    }

    public override void set_Editable(bool value)
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.set_blocksRaycasts);

    B5:
        UnresolvedCall();
    }

    private void set_IsOtherUserCard(bool value)
    {
        return;
    }

    private void set_OtherUserMemorializations(UserCardMemorialization[] value)
    {
        TailCall(Unresolved);
    }

    private void set_ShowDetail(bool value)
    {
        return;
    }

    private void set_UseAfterSpecialTraining(bool value)
    {
        return;
    }

    private void set_UseMemorial(bool value)
    {
        return;
    }

}
