using Godot;

public partial class Main
{
    readonly Node3D footprint=new();
    readonly StandardMaterial3D marker=new(){ShadingMode=BaseMaterial3D.ShadingModeEnum.Unshaded};
    readonly Label guidance=new();
    void BuildGuide(){
        truck.AddChild(footprint);
        footprint.Visible=false;
        foreach(int side in new[]{-1,1}){
            Block(footprint,V(.32f*side,0,0),V(.045f,.014f,.62f),"ffffff").MaterialOverride=marker;
            Block(footprint,V(0,0,.29f*side),V(.64f,.014f,.045f),"ffffff").MaterialOverride=marker;
        }
    }
    // Project all three half-axes, so a tilted load needs more space than an upright one.
    static Vector3 Extent(Basis orientation)=>orientation.X.Abs()*.32f+orientation.Y.Abs()*.30f+orientation.Z.Abs()*.29f;
    bool Fits(Vector3 center,Vector3 half){
        if(Mathf.Abs(center.X)+half.X>1.07f || center.Z-half.Z<-.91f || center.Z+half.Z>2.4f)return false;
        for(int i=0;i<packed;i++){
            var offset=(center-racks[i].Position).Abs();
            if(offset.X<half.X+.35f && offset.Z<half.Z+.295f)return false;
        }
        return true;
    }
    bool OnBed(){
        var local=truck.GlobalTransform.AffineInverse()*box.GlobalTransform;
        var half=Extent(local.Basis);
        var p=local.Origin;
        return !held && Fits(p,half) && Mathf.Abs(p.Y-half.Y-.85f)<.055f &&
            box.LinearVelocity.Length()<.15f && box.AngularVelocity.Length()<.3f;
    }
    void Guide(bool focus,bool loaded){
        footprint.Visible=false;
        hint.OffsetTop=-22;hint.OffsetBottom=22;
        guidance.Text="";
        reticle.Modulate=focus?mint:Colors.White;
        if(loaded && settled<=.65f){
            hint.Text=L($"Koli dengeleniyor   •   %{settled/.65f*100:0}",$"Settling   •   {settled/.65f*100:0}%");
            return;
        }
        if(!held)return;
        var local=truck.GlobalTransform.AffineInverse()*box.GlobalTransform;
        Vector3 p=local.Origin;
        if(p.Z>3.5f || p.Z< -1.5f || Mathf.Abs(p.X)>2.1f){
            if(box.Position.Z>0 && box.Position.Y<1.05f)hint.Text=L("Yukarı bakarak koliyi kaldır ve kapıdan düz geç","Look up to lift the box and walk straight through the door");
            else if(box.Position.Z<0)hint.Text=L("Kamyonetin arkasına yaklaş ve koliyi kasanın üzerinde tut","Approach the rear and hold the box above the truck bed");
            return;
        }
        var half=Extent(local.Basis);
        var fits=Fits(p,half);
        bool high=p.Y-half.Y>=.79f;
        bool ready=fits && high;
        footprint.Visible=true;
        hint.OffsetTop=4;hint.OffsetBottom=48;
        footprint.Position=V(p.X,.884f,p.Z);
        footprint.Rotation=V(0,local.Basis.GetEuler().Y,0);
        marker.AlbedoColor=ready?new Color("0e573c"):danger;
        reticle.Modulate=ready?mint:danger;
        if(ready){
            hint.Text=L("E   •   Koli kasaya sığıyor, bırak","E   •   Clear to drop");
            guidance.Text=L("Koli durunca kayış takabilirsin","Secure the box once it settles");
        }else if(!high)hint.Text=L("Koliyi kasanın üstüne kaldır","Lift the box above the truck bed");
        else if(p.Z+half.Z>2.4f)hint.Text=L("Biraz daha yaklaş veya koliyi ileri uzat","Step closer or extend your reach");
        else if(Mathf.Abs(p.X)+half.X>1.07f)hint.Text=L("Koliyi kasanın ortasına kaydır","Slide the box toward the center");
        else hint.Text=L("Koliyi kabinden uzaklaştır ve boş alana getir","Move the box away from the cab to an open spot");
    }
}
