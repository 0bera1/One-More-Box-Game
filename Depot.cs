using Godot;

public partial class Main
{
    void DecorateYard(StaticBody3D yard){
        const string gold="ffb12e",navy="183644",white="fff1cf",orange="ea622c";
        Block(yard,V(0,4.09f,4),V(8.4f,.2f,8.55f),navy);
        Block(yard,V(0,2.82f,-.14f),V(5.8f,.72f,.09f),navy);
        yard.AddChild(new Label3D{Text="ONE MORE BOX!",Position=V(0,2.82f,-.2f),
            RotationDegrees=V(0,180,0),FontSize=64,PixelSize=.007f,OutlineSize=0,Modulate=new Color(gold)});
        for(int i=0;i<3;i++){
            Block(yard,V(0,3.95f,1.5f+i*2.5f),V(6,.08f,.23f),white);
            yard.AddChild(new OmniLight3D{Position=V(0,3.5f,1.5f+i*2.5f),
                LightEnergy=.85f,OmniRange=5,LightColor=new Color("ffecd0")});
        }
        foreach(int side in new[]{-1,1}){
            Block(yard,V(side*.64f,1.19f,.13f),V(.14f,2.38f,.08f),gold);
            Block(yard,V(side*2.3f,1.35f,.13f),V(1.8f,.69f,.08f),navy);
            Sign(yard,side<0?"→    01":"01    ←",V(side*2.3f,1.35f,.18f),.007f,"ffd55b");
            for(int n=0;n<3;n++){
                var p=V(side*2.48f,0,-3.7f-n*2.3f);
                Block(yard,p+V(0,.05f,0),V(.48f,.1f,.48f),navy);
                void Ring(float y,float a,float b,float h,string color){
                    yard.AddChild(new MeshInstance3D{Position=p+V(0,y,0),Mesh=new CylinderMesh{
                        RadialSegments=10,BottomRadius=a,TopRadius=b,Height=h,Material=Paint(color)}});
                }
                Ring(.215f,.2f,.139f,.23f,orange);
                Ring(.393f,.14f,.104f,.13f,white);
                Ring(.555f,.105f,.05f,.2f,orange);
            }
            Block(yard,V(side*9,.09f,-7),V(2.6f,.18f,3.2f),"8c6c4b");
            for(int j=0;j<3;j++){
                var p=V(side*9,.72f+j*1.09f,-7);
                Block(yard,p,V(2.3f,1.06f,2.65f),j%2==0?"bd6e36":"cf9154",true);
                Block(yard,p,V(.22f,1.07f,2.67f),white);
                Block(yard,p,V(2.32f,1.08f,.19f),navy);
            }
        }
    }
}
