using Godot;

public partial class Main
{
    const int ColdId=3,ColdReward=100;
    readonly Label refrigeration=new();
    readonly float[] deliveredTime=new float[2];
    readonly Node3D[] coldMarks=new Node3D[8];
    float ColdDeadline(int slot)=>mission switch{
        Mission.Slalom=>20,
        Mission.Coast=>38,
        Mission.Port=>36,
        Mission.Forest=>44,
        Mission.Market=>12*(slot+1),
        _=>14
    };
    int ColdCount{
        get{
            int boxes=0;
            for(int i=0;i<Count;i++)if(JobAt(i)==ColdId)boxes++;
            return boxes;
        }
    }
    int ColdPay{
        get{
            if(!done || lost)return 0;
            int reward=0;
            for(int i=0;i<Count;i++){
                if(JobAt(i)!=ColdId)continue;
                int health=i<unloaded?deliveredAt[i]:condition;
                float time=i<unloaded?deliveredTime[i]:driveTime;
                if(health>=80 && time<=ColdDeadline(i))reward+=ColdReward;
            }
            return reward;
        }
    }
    void BuildChilled(){
        // A six-point mark on both rear and top faces also identifies cold cargo without color.
        void Stamp(int id,Node3D parent){
            var icon=coldMarks[id]=new Node3D{Visible=false};
            parent.AddChild(icon);
            for(int i=0;i<3;i++){
                Block(icon,V(.18f,.03f,.302f),V(.19f,.027f,.01f),"173e60").RotationDegrees=V(0,0,i*60);
                Block(icon,V(.18f,.311f,.16f),V(.19f,.01f,.027f),"173e60").RotationDegrees=V(0,i*60,0);
            }
        }
        Stamp(0,carton);
        for(int i=0;i<2;i++){
            Stamp(1+i,wrapped[i]);
            Stamp(3+i,received[i]);
        }
        for(int i=0;i<3;i++)Stamp(5+i,displayBoxes[i]);
        dash.AddChild(refrigeration);
        refrigeration.AnchorLeft=refrigeration.AnchorRight=1;
        refrigeration.OffsetLeft=-284;refrigeration.OffsetRight=-24;
        refrigeration.OffsetTop=148;refrigeration.OffsetBottom=210;
        refrigeration.HorizontalAlignment=HorizontalAlignment.Center;
        refrigeration.VerticalAlignment=VerticalAlignment.Center;
        refrigeration.AddThemeFontSizeOverride("font_size",16);
        var bg=new StyleBoxFlat{BgColor=new Color("0d263cf5")};
        bg.SetCornerRadiusAll(10);
        refrigeration.AddThemeStyleboxOverride("normal",bg);
        refrigeration.Visible=false;
    }
    void UpdateChilled(){
        int slot=unloaded;
        while(slot<Count && JobAt(slot)!=ColdId)slot++;
        refrigeration.Visible=slot<Count;
        if(!refrigeration.Visible)return;
        float left=ColdDeadline(slot)-driveTime;
        string text=condition<80?L("Sağlamlık %80 altında","Below 80% intact"):
            left<0?L("Soğuk primi kaçtı","Cold bonus expired"):
            L($"{left:0.0} sn   •   +{ColdReward} TL/koli",$"{left:0.0} s   •   +{ColdReward} TL/box");
        refrigeration.Modulate=left<0 || condition<80?danger:left<4?amber:new Color("92eeff");
        refrigeration.Text=L($"SOĞUK   /   Koli 0{slot+1}",$"CHILLED   /   Box 0{slot+1}")+"\n"+text;
    }
    string ColdTerms(int slot)=>Market && slot==0?
        L("%80+   •   Duraklar 12 / 24 / 36 sn   •   +100 TL/koli","80%+   •   Stops 12 / 24 / 36 s   •   +100 TL/box"):
        L($"%80+   •   {ColdDeadline(slot)} sn   •   +100 TL/koli",$"80%+   •   {ColdDeadline(slot)} s   •   +100 TL/box");
}
