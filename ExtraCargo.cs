using Godot;

public partial class Main
{
    readonly Node3D[] racks=new Node3D[2];
    readonly MeshInstance3D[] wrapped=new MeshInstance3D[2];
    readonly CollisionShape3D[] rackShapes=new CollisionShape3D[2];
    int packed;
    int Count=>packed+1;
    int GrossFee=>Cargo.Fee*Count;
    int LoadMass=>Cargo.Mass*Count;
    bool CanAdd=>(!onShift || Count<Needed) && packed<racks.Length && !driving && !held && tied && settled>.65f;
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
            Sign(pile,$"0{i+1}",V(.17f,0,.3f),.002f,"23344a");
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
        packed=0;
    }
    void RequestNext(){
        if(!CanAdd)return;
        wrapped[packed].MaterialOverride=carton.MaterialOverride;
        racks[packed].Visible=true;
        rackShapes[packed].Disabled=false;
        packed++;
        Tie(false);
        box.Position=V(0,.33f,3.25f);
        box.Rotation=Vector3.Zero;
        box.GravityScale=1;
        settled=0;
        toggle=false;
        locked=true;
        Play(Effect.Receipt);
    }
}
