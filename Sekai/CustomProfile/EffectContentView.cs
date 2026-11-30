// Sekai.CustomProfile.EffectContentView
namespace Sekai.CustomProfile;

class EffectContentView
{
    public EffectContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override float get_Alpha()
    {
        return Result();
    }

    public int get_DataId()
    {
        return Result();
    }

    public override bool get_Editable()
    {
        return Result();
    }

    public override ContentType get_Type()
    {
        return Result();
    }

    public override void set_Alpha(float value)
    {
        return;
    }

    public void set_DataId(int value)
    {
        return;
    }

    public override void set_Editable(bool value)
    {
        return;
    }

}
