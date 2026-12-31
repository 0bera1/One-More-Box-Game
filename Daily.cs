using Godot;

public partial class Main
{
    const int DailyReward=250;
    Button dailyButton;
    int dailyDay,lastClaimed,dailyPay,dailyWins;
    bool daily,previousRain;
    int previousJob;
    Mission previousMission;
    bool FixedJob=>onShift || daily;
    static int Today=>(int)(System.DateTimeOffset.UtcNow.ToUnixTimeSeconds()/86400);
    static Order Challenge(int day){
        // Cycle through every route once a week and change the cargo on the next lap.
        var route=(Mission)((day*3+1)%Routes.Length);
        int cargo=(day+day/7)%Jobs.Length;
        int quantity=route==Mission.Market?3:1+(day+day/5)%2;
        return new Order(route,cargo,quantity);
    }
    bool DailyWet=>dailyDay%2==0;
    string DailyName=>L("Günün işi","Daily job");
    string DailyDate=>System.DateTime.UnixEpoch.AddDays(dailyDay).ToString("dd MMM");
    void ApplyDaily(){
        var order=Challenge(dailyDay);
        mission=order.Trip;
        SelectJob(order.CargoId);
        rain=DailyWet;
    }
    void ToggleDaily(){
        daily=!daily;
        if(daily){
            previousRain=rain;
            previousJob=job;
            previousMission=mission;
            dailyDay=Today;
        }else{
            rain=previousRain;
            mission=previousMission;
            SelectJob(previousJob);
        }
        Reset();
        RefreshMenu();
    }
    void ShowDaily(){
        dailyButton.Visible=briefing;
        dailyButton.Text=(usingPad?"LB+Y":"J")+"   "+(daily?L("Geri","Return"):DailyName);
        weatherButton.Disabled=daily;
        if(!daily || !briefing)return;
        foreach(var row in rows)row.Visible=false;
        shiftButton.Visible=false;
        lines[0].Text=$"{DailyName}    /    {DailyDate} UTC";
        lines[3].Text=$"{Needed} × {JobName}    /    {RouteName}    /    {Cargo.Fee*Needed} TL";
        lines[8].Text=lastClaimed>=dailyDay?L("Bugünün primi alındı. Normal ücretle tekrar oynayabilirsin.","Daily bonus claimed. You can replay for regular pay."):
            L($"Hasarsız bitir ve rota hedefini tuttur   •   +{DailyReward} TL",$"Deliver intact and meet the route goal   •   +{DailyReward} TL");
        weatherButton.Text=L("Sabit hava    /    ","Fixed weather    /    ")+(rain?L("Yağmur","Rain"):L("Açık","Clear"));
    }
    void SettleDaily(){
        if(!daily || saveFailed || !done || lost || lastClaimed>=dailyDay || condition!=100)return;
        var order=Challenge(dailyDay);
        if(mission!=order.Trip || job!=order.CargoId || Count!=order.Quantity || Mixed || rain!=DailyWet)return;
        if(mission!=Mission.Local && (Bonus()==0 || mission==Mission.Slalom && hits!=3))return;
        lastClaimed=dailyDay;
        dailyPay=DailyReward;
        dailyWins++;
    }
    void DailyReceipt(){
        if(!daily || lost)return;
        if(dailyPay>0){
            bill[5].Text+=L($"    /    Günlük +{dailyPay} TL",$"    /    Daily +{dailyPay} TL");
            bill[7].Text=L($"Günün işi tamamlandı    •    Toplam {dailyWins}",$"Daily job complete    •    Total {dailyWins}");
        }else if(lastClaimed>=dailyDay)bill[7].Text=L("Günlük prim daha önce alındı.","Daily bonus already collected.");
        else bill[7].Text=L("Günlük prim için hasarsız bitir ve tüm rota hedeflerini tuttur.","Deliver intact and complete every route goal for the daily bonus.");
    }
}
