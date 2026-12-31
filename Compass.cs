using Godot;

public partial class Main
{
    readonly Panel compass=new(){Position=new Vector2(22,256),Size=new Vector2(152,176)};
    readonly Label compassGoal=new(),compassDistance=new(),compassKey=new();
    readonly Vector2[] pointer=new Vector2[4];
    float bearing;
    bool turning;
    void BuildCompass(){
        hud.AddChild(compass);
        var skin=new StyleBoxFlat{BgColor=new Color("102f42ee")};
        skin.SetCornerRadiusAll(14);
        compass.AddThemeStyleboxOverride("panel",skin);
        foreach(var l in new[]{compassGoal,compassDistance,compassKey}){
            compass.AddChild(l);
            l.Position=new Vector2(0,l==compassGoal?10:l==compassDistance?113:142);
            l.Size=new Vector2(152,22);
            l.HorizontalAlignment=HorizontalAlignment.Center;
            l.AddThemeFontSizeOverride("font_size",l==compassGoal?17:15);
        }
        compassGoal.Modulate=amber;
        compassKey.Modulate=mint;
        compass.Draw+=DrawCompass;
        compass.Visible=false;
    }
    void DrawCompass(){
        var center=new Vector2(76,74);
        compass.DrawCircle(center,33,roadTint,false,2,true);
        compass.DrawLine(center+Vector2.Up*29,center+Vector2.Up*36,Colors.White,3,true);
        pointer[0]=center+Vector2.Up.Rotated(bearing)*25;
        pointer[1]=center+new Vector2(14,16).Rotated(bearing);
        pointer[2]=center+new Vector2(0,9).Rotated(bearing);
        pointer[3]=center+new Vector2(-14,16).Rotated(bearing);
        compass.DrawColoredPolygon(pointer,Mathf.Abs(bearing)<.1f?mint:amber);
    }
    Vector3 WalkTarget(out string caption){
        bool toBed=held || tied || settled>.65f;
        var goal=toBed?truck.Position+V(0,1.55f,1.4f):box.Position;
        var p=player.Position;
        // Align with the narrow doorway before looking down at a box in the depot.
        if(p.Z*goal.Z<0 && Mathf.Abs(p.Z)>.35f){
            caption=L("Kapı","Doorway");
            return V(0,1.55f,0);
        }
        caption=toBed?L("Kamyonet","Truck"):TypeName(job);
        return goal;
    }
    void FaceGoal(float dt){
        if(!turning)return;
        var diff=WalkTarget(out _)-cam.GlobalPosition;
        float horizontal=new Vector2(diff.X,diff.Z).Length();
        float targetYaw=horizontal<.05f?player.Rotation.Y:Mathf.Atan2(-diff.X,-diff.Z);
        float targetPitch=held?0:Mathf.Clamp(Mathf.Atan2(diff.Y,horizontal),-1.5f,1.45f);
        float rate=held?Mathf.Min(3.5f,6/reach):5.5f;
        float yawNext=Mathf.RotateToward(player.Rotation.Y,targetYaw,dt*rate);
        float pitchNext=Mathf.MoveToward(cam.Rotation.X,targetPitch,dt*rate);
        player.Rotation=V(0,yawNext,0);
        cam.Rotation=V(pitchNext,0,0);
        if(Mathf.Abs(Mathf.AngleDifference(yawNext,targetYaw))<.002f && Mathf.Abs(targetPitch-pitchNext)<.002f)turning=false;
    }
    void UpdateCompass(bool focus,bool loaded){
        compass.Visible=turning || !focus && !loaded && !footprint.Visible ||
            loaded && player.Position.DistanceTo(truck.Position)>=4.6f;
        if(!compass.Visible)return;
        var goal=WalkTarget(out string name);
        var delta=player.ToLocal(goal);
        bearing=Mathf.Atan2(delta.X,-delta.Z);
        compassGoal.Text=name;
        compassDistance.Text=$"{cam.GlobalPosition.DistanceTo(goal):0.0} m";
        compassKey.Text=(usingPad?"RS":Shortcut(Key.F))+L("   Hedefe dön","   Face target");
        compass.QueueRedraw();
    }
}
