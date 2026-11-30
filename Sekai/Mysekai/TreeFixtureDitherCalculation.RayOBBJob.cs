// Sekai.Mysekai.TreeFixtureDitherCalculation.RayOBBJob
namespace Sekai.Mysekai;

class TreeFixtureDitherCalculation.RayOBBJob
{
    public void Execute(int index)
    {
        Mysekai.TreeFixtureDitherCalculation.RayOBBJob.IntersectRayOBB(/* … */);
        return;
    }

    private bool IntersectRayOBB(TreeFixtureDitherCalculation.RayData ray, TreeFixtureDitherCalculation.OBB obb)
    {
        // fcmp s6, #0.0
        // fcmp s4, #0.0
        // fcmp s5, #0.0
        // fcmp s20, s1
        // fcmp s22, s2
        // fcmp s23, s3
        // cmp w13, w17
        // cmp w10, w17
        // cmp w8, w17
        // cmp w8, #0
        // cmp w10, #0
        // cmp w13, #0
        // cmp w9, #0
        // cmp w12, #0
        // cmp w15, #0
        // cmp w8, w17
        // fcmp s4, s6
        // ccmp w8, w17, #2, le
        // cmp w8, w17
        // fcmp s1, s3
        // ccmp w8, w17, #2, pl
        // fcmp s1, s0
        return Result();
    }

}
