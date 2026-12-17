using System;
using UnityEngine;
[Serializable]
public class Progress {
 public double money,total,lifetime,today;
 public long last;
 public int day,streak,daily,quests,awards,clicks,taps,buys,purchases,stars;
 public int[] ranks=new int[8];
 public bool mute,helpDone;
 public float boost;
 public static long Now=>DateTimeOffset.UtcNow.ToUnixTimeSeconds();
 public static int Day=>(int)(Now/86400);
 public static Progress Load(){
  var data=JsonUtility.FromJson<Progress>(PlayerPrefs.GetString("neon2","{}"))??new Progress();
  if(data.ranks==null || data.ranks.Length!=8)data.ranks=new int[8];
  if(data.unlocked==0 && data.helpDone && !PlayerPrefs.HasKey("balance2")){
   data.unlocked=data.total>=1000000?4:data.total>=75000?3:data.total>=5000?2:data.total>=350?1:0;
   data.Save();
  }
  PlayerPrefs.SetInt("balance2",1);
  data.Roll(); return data;
 }
 public void Roll(){
  if(day==Day)return;
  day=Day;taps=buys=quests=0;today=0;
  if(daily<day-1)streak=0;
 }
 public void Save(){last=Now;PlayerPrefs.SetString("neon2",JsonUtility.ToJson(this));PlayerPrefs.Save();}
 public readonly static string[] Names={"Клавиатура","Мышь","Монитор","Нейросеть","Фриланс","Стажёр","Сервер","Приложение"};
 public readonly static int[] Base={15,180,2100,28000,40,520,6000,75000},Power={1,9,80,900,2,24,280,3500};
 public double Cost(int i)=>Math.Ceiling(Base[i]*Math.Pow(1.48,ranks[i]));
 public double Rate(int start){
  double n=start==0?1:0;for(int i=start;i<start+4;i++) n+=Power[i]*ranks[i];
  return n*(1+stars);
 }
 public double Tap=>Rate(0)*(boost>0?3:1);
 public double Auto=>Rate(4);
 public double Prize=>Math.Min(Goal(Stage)*.035,Math.Max(25,Math.Round((Auto+Rate(0)*2)*8)));
 public void Earn(double n){money+=n;total+=n;lifetime+=n;today+=n;}
 public static readonly int[] Goals={1800,14500,85000,420000,420000};
 public double Goal(int index,int extraStars=0)=>Goals[index]*(1d+stars+extraStars);
 public static readonly int[] DailyTargets={30,3,200};
 public bool HasReward=>quests==7 || ((quests&1)==0 && taps>=DailyTargets[0])
  || ((quests&2)==0 && buys>=DailyTargets[1]) || ((quests&4)==0 && today>=DailyTargets[2]);
 public bool Prestige(){
  if(Stage!=4)return false;
  stars++;unlocked=0;ranks=new int[8];money=total=boost=0;
  return true;
 }
 public int unlocked;
 public int Stage {
  get {while(unlocked<4 && total>=Goal(unlocked))unlocked++;return unlocked;}
 }
 public bool Buy(int i){
  if(money<Cost(i))return false;
  money-=Cost(i);ranks[i]++;buys++;purchases++;Save();return true;
 }
}

