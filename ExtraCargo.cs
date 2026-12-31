using Godot;

public partial class Main
{
    readonly Node3D[] racks=new Node3D[2];
    readonly MeshInstance3D[] wrapped=new MeshInstance3D[2];
    readonly CollisionShape3D[] rackShapes=new CollisionShape3D[2];
    readonly int[] rackJobs=new int[2];
    int packed,nextJob;
    int JobAt(int slot)=>slot==packed?job:rackJobs[slot];
    string TypeName(int id)=>L(Jobs[id].Name,JobNames[id]);
    bool Mixed=>packed>0 && (rackJobs[0]!=job || packed==2 && rackJobs[1]!=job);
    string LoadTitle=>Mixed?L($"{Count} • Karma",$"{Count} • Mixed"):$"{Count} × {JobName}";
    string Manifest(){
        if(!Mixed)return LoadTitle;
        string names=TypeName(rackJobs[0]);
        for(int i=1;i<Count;i++)names+=" + "+TypeName(JobAt(i));
        return names;
    }
    int LoadFragility{
        get{
            int risk=Cargo.Fragility;
            for(int i=unloaded;i<packed;i++)risk=Mathf.Max(risk,Jobs[rackJobs[i]].Fragility);
            return risk;
        }
    }
    void ChooseNext(Key key){
        if(!CanAdd || FixedJob)return;
        nextJob=key switch{
            Key.Key1=>0,Key.Key2=>1,Key.Key3=>2,Key.Key4=>3,
            Key.Left=>(nextJob+Jobs.Length-1)%Jobs.Length,
            Key.Right=>(nextJob+1)%Jobs.Length,
            _=>nextJob
        };
    }
    string NextBoxHint(){
        string controls=usingPad?"← →    /    Y":"1  2  3  4    /    "+Shortcut(Key.G);
        return controls+"    •    "+L("Ek koli","Extra box")+"    "+TypeName(nextJob)+
            $"    +{Jobs[nextJob].Mass} kg    +{Jobs[nextJob].Fee} TL";
    }
    int Count=>packed+1;
    int GrossFee{
        get{
            int fee=Cargo.Fee;
            for(int i=0;i<packed;i++)fee+=Jobs[rackJobs[i]].Fee;
            return fee;
        }
    }
    int LoadMass{
        get{
            int mass=Cargo.Mass;
            for(int i=0;i<packed;i++)mass+=Jobs[rackJobs[i]].Mass;
            return mass;
        }
    }
    bool CanAdd=>(!FixedJob || Count<Needed) && packed<racks.Length && !driving && !held && tied && settled>.65f;
    void BuildRacks(){
        for(int i=0;i<racks.Length;i++){
            var center=V(i==0?-.49f:.49f,1.16f,-.43f);
            var pile=racks[i]=new Node3D{Position=center,Visible=false};
            truck.AddChild(pile);
            wrapped[i]=Block(pile,Vector3.Zero,V(.64f,.6f,.58f),"e58739");
            Block(pile,Vector3.Zero,V(.105f,.608f,.588f),"ffe09e");
            Block(pile,V(0,.32f,0),V(.7f,.04f,.11f),"ec3441");
            foreach(int side in new[]{-1,1})
                Block(pile,V(.335f*side,0,0),V(.04f,.65f,.11f),"ec3441");
            Sign(pile,$"0{i+1}",V(-.17f,0,.3f),.002f,"23344a");
            var collider=rackShapes[i]=new CollisionShape3D{
                Shape=new BoxShape3D{Size=V(.7f,.63f,.59f)},Position=center,Disabled=true};
            truck.AddChild(collider);
        }
    }
    void ClearRacks(){
        for(int i=0;i<racks.Length;i++){
            racks[i].Visible=false;
            rackShapes[i].Disabled=true;
        }
        if(packed>0)SelectJob(rackJobs[0]);
        packed=0;
    }
    void RequestNext(){
        if(!CanAdd)return;
        coldMarks[1+packed].Visible=job==ColdId;
        rackJobs[packed]=job;
        wrapped[packed].MaterialOverride=carton.MaterialOverride;
        racks[packed].Visible=true;
        rackShapes[packed].Disabled=false;
        packed++;
        Tie(false);
        if(!FixedJob)SelectJob(nextJob);
        box.Position=V(0,.33f,3.25f);
        box.Rotation=Vector3.Zero;
        box.GravityScale=1;
        settled=0;
        toggle=false;
        locked=true;
        Play(Effect.Receipt);
    }
}
