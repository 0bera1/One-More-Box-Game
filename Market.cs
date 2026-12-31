using Godot;

public partial class Main
{
    readonly StaticBody3D market=new();
    static readonly Vector3[] Stalls={new(-2.4f,0,-36),new(2.4f,0,-72)};
    static readonly float[] MarketBumps={-21,-53,-91};
    readonly MeshInstance3D[] bays=new MeshInstance3D[2],received=new MeshInstance3D[2];
    readonly int[] deliveredAt=new int[2];
    bool Market=>mission==Mission.Market;
    bool HasStop=>Market && unloaded<Stalls.Length;
    int unloaded;
    float unloading;
    int RemainingMass{
        get{
            int mass=LoadMass;
            for(int i=0;i<unloaded;i++)mass-=Jobs[rackJobs[i]].Mass;
            return mass;
        }
    }
    // Settle once at the final bay. Each earlier drop keeps its original condition.
    int ShipmentValue(){
        if(lost)return 0;
        int value=GrossFee*condition;
        for(int i=0;i<unloaded;i++)value+=Jobs[rackJobs[i]].Fee*(deliveredAt[i]-condition);
        return value/100;
    }
    void BuildMarket(){
        AddChild(market);
        const string sand="efd6a5",ink="20364c",white="fff7da";
        Block(market,V(0,-.15f,-69),V(40,.3f,114),"63757e",true);
        Block(market,V(0,1,-122),V(22,2,.3f),ink,true);
        string[] tents={"dd5051","169884","f49c32","4575bd"};
        for(int side=-1;side<=1;side+=2){
            Block(market,V(side*6,.17f,-67),V(.36f,.34f,109),sand,true);
            Block(market,V(side*9,.06f,-67),V(5.7f,.12f,109),"dca66e");
            Block(market,V(side*5.45f,.01f,-67),V(.1f,.02f,108),white);
            for(int i=0;i<10;i++){
                float z=-16-i*10;
                string color=tents[(i+side+1)%4];
                float h=4+(i*7+side+1)%5;
                Block(market,V(side*14,h/2,z),V(6,h,9.8f),i%2==0?"e69d7b":"f5cd8a");
                Block(market,V(side*14,h,z),V(6.4f,.27f,10),ink);
                for(int row=0;row<2;row++)
                    Block(market,V(side*10.96f,h-1.6f,z+row*4-2),V(.13f,1.55f,2.6f),"31576b");
                Block(market,V(side*8.3f,.58f,z),V(2.35f,1.04f,5.5f),color);
                Block(market,V(side*8.3f,1.15f,z),V(2.55f,.12f,5.7f),white);
                for(int j=-3;j<=3;j++){
                    var cloth=j%2==0?white:color;
                    Block(market,V(side*8.35f,3,z+j),V(4.6f,.15f,1),cloth).RotationDegrees=V(0,0,side*10);
                    Block(market,V(side*6.1f,2.43f,z+j),V(.11f,.43f,1),cloth);
                }
                foreach(int edge in new[]{-1,1}){
                    Block(market,V(side*7.35f,1.4f,z+edge*2.6f),V(.1f,2.8f,.1f),ink);
                    Block(market,V(side*7.7f,1.42f,z+edge*1.7f),V(.85f,.42f,1.15f),"985832");
                    Block(market,V(side*7.7f,1.7f,z+edge*1.7f),V(.74f,.16f,1),edge<0?"fb9841":"85c750");
                }
            }
        }
        for(int i=0;i<5;i++){
            float z=-24-20*i;
            Block(market,V(0,5,z),V(21,.04f,.04f),ink);
            for(int j=-6;j<=6;j++){
                Block(market,V(j*.91f,4.72f,z),V(.6f,.56f,.06f),tents[(j+6+i)%4])
                    .RotationDegrees=V(0,0,j%2==0?6:-6);
            }
        }
        for(int i=0;i<Stalls.Length;i++){
            var p=Stalls[i];
            float side=Mathf.Sign(p.X);
            bays[i]=Block(market,p+V(0,.023f,0),V(5,.035f,9),"ef8027");
            foreach(int edge in new[]{-1,1}){
                Block(market,p+V(edge*2.5f,.05f,0),V(.15f,.03f,9),white);
                Block(market,p+V(0,.05f,edge*4.5f),V(5,.03f,.14f),white);
            }
            Block(market,V(side*5.6f,1.85f,p.Z-4.5f),V(.17f,3.7f,.17f),ink);
            Block(market,p+V(0,3.7f,-4.5f),V(6.6f,1,.2f),ink);
            Sign(market,$"0{i+1}   /   {(i==0?"SOL":"SAĞ")}   •   1 s",p+V(0,3.7f,-4.38f),.008f);
            var stand=V(side*7.6f,1.52f,p.Z);
            received[i]=Block(market,stand,V(.64f,.6f,.58f),"e58739");
            Block(received[i],Vector3.Zero,V(.105f,.608f,.588f),"ffe09e");
        }
        MarkBumps(market,MarketBumps);
    }
    void ResetMarket(){
        market.Visible=Market;
        market.CollisionLayer=Market?1u:0u;
        unloaded=0;
        unloading=0;
        for(int i=0;i<Stalls.Length;i++){
            received[i].Visible=false;
            bays[i].MaterialOverride=null;
            racks[i].Visible=i<packed;
            rackShapes[i].Disabled=i>=packed;
        }
    }
    void DropOff(Vector3 p,float dt){
        if(!HasStop || packed!=2)return;
        bool inside=InsideBay(p,yaw);
        unloading=inside && Mathf.Abs(speed)<.15f?unloading+dt:0;
        if(unloading<1)return;
        int i=unloaded++;
        deliveredAt[i]=condition;
        deliveredTime[i]=driveTime;
        coldMarks[3+i].Visible=rackJobs[i]==ColdId;
        received[i].MaterialOverride=wrapped[i].MaterialOverride;
        received[i].Visible=true;
        bays[i].MaterialOverride=Paint("208967");
        racks[i].Visible=false;
        rackShapes[i].Disabled=true;
        unloading=0;
        Play(Effect.Receipt);
        impact=L($"0{i+1} teslim edildi   •   Kalan yük {RemainingMass} kg",$"Delivered 0{i+1}   •   Remaining load {RemainingMass} kg");
        impactTime=1.7f;
    }
    string MarketGoal(){
        if(!HasStop)return L("03   •   Son koliyi park alanına götür","03   •   Park for the final drop");
        var p=Stalls[unloaded];
        float d=truck.Position.Z-p.Z;
        string direction=unloaded==0?L("SOL","LEFT"):L("SAĞ","RIGHT");
        if(d< -2.1f)direction=L("GERİ","REVERSE");
        return $"0{unloaded+1}   •   {direction}   {Mathf.Abs(d):0} m   /   {unloading*100:0}%";
    }
    string MarketHint(){
        var p=Stalls[unloaded];
        float d=truck.Position.Z-p.Z;
        if(unloading>0)return L("Koli indiriliyor   •   Freni bırakma","Unloading   •   Hold the brake");
        if(d< -BayDepth+HalfLength(yaw))return L("Durağı geçtin   •   Turuncu alana geri dön","Missed the stop   •   Reverse into the orange bay");
        if(Mathf.Abs(truck.Position.X-p.X)+HalfWidth(yaw)>BayWidth)
            return truck.Position.X>p.X?L("Sola yanaş","Move left"):L("Sağa yanaş","Move right");
        return L("Turuncu alanın içinde 1 saniye dur","Stop fully inside the orange bay for 1 second");
    }
}
