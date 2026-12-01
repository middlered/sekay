// Sekai.CustomProfile.ShapeContentView
namespace Sekai.CustomProfile;

class ShapeContentView
{
    public ShapeContentView()
    {
        TailCall(Sekai.CustomProfile.ProfileContentViewBase..ctor);
    }

    public override ContentType get_Type()
    {
        return Result();
    }

}
