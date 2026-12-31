using Godot;
using System.Collections.Generic;

public partial class Main
{
    int batches,instances;
    void BatchScenery(Node3D parent){
        var groups=new Dictionary<(Material Paint,int Segment),List<MeshInstance3D>>();
        foreach(var node in parent.GetChildren()){
            if(node is not MeshInstance3D item || item.Mesh is not BoxMesh mesh ||
                item.MaterialOverride!=null || item.GetChildCount()!=0 || !item.Visible ||
                item==stopZone || item==bays[0] || item==bays[1])continue;
            var key=(mesh.Material,Mathf.FloorToInt((12-item.Position.Z)/40));
            if(!groups.TryGetValue(key,out var list)){
                list=new List<MeshInstance3D>();
                groups.Add(key,list);
            }
            list.Add(item);
        }
        foreach(var pair in groups){
            var list=pair.Value;
            if(list.Count<4)continue;
            var group=new MultiMesh{
                TransformFormat=MultiMesh.TransformFormatEnum.Transform3D,
                Mesh=new BoxMesh{Size=Vector3.One,Material=pair.Key.Paint},
                InstanceCount=list.Count
            };
            for(int i=0;i<list.Count;i++){
                var item=list[i];
                var t=item.Transform;
                t.Basis=t.Basis.ScaledLocal(((BoxMesh)item.Mesh).Size);
                group.SetInstanceTransform(i,t);
                item.Visible=false;
                item.QueueFree();
            }
            parent.AddChild(new MultiMeshInstance3D{Multimesh=group});
            batches++;
            instances+=list.Count;
        }
    }
    async void ProfileScenery(){
        // Keep one view fixed per location. Compare submission counts, not FPS.
        SetPhysicsProcess(false);
        ResumeGame();
        rain=false;
        showMap=true;
        showPace=false;
        GD.Print($"QUALITY {quality} BATCHES {batches} instances {instances}");
        foreach(Mission route in new[]{Mission.Local,Mission.Slalom,Mission.Coast,Mission.Port,Mission.Forest,Mission.Market}){
            mission=route;
            Reset();
            truck.Position=V(0,0,-16);
            box.Position=truck.Position+V(0,1.16f,1);
            Tie(true);
            StartDrive();
            Instruments(0);
            for(int n=0;n<12;n++)await ToSignal(RenderingServer.Singleton,RenderingServer.SignalName.FramePostDraw);
            double calls=Performance.GetMonitor(Performance.Monitor.RenderTotalDrawCallsInFrame);
            double primitives=Performance.GetMonitor(Performance.Monitor.RenderTotalPrimitivesInFrame);
            GD.Print($"DRAW {mission} {calls} calls {primitives} primitives");
        }
        GetTree().Quit();
    }
}
