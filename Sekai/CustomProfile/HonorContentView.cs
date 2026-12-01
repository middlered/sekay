// Sekai.CustomProfile.HonorContentView
namespace Sekai.CustomProfile;

class HonorContentView
{
    public HonorContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public void Refresh(MasterBondsHonor masterData, int level, int wordId, bool fullSize, bool inverse, bool configurableUnitVirtualSinger)
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();
        UnresolvedCall();

    B2:
        // cmp w19, #0
        // cmp w26, #0
        // cmp w25, #0
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B4;
        UnresolvedCall();

    B4:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x20 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B12;

    B10:
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B11:
        CallIndirect(x8);
        if (x19 != 0) goto B10;

    B12:
        UnresolvedCall();
    }

    public void Refresh(MasterHonor masterData, int level, int missionProgress, bool fullSize, HonorCustomize customize)
    {
        if ((w8 & (1UL << 0)) != 0) goto B14;
        UnresolvedCall();
        UnresolvedCall();

    B14:
        // cmp w19, #0
        _ = UnityEngine.Component.transform;
        if (w8 != 0) goto B15;
        UnresolvedCall();

    B15:
        HonorUtility.Instantiate(/* … */);
        UnresolvedCall();
        _ = CustomProfile.ProfileContentViewBase.RectTransform;
        if (x20 == 0) goto B12;
        if (x9 == 0) goto B9;

    B7:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B11;
        if (ArmCondition.NE) goto B7;

    B9:
        UnresolvedCall();
        CallIndirect(x8);
        if (x19 == 0) goto B12;

    B16:
        TailCall(UnityEngine.RectTransform.set_sizeDelta);

    B11:
        CallIndirect(x8);
        if (x19 != 0) goto B16;

    B12:
        UnresolvedCall();
    }

    public override float get_Alpha()
    {
        if (x0 == 0) goto B5;
        TailCall(UnityEngine.CanvasGroup.get_alpha);

    B5:
        UnresolvedCall();
    }

    public HonorCustomize get_Customize()
    {
        return Result();
    }

    public int get_DataId()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B9;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B8;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        TailJumpIndirect(x2);

    B9:
        UnresolvedCall();
    }

    public override bool get_Duplicatable()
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

    public bool get_FullSize()
    {
        return Result();
    }

    public IUIPartsHonor get_Honor()
    {
        return Result();
    }

    public override bool get_IsLoadResource()
    {
        if ((w8 & (1UL << 0)) != 0) goto B2;
        UnresolvedCall();

    B2:
        if (x19 == 0) goto B8;
        if (x9 == 0) goto B7;

    B5:
        // cmp x11, x1
        if (ArmCondition.EQ) goto B9;
        if (ArmCondition.NE) goto B5;

    B7:
        UnresolvedCall();
        TailJumpIndirect(x2);

    B8:
        return Result();

    B9:
        TailJumpIndirect(x2);
    }

    public int get_MissionProgress()
    {
        return Result();
    }

    public override ContentType get_Type()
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

    private void set_Customize(HonorCustomize value)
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

    private void set_FullSize(bool value)
    {
        return;
    }

    private void set_Honor(IUIPartsHonor value)
    {
        TailCall(Unresolved);
    }

    private void set_MissionProgress(int value)
    {
        return;
    }

}
