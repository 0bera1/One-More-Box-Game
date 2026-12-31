using Godot;

public partial class Main
{
    enum PartId { Strap, Brakes, Dampers }
    static readonly int[] Prices={UpgradePrice,600,900};
    PartId part;
    bool brakes,dampers,workshop,confirmPart;
    Button garageTab;
    readonly Node3D brakeTrim=new(),damperTrim=new();
    void BuildParts(){
        truck.AddChild(brakeTrim);
        truck.AddChild(damperTrim);
        for(int side=-1;side<=1;side+=2){
            Block(brakeTrim,V(side*1.21f,.91f,-1.65f),V(.04f,.055f,1.4f),"ec3940");
            for(int i=0;i<3;i++)
                Block(damperTrim,V(side*1.208f,1.07f,1.9f-i*.2f),V(.025f,.36f,.095f),"39edd4").RotationDegrees=V(-22,0,0);
        }
        UpdateTrim();
    }
    void UpdateTrim(){
        brakeTrim.Visible=brakes;
        damperTrim.Visible=dampers;
    }
    bool Equipped(PartId id)=>id switch{PartId.Strap=>reinforced,PartId.Brakes=>brakes,_=>dampers};
    bool CanPurchase(PartId id)=>!saveFailed && !locked && !Equipped(id) && cash>=Prices[(int)id];
    void Purchase(PartId id){
        if(!CanPurchase(id))return;
        int cost=Prices[(int)id];
        cash-=cost;
        void Install(bool enabled){
            switch(id){
                case PartId.Strap:reinforced=enabled;break;
                case PartId.Brakes:brakes=enabled;break;
                case PartId.Dampers:dampers=enabled;break;
            }
            UpdateTrim();
        }
        Install(true);
        SaveCareer();
        if(saveFailed){
            Install(false);
            cash+=cost;
        }else Play(Effect.Receipt);
    }
    void ShowPart(){
        var name=part switch{
            PartId.Strap=>L("Güçlü kayış","Heavy-duty strap"),
            PartId.Brakes=>L("Fren kiti","Brake kit"),
            _=>L("Amortisörler","Shock absorbers")
        };
        var benefit=part switch{
            PartId.Strap=>L("Kayış aşınması yarıya iner","Halves strap wear"),
            PartId.Brakes=>L("Fren kuvveti %25 artar","25% more braking force"),
            _=>L("Tümseklerde koli hasarı %25 azalır","25% less bump damage")
        };
        int price=Prices[(int)part];
        string status=saveFailed?L("Kayıt kapalı","Saving disabled"):Equipped(part)?L("Takılı","Installed"):
            price>cash?L($"{price-cash} TL eksik",$"Need {price-cash} TL more"):$"{price} TL";
        paintName.Text=$"{(int)part+1} / {Prices.Length}    {name}     •     {status}";
        unlockInfo.Text=L($"Bakiye {cash} TL",$"Balance {cash} TL")+"     /     "+benefit;
        applyPaint.Disabled=!CanPurchase(part);
        applyPaint.Text=(usingPad?"A":"Enter")+"   "+(confirmPart?L("Onayla","Confirm"):L("Satın al","Buy"));
        if(confirmPart)unlockInfo.Text=L($"Kalıcı yükseltme • {price} TL öde   /   Kalan {cash-price} TL",$"Permanent upgrade • Pay {price} TL   /   Remaining {cash-price} TL");
    }
    bool WorkshopKey(Key key){
        if(key==Key.Tab){
            workshop=!workshop;
            confirmPart=false;
            RefreshPaint();
            return true;
        }
        if(!workshop)return false;
        if(key==Key.Left || key==Key.Right){
            int n=Prices.Length;
            part=(PartId)(((int)part+n+(key==Key.Left?-1:1))%n);
            confirmPart=false;
        }else if(key==Key.Enter && CanPurchase(part)){
            if(confirmPart)Purchase(part);
            confirmPart=!confirmPart;
        }else if(key==Key.Escape && confirmPart)confirmPart=false;
        else return key==Key.Enter;
        RefreshPaint();
        return true;
    }
}
