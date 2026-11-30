// Sekai.VirtualLiveAvatarMotionDialCell
namespace Sekai;

class VirtualLiveAvatarMotionDialCell
{
    public VirtualLiveAvatarMotionDialCell()
    {
        TailCall(Sekai.UI.ListViewItem..ctor);
    }

    public CustomButton get_Button()
    {
        return Result();
    }

}
