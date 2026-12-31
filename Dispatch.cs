using Godot;

public partial class Main
{
    enum Mission { Local, Express, Slalom, Coast, Port, Forest, Market }
    Mission mission;
    static readonly string[] Routes={"Mahalle","Ekspres","Slalom","Sahil","Liman","Orman","Pazar"};
    static readonly Vector3[] Gates={new(-2.3f,0,-18),new(2.3f,0,-35),new(-2.3f,0,-52)};
    readonly Node3D arches=new();
    readonly MeshInstance3D[] beams=new MeshInstance3D[3];
    readonly int[] bestMs=new int[Routes.Length*2];
    int deliveries,perfect,nextGate,hits;
    float driveTime;
    const float Deadline=14;
    readonly Label objective=new();

    void BuildGates(){
        AddChild(arches);
        for(int i=0;i<Gates.Length;i++){
            Vector3 p=Gates[i];
            foreach(int side in new[]{-1,1}){
                Block(arches,p+V(2.45f*side,1.85f,0),V(.15f,3.7f,.15f),"13364b");
                Block(arches,p+V(2.45f*side,1,0),V(.2f,1,.2f),"ffd155");
            }
            beams[i]=Block(arches,p+V(0,3.8f,0),V(5.1f,.65f,.25f),"126566");
            Sign(arches,$"0{i+1}   /   {(p.X<0?"SOL":"SAĞ")}",p+V(0,3.8f,.14f),.006f);
            for(int j=0;j<3;j++)
                Block(arches,p+V(0,.022f,j*.6f),V(4.8f,.025f,.23f),"60f5d2");
        }
    }
    void ResetMission(){
        SetScenery();
        driveTime=0;
        sampleCount=previousBest=0;
        hits=nextGate=0;
        arches.Visible=mission==Mission.Slalom;
        foreach(var beam in beams)beam.MaterialOverride=null;
        objective.Text="";
    }
    void TrackMission(Vector3 from,Vector3 to,float dt){
        driveTime+=dt;
        if(mission!=Mission.Slalom || nextGate>=Gates.Length)return;
        Vector3 gate=Gates[nextGate];
        if(from.Z<=gate.Z || to.Z>gate.Z)return;
        float x=Mathf.Lerp(from.X,to.X,(gate.Z-from.Z)/(to.Z-from.Z));
        bool passed=Mathf.Abs(x-gate.X)<=1.25f;
        if(passed)hits++;
        beams[nextGate++].MaterialOverride=Paint(passed?"26d793":"e45352");
        impact=passed?L($"Kapı geçildi    •    {hits}/3",$"Gate cleared    •    {hits}/3"):L("Kapı kaçtı    •    Sıradakine odaklan","Missed gate    •    Aim for the next one");
        impactTime=1.25f;
    }
    int Bonus(){
        if(lost || condition!=100)return 0;
        return mission switch{
            Mission.Market when unloaded==2=>270,
            Mission.Express when driveTime<=Deadline=>90,
            Mission.Slalom=>hits*45,
            Mission.Coast when stamped=>170,
            Mission.Forest=>240,
            Mission.Port when violations==0=>210,
            _=>0
        };
    }
    string GoalText(){
        if(!driving)return mission switch{
            Mission.Market=>L("3 koli yükle   /   Sol, sağ, son durak   /   Hasarsız +270 TL","Load 3 boxes   /   Left, right, final bay   /   +270 TL intact"),
            Mission.Forest=>L("S virajlarında yavaşla   /   Hasarsız teslimata +240 TL","Slow down through the bends   /   +240 TL for an intact load"),
            Mission.Port=>L("Gece vardiyası   /   Yeşilde geç ve hasarsız teslim et   /   +210 TL","Night shift   /   Cross on green and deliver intact   /   +210 TL"),
            Mission.Coast=>L("129 m   /   Gümrükte 1 sn dur ve hasarsız teslim et   /   +170 TL","129 m   /   Stop at customs for 1 s and deliver intact   /   +170 TL"),
            Mission.Express=>L("Hasarsız teslim et   /   Direksiyona geçince 14 sn başlar   /   +90 TL","Deliver intact within 14 s of taking the wheel   /   +90 TL"),
            Mission.Slalom=>L("Hasarsız teslimatta her doğru kapı +45 TL   /   Sol • Sağ • Sol","Deliver intact for +45 TL per gate   /   Left • Right • Left"),
            _=>L("Mahalle   /   Süre sınırı yok","Local   /   No time limit")
        };
        string goal=mission switch{
            Mission.Market=>MarketGoal(),
            Mission.Port=>SignalHint(),
            Mission.Forest=>BendAdvice(),
            Mission.Coast=>stamped?L("Gümrük onaylı","Customs cleared"):truck.Position.Z<TollZ-3.5f?L("Gümrüğü geçtin   •   Prim için geri dön","Missed customs   •   Reverse for bonus"):L($"Gümrük {Mathf.Max(0,truck.Position.Z-TollZ):0} m   •   Duraklama %{stopTime*100:0}",$"Customs {Mathf.Max(0,truck.Position.Z-TollZ):0} m   •   Stop {stopTime*100:0}%"),
            Mission.Express=>driveTime<=Deadline?L($"Prim için {Deadline-driveTime:0.0} sn kaldı",$"Bonus time left {Deadline-driveTime:0.0} s"):L("Prim süresi doldu","Bonus expired"),
            Mission.Slalom=>nextGate<3?$"{hits}/3   •   {(Gates[nextGate].X<0?L("SOL","LEFT"):L("SAĞ","RIGHT"))}   {Mathf.Max(0,truck.Position.Z-Gates[nextGate].Z):0} m":L($"{hits}/3 kapı",$"{hits}/3 gates"),
            _=>RouteName
        };
        return L($"{driveTime:0.0} sn     /     {goal}",$"{driveTime:0.0} s     /     {goal}")+(mission!=Mission.Local && condition<100?L("   •   Hasar nedeniyle prim yok","   •   No bonus"):"");
    }
    void FinishMission(){
        deliveries++;
        int id=RecordId;
        int ms=Mathf.RoundToInt(driveTime*1000);
        bool record=false;
        if(condition==100){
            perfect++;
            if(!HasStop && violations==0 && (!Seaside || stamped) && (mission!=Mission.Slalom || hits==3) && (bestMs[id]==0 || ms<bestMs[id])){
                bestMs[id]=ms;
                RecordPace(id,ms);
                record=true;
            }
        }
        newBest=record;
    }
}
