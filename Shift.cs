using Godot;

public partial class Main
{
    readonly record struct Order(Mission Trip,int CargoId,int Quantity);
    static readonly Order[] Orders={
        new(Mission.Local,0,1),new(Mission.Express,1,1),new(Mission.Coast,2,2),
        new(Mission.Slalom,0,2),new(Mission.Port,1,1),new(Mission.Coast,0,3),
        new(Mission.Express,2,2),new(Mission.Port,0,3),new(Mission.Slalom,1,2)
    };
    Button shiftButton;
    bool onShift,orderAccepted;
    int completedOrders,shiftPay;
    Order CurrentOrder=>Orders[completedOrders%Orders.Length];
    int Needed=>daily?Challenge(dailyDay).Quantity:onShift?CurrentOrder.Quantity:Market?3:1;
    bool ReadyToLeave=>Count>=Needed;
    string ShiftNumber=>L($"Vardiya {completedOrders/3+1}",$"Shift {completedOrders/3+1}");
    void PrepareOrder(){
        if(daily){ApplyDaily();return;}
        if(!onShift)return;
        mission=CurrentOrder.Trip;
        SelectJob(CurrentOrder.CargoId);
    }
    void SwitchMode(){
        onShift=!onShift;
        Reset();
        SaveCareer();
        RefreshMenu();
    }
    void ShowShift(){
        shiftButton.Visible=briefing;
        shiftButton.Text=(usingPad?"RS":"V")+"    "+(onShift?L("Serbest oyun","Free play"):ShiftNumber);
        if(!onShift || !briefing)return;
        lines[0].Text=$"{ShiftNumber}    /    {completedOrders%3+1} • 3";
        lines[3].Text=$"{Needed} × {JobName}    /    {RouteName}    /    {Cargo.Fee*Needed} TL";
        lines[8].Text=L("En az %80 sağlam teslim et   •   Üç siparişe +300 TL","Deliver at least 80% intact   •   +300 TL for three orders");
        foreach(var row in rows)row.Visible=false;
    }
    void SettleOrder(){
        if(daily || !onShift || !done || lost || orderAccepted || condition<80)return;
        var order=CurrentOrder;
        if(Mixed || mission!=order.Trip || job!=order.CargoId || Count!=order.Quantity)return;
        orderAccepted=true;
        completedOrders++;
        if(completedOrders%3==0)shiftPay=300;
    }
    void OrderReceipt(){
        if(daily || !onShift || lost)return;
        if(!orderAccepted){
            bill[7].Text=L("Sağlamlık %80 altında   •   Siparişi yeniden dene","Below 80% intact   •   Retry this order");
            return;
        }
        bill[5].Text+=L($"    /    Vardiya primi +{shiftPay} TL",$"    /    Shift bonus +{shiftPay} TL");
        bill[7].Text=shiftPay>0?L("Vardiya tamamlandı!","Shift complete!"):
            L($"Sipariş tamamlandı   •   {completedOrders%3}/3",$"Order complete   •   {completedOrders%3}/3");
    }
}
