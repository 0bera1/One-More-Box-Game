using Godot;
using System.Collections.Generic;

public partial class Main
{
    readonly StaticBody3D forest=new();
    bool Woodland=>mission==Mission.Forest;
    static readonly float[] ForestBumps={-25,-80,-135};
    static float Bend(float z){
        if(z>=-20 || z<=-140)return 0;
        float s=Mathf.Sin((-z-20)*Mathf.Tau/120);
        return 9*s*s*s;
    }
    float CenterAt(float z)=>Woodland?Bend(z):0;
    static float Tangent(float z)=>Mathf.Atan((Bend(z+.5f)-Bend(z-.5f)));
    string BendAdvice(){
        float delta=Bend(truck.Position.Z-12)-Bend(truck.Position.Z);
        if(Mathf.Abs(delta)<1)return L("Düz devam et","Straight ahead");
        return delta>0?L("Sağ viraj   ›››","Right bend   ›››"):L("‹‹‹   Sol viraj","‹‹‹   Left bend");
    }
    void RoadStrip(float left,float y1,float right,float y2,string color){
        using var mesh=new SurfaceTool();
        mesh.Begin(Mesh.PrimitiveType.Triangles);
        var paint=Paint(color);
        paint.CullMode=BaseMaterial3D.CullModeEnum.Disabled;
        mesh.SetMaterial(paint);
        for(int z=-12;z> -168;z--){
            var a=V(Bend(z)+left,y1,z);
            var b=V(Bend(z)+right,y2,z);
            var c=V(Bend(z-1)+left,y1,z-1);
            var d=V(Bend(z-1)+right,y2,z-1);
            mesh.AddVertex(a);mesh.AddVertex(c);mesh.AddVertex(b);
            mesh.AddVertex(b);mesh.AddVertex(c);mesh.AddVertex(d);
        }
        mesh.GenerateNormals();
        mesh.Index();
        forest.AddChild(new MeshInstance3D{Mesh=mesh.Commit()});
    }
    void Pines(){
        var trunks=new List<Transform3D>();
        var leaves=new List<Transform3D>();
        var random=new System.Random(742);
        foreach(int side in new[]{-1,1})
            for(int i=0;i<100;i++){
                float z=-15-i*1.65f;
                float x=Bend(z)+side*(9+random.NextSingle()*16);
                float height=4+random.NextSingle()*7;
                var basis=Basis.Identity.Scaled(V(height*.28f,height,height*.28f));
                trunks.Add(new Transform3D(basis,V(x,height*.17f,z)));
                leaves.Add(new Transform3D(basis,V(x,height*.57f,z)));
            }
        void Grove(List<Transform3D> transforms,float top,float bottom,float h,string color){
            var tree=new CylinderMesh{RadialSegments=7,TopRadius=top,BottomRadius=bottom,Height=h,Material=Paint(color)};
            // Trees are sorted along each side of the road. Cull in small groves.
            for(int first=0;first<transforms.Count;first+=20){
                var mesh=new MultiMesh{TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                    Mesh=tree,InstanceCount=Mathf.Min(20,transforms.Count-first)};
                for(int i=0;i<mesh.InstanceCount;i++)mesh.SetInstanceTransform(i,transforms[first+i]);
                forest.AddChild(new MultiMeshInstance3D{Multimesh=mesh});
            }
        }
        Grove(trunks,.09f,.13f,.35f,"764d31");
        Grove(leaves,0,.78f,.8f,"236454");
        for(int i=0;i<leaves.Count;i++){
            var t=leaves[i];
            t.Origin.Y+=t.Basis.Y.Length()*.24f;
            leaves[i]=t;
        }
        Grove(leaves,0,.57f,.58f,"388366");
    }
    void BuildForest(){
        AddChild(forest);
        Block(forest,V(0,-.16f,-90),V(150,.3f,156),"75894a",true);
        Block(forest,V(0,1,-168),V(70,2,.25f),"355248",true);
        RoadStrip(-5.95f,0,5.95f,0,"4a5662");
        RoadStrip(-.075f,.012f,.075f,.012f,"ffc254");
        for(int side=-1;side<=1;side+=2){
            RoadStrip(5.45f*side,.014f,5.62f*side,.014f,"fff1ce");
            RoadStrip(side*5.9f,.33f,side*5.9f,.64f,"c2d0c8");
            RoadStrip(side*5.8f,.65f,side*6,.65f,"8fabb5");
            for(int z=-14;z> -168;z-=4){
                float x=Bend(z)+side*5.95f;
                Block(forest,V(x,.35f,z),V(.16f,.7f,.18f),"425058");
                Block(forest,V(x,.72f,z),V(.19f,.19f,.19f),side>0?"fff2c4":"eb5837");
            }
            for(int j=0;j<7;j++){
                float height=12+(j*11)%24;
                forest.AddChild(new MeshInstance3D{Position=V(side*(39+j%3*8),0,-34-j*24),
                    Mesh=new CylinderMesh{TopRadius=2,BottomRadius=24,Height=height*2,RadialSegments=6,Material=Paint("618180")}});
            }
        }
        Pines();
        foreach(float z in new[]{-30f,-52,-91,-112}){
            int sign=Bend(z-10)>Bend(z)?1:-1;
            var p=V(Bend(z)-sign*5.35f,1.8f,z);
            Block(forest,p,V(1.4f,.86f,.12f),"172c3a");
            Block(forest,p+V(0,-.9f,0),V(.12f,1.8f,.1f),"172c3a");
            Sign(forest,sign>0?"›››":"‹‹‹",p+V(0,0,.08f),.012f,"ffce45");
        }
        MarkBumps(forest,ForestBumps);
    }
    Vector3 ForestStep(Vector3 from,Vector3 pos,float angle,float dt){
        // Limit the truck by all four corners, including when reversing.
        void Limits(float heading,out float min,out float max){
            min=float.NegativeInfinity;
            max=float.PositiveInfinity;
            var basis=new Basis(Vector3.Up,heading);
            for(int i=0;i<4;i++){
                var corner=basis*V((i&1)==0?1.2f:-1.2f,0,i<2?2.4f:-2.4f);
                float center=Bend(pos.Z+corner.Z)-corner.X;
                min=Mathf.Max(min,center-HalfRoad);
                max=Mathf.Min(max,center+HalfRoad);
            }
        }
        Limits(angle,out float left,out float right);
        if(pos.X<left || pos.X>right){
            float side=pos.X<left?-1:1;
            float closing=(pos.X-Bend(pos.Z))-(from.X-Bend(from.Z));
            float heading=Tangent(pos.Z);
            if(closing*side>0){
                HitBarrier(closing*side/dt);
                speed*=Mathf.Clamp(Mathf.Cos(angle-heading),.1f,1);
                angle=Mathf.MoveToward(angle,heading,dt*2.7f);
                Limits(angle,out left,out right);
            }
            pos.X=Mathf.Clamp(pos.X,left,right);
        }
        yaw=angle;
        return pos;
    }
}
