// Sekai.Core.Live.MultiPraiseTextView
namespace Sekai.Core.Live;

class MultiPraiseTextView
{
    public MultiPraiseTextView()
    {
        TailCall(UnityEngine.MonoBehaviour..ctor);
    }

    public void Clear()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.SkillTextViewAnimation.Clear);

    B2:
        UnresolvedCall();
    }

    public void Execute()
    {
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.SkillTextViewAnimation.Execute);

    B2:
        UnresolvedCall();
    }

    public void SetThumbnail(Sprite sprite, Color color, CardRarityType rarityType, float sizeRatio)
    {
        if (x0 == 0) goto B4;
        Core.Live.SkillTextViewThumbnail.Initialize(/* … */);
        if (x8 == 0) goto B4;
        if (x0 == 0) goto B4;
        TailCall(UnityEngine.SpriteRenderer.set_color);

    B4:
        UnresolvedCall();
    }

    public void Setup(MultiLivePartyMember member)
    {
        UnresolvedCall();
        UnresolvedCall();
        if (x0 == 0) goto B2;
        TailCall(Sekai.Core.Live.SkillTextViewAnimation.Initialize);

    B2:
        UnresolvedCall();
    }

    public MultiLivePartyMember get_Member()
    {
        return Result();
    }

}
