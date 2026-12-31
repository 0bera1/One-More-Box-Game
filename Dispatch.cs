using Godot;

public partial class Main
{
    enum Mission { Local, Express, Slalom, Coast }
    Mission mission;
    static readonly string[] Routes={"Mahalle","Ekspres","Slalom","Sahil"};
    static readonly Vector3[] Gates={new(-2.3f,0,-18),new(2.3f,0,-35),new(-2.3f,0,-52)};
    readonly Node3D arches=new();
    readonly MeshInstance3D[] beams=new MeshInstance3D[3];
    readonly int[] bestMs=new int[Routes.Length];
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
        impact=passed?$"Kapı geçildi    •    {hits}/3":"Kapı kaçtı    •    Sıradakine odaklan";
        impactTime=1.25f;
    }
    int Bonus(){
        if(lost || condition!=100)return 0;
        return mission switch{
            Mission.Express when driveTime<=Deadline=>90,
            Mission.Slalom=>hits*45,
            Mission.Coast when stamped=>170,
            _=>0
        };
    }
    string GoalText(){
        if(!driving)return mission switch{
            Mission.Coast=>"129 m   /   Gümrükte 1 sn dur ve hasarsız teslim et   /   +170 TL",
            Mission.Express=>"Hasarsız teslim et   /   Direksiyona geçince 14 sn başlar   /   +90 TL",
            Mission.Slalom=>"Hasarsız teslimatta her doğru kapı +45 TL   /   Sol • Sağ • Sol",
            _=>"Mahalle   /   Süre sınırı yok"
        };
        string goal=mission switch{
            Mission.Coast=>stamped?"Gümrük onaylı":truck.Position.Z<TollZ-3.5f?"Gümrüğü geçtin   •   Prim için geri dön":$"Gümrük {Mathf.Max(0,truck.Position.Z-TollZ):0} m   •   Duraklama %{stopTime*100:0}",
            Mission.Express=>driveTime<=Deadline?$"Prim için {Deadline-driveTime:0.0} sn kaldı":"Prim süresi doldu",
            Mission.Slalom=>nextGate<3?$"{hits}/3   •   {(Gates[nextGate].X<0?"SOL":"SAĞ")}   {Mathf.Max(0,truck.Position.Z-Gates[nextGate].Z):0} m":$"{hits}/3 kapı",
            _=>"Mahalle"
        };
        return $"{driveTime:0.0} sn     /     {goal}"+(mission!=Mission.Local && condition<100?"   •   Hasar nedeniyle prim yok":"");
    }
    void FinishMission(){
        deliveries++;
        int id=(int)mission;
        int ms=Mathf.RoundToInt(driveTime*1000);
        bool record=false;
        if(condition==100){
            perfect++;
            if((!Seaside || stamped) && (mission!=Mission.Slalom || hits==3) && (bestMs[id]==0 || ms<bestMs[id])){
                bestMs[id]=ms;
                record=true;
            }
        }
        objective.Text=$"Sürüş {driveTime:0.00} sn   •   Ücret {Payment()} TL   •   Prim {Bonus()} TL"+(record?"   •   Yeni rekor!":"");
    }
}
