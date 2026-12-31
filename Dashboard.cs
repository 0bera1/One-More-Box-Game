using Godot;

public partial class Main
{
    readonly Control dash=new(){MouseFilter=Control.MouseFilterEnum.Ignore};
    readonly Label driveGoal=new(),velocity=new(),distance=new(),loadName=new(),loadValue=new(),strapValue=new(),routeName=new();
    readonly ColorRect integrityBar=new(),strapBar=new(),journey=new(),parking=new();
    readonly Color mint=new("6ef4cc"),amber=new("ffbe4f"),danger=new("ff7067");

    void BuildDashboard(){
        hud.AddChild(dash);
        dash.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        Control Panel(float anchor,float offset,int width){
            var panel=new Panel{AnchorLeft=anchor,AnchorRight=anchor,OffsetLeft=offset,
                OffsetRight=offset+width,OffsetTop=24,OffsetBottom=138};
            var bg=new StyleBoxFlat{BgColor=new Color("0d263cef")};
            bg.SetCornerRadiusAll(14);
            panel.AddThemeStyleboxOverride("panel",bg);
            dash.AddChild(panel);
            return panel;
        }
        void Caption(Control parent,Label l,int x,int y,int size,string color,string value=""){
            parent.AddChild(l);
            l.Position=new Vector2(x,y);
            l.Text=value;
            l.AddThemeFontSizeOverride("font_size",size);
            l.AddThemeColorOverride("font_color",new Color(color));
        }
        void Gauge(Control parent,ColorRect bar,int y,int width){
            var track=new ColorRect{Color=new Color("365369"),Size=new Vector2(width,6),Position=new Vector2(18,y)};
            parent.AddChild(track);
            track.AddChild(bar);
            bar.AnchorBottom=1;
            bar.Color=mint;
        }
        var left=Panel(0,24,236);
        Caption(left,velocity,16,5,42,"fff4d9");
        var units=new Label();
        Caption(left,units,99,28,16,"a4c9dd");
        Localize(()=>units.Text=L("km/sa","km/h"));
        Caption(left,distance,18,65,18,"ffffff");
        Gauge(left,journey,96,200);
        var right=Panel(1,-284,260);
        Caption(right,loadName,18,9,17,"ffffff");
        Caption(right,loadValue,175,9,17,"6ef4cc");
        Gauge(right,integrityBar,40,224);
        var strapLabel=new Label();
        Caption(right,strapLabel,18,56,17,"ffffff");
        Localize(()=>strapLabel.Text=L("Kayış","Strap"));
        Caption(right,strapValue,153,56,17,"ffbe4f");
        Gauge(right,strapBar,88,224);
        var middle=Panel(.5f,-277,554);
        Caption(middle,routeName,18,13,19,"ffbe4f");
        Caption(middle,driveGoal,18,51,18,"ffffff");
        Gauge(middle,parking,95,518);
        dash.Visible=false;
    }
    void ToggleDash(bool active){
        nextUpdate=0;
        dash.Visible=active;
        title.Visible=status.Visible=objective.Visible=!active;
    }
    float nextUpdate;
    int shownHealth,shownStrap;
    bool shownLanguage;
    void Instruments(float dt){
        journey.AnchorRight=Mathf.Clamp((truck.Position.Z+6)/(Destination+6),0,1);
        parking.AnchorRight=parkTime>0?Mathf.Clamp(parkTime/.8f,0,1):
            HasStop?Mathf.Clamp(unloading,0,1):
            Seaside && !stamped?Mathf.Clamp(stopTime,0,1):
            mission==Mission.Express?Mathf.Clamp(1-driveTime/Deadline,0,1):
            mission==Mission.Slalom?hits/3f:journey.AnchorRight;
        parking.Color=parkTime>0?mint:amber;
        nextUpdate-=dt;
        if(nextUpdate>0 && condition==shownHealth && strapHealth==shownStrap && shownLanguage==english)return;
        nextUpdate=.05f;
        UpdateMap();
        UpdateChilled();
        shownLanguage=english;shownHealth=condition;shownStrap=strapHealth;
        float km=Mathf.Abs(speed)*3.6f;
        velocity.Text=$"{km:00}";
        velocity.Modulate=km>15 && System.Array.Exists(Bumps,z=>truck.Position.Z-z is >0 and <10)?danger:Colors.White;
        distance.Text=$"{(speed<0?L("Geri","Reverse"):L("Hedef","Target"))}    {truck.Position.DistanceTo(V(0,0,Destination)):0} m";
        loadName.Text=lost?L("Koli düştü","Box lost"):Market?L($"{Count-unloaded} koli • {RemainingMass} kg",$"{Count-unloaded} {(Count-unloaded==1?"box":"boxes")} • {RemainingMass} kg"):LoadTitle;
        loadValue.Text=lost?"—":L($"%{condition}",$"{condition}%");
        integrityBar.AnchorRight=lost?0:condition/100f;
        integrityBar.Color=condition>70?mint:condition>35?amber:danger;
        strapValue.Text=tied?L($"%{strapHealth}",$"{strapHealth}%"):strapHealth==0?L("Koptu","Broken"):L("Serbest","Loose");
        strapBar.AnchorRight=tied?strapHealth/100f:0;
        strapBar.Color=strapHealth>35?amber:danger;
        routeName.Text=$"{(english?RouteName:RouteName.Replace('i','İ')).ToUpperInvariant()}    /    {GrossFee} TL     •     {L("Bakiye","Balance")} {cash} TL";
        driveGoal.Text=GoalText().Replace("Hasar nedeniyle prim yok","Prim yok");
    }
}
