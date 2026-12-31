using Godot;

public partial class Main
{
    // Sample at 5 Hz. Limit a single run to ten minutes, independent of FPS.
    const int PaceLimit=3001;
    readonly Vector2[] samples=new Vector2[PaceLimit];
    readonly Vector2[][] ghosts=new Vector2[Routes.Length*2][];
    readonly Color paceColor=new("ceb2ff");
    readonly Label paceTitle=new(),paceGap=new();
    readonly Panel pacePanel=new(){Position=new Vector2(24,458),Size=new Vector2(172,66)};
    bool showPace=true;
    int sampleCount,previousBest;

    void BuildPace(){
        dash.AddChild(pacePanel);
        var skin=new StyleBoxFlat{BgColor=new Color("0d263cef")};
        skin.SetCornerRadiusAll(10);
        pacePanel.AddThemeStyleboxOverride("panel",skin);
        foreach(var label in new[]{paceTitle,paceGap}){
            pacePanel.AddChild(label);
            label.Position=new Vector2(0,label==paceTitle?8:33);
            label.Size=new Vector2(172,23);
            label.HorizontalAlignment=HorizontalAlignment.Center;
            label.AddThemeFontSizeOverride("font_size",15);
        }
        paceTitle.Modulate=paceColor;
        pacePanel.Visible=false;
    }
    void BeginPace(){
        sampleCount=1;
        samples[0]=new Vector2(truck.Position.X,truck.Position.Z);
        previousBest=bestMs[RecordId];
        UpdatePace();
    }
    void SamplePace(Vector3 from,Vector3 to,float dt){
        if(sampleCount<=0 || sampleCount>=PaceLimit || dt<=0)return;
        float offset=driveTime-sampleCount*.2f;
        if(offset<0)return;
        var p=to.Lerp(from,Mathf.Clamp(offset/dt,0,1));
        samples[sampleCount++]=new Vector2(p.X,p.Z);
    }
    static bool ValidPace(Vector2[] trace,int ms){
        if(trace==null || ms<=0 || ms>600000 || trace.Length<2 || trace.Length>PaceLimit ||
            Mathf.Abs(ms-(trace.Length-1)*200)>201 || trace[0].DistanceTo(new Vector2(0,-6))>.1f)return false;
        for(int i=0;i<trace.Length;i++){
            var p=trace[i];
            if(!p.IsFinite() || Mathf.Abs(p.X)>20 || p.Y< -165 || p.Y> -5.9f ||
                i>0 && p.DistanceTo(trace[i-1])>2.5f)return false;
        }
        return true;
    }
    void RecordPace(int slot,int ms){
        var trace=samples[..sampleCount];
        ghosts[slot]=ValidPace(trace,ms)?trace:null;
    }
    void ReadPace(ConfigFile cfg){
        for(int i=0;i<ghosts.Length;i++){
            ghosts[i]=null;
            if(!cfg.HasSectionKey("pace",i.ToString()))continue;
            var value=cfg.GetValue("pace",i.ToString());
            if(value.VariantType!=Variant.Type.PackedVector2Array)continue;
            var trace=value.AsVector2Array();
            if(ValidPace(trace,bestMs[i]))ghosts[i]=trace;
        }
    }
    void WritePace(ConfigFile cfg){
        for(int i=0;i<ghosts.Length;i++)
            if(ghosts[i]!=null)cfg.SetValue("pace",i.ToString(),ghosts[i]);
    }
    Vector2 PacePosition(){
        var trace=ghosts[RecordId];
        float t=Mathf.Clamp(driveTime*5,0,trace.Length-1);
        int i=Mathf.FloorToInt(t);
        return trace[i].Lerp(trace[Mathf.Min(i+1,trace.Length-1)],t-i);
    }
    void DrawPace(){
        if(!showPace || ghosts[RecordId]==null)return;
        var p=PacePosition();
        var point=MapPoint(p.X,p.Y);
        map.DrawCircle(point,14,navy,false,5,true);
        map.DrawCircle(point,14,paceColor,false,3,true);
    }
    void UpdatePace(){
        int ms=bestMs[RecordId];
        pacePanel.Visible=showMap && showPace && ms>0;
        if(!pacePanel.Visible)return;
        paceTitle.Text=(usingPad?"↓":Shortcut(Key.H))+L($"  Rekor  {ms/1000f:0.00} sn",$"  Best  {ms/1000f:0.00} s");
        float remaining=ms/1000f-driveTime;
        if(remaining<=0 || ghosts[RecordId]==null || ParkingView){
            paceGap.Text=L($"{remaining:0.00} sn kaldı",$"{remaining:0.00} s left");
            if(remaining<=0)paceGap.Text=L($"+{-remaining:0.00} sn",$"+{-remaining:0.00} s");
            paceGap.Modulate=remaining>0?Colors.White:amber;
            return;
        }
        float lead=PacePosition().Y-truck.Position.Z;
        paceGap.Modulate=Mathf.Abs(lead)<.1f?Colors.White:lead>0?mint:amber;
        paceGap.Text=Mathf.Abs(lead)<.1f?L("Başa baş","Even"):lead>0?
            L($"{lead:0.0} m öndesin",$"{lead:0.0} m ahead"):
            L($"{-lead:0.0} m geridesin",$"{-lead:0.0} m behind");
    }
    void SwitchPace(){
        showPace=!showPace;
        UpdatePace();
        map.QueueRedraw();
        SaveCareer();
    }
}
