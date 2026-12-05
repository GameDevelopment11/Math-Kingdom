using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Controlled arithmetic/route model: travel time is estimated, not measured physics.
public class BalanceTests {
 static int[] Plan(int[] a,int target,bool advanced) {
  if(!advanced) return Enumerable.Range(0,a.Length).ToArray();
  int best=-1, count=int.MaxValue;
  for(int mask=0;mask<(1<<a.Length);mask++) {
   int sum=0,n=0;for(int i=0;i<a.Length;i++)if((mask&(1<<i))!=0){sum+=a[i];n++;}
   if(sum==target && n<count){best=mask;count=n;}
  }
  return best<0?Array.Empty<int>():Enumerable.Range(0,a.Length).Where(i=>(best&(1<<i))!=0).ToArray();
 }
 [Test] public void StrategiesDiffer(){CollectionAssert.AreEqual(new[]{1,3},Plan(new[]{2,3,5,7,8},10,true));Assert.AreEqual(5,Plan(new[]{2,3,5,7,8},10,false).Length);}
 [Test] public void ParameterSweep(){
  var root=new GameObject("Balance session");
  try {
   var session=root.AddComponent<Session>(); int changes=0;session.Changed+=s=>changes++;
   var world=root.AddComponent<GameBootstrap>();
   var levels=new UnityEditor.SerializedObject(world).FindProperty("levels");
   Debug.Log("BALANCE,level,bot,speed,timer,gap,extra,won,elapsed,sum,events");
   for(int l=0;l<levels.arraySize;l++) {
    var level=levels.GetArrayElementAtIndex(l);var nums=level.FindPropertyRelative("numbers");
    int[] baseline=Enumerable.Range(0,nums.arraySize).Select(i=>nums.GetArrayElementAtIndex(i).intValue).ToArray();
    int target=level.FindPropertyRelative("target").intValue;float width=level.FindPropertyRelative("width").floatValue;
    float originalGap=level.FindPropertyRelative("gap").floatValue;float timer=level.FindPropertyRelative("seconds").floatValue;
    foreach(bool advanced in new[]{false,true})foreach(float speed in new[]{4f,6f,8f})foreach(float scale in new[]{.25f,.5f,1f})foreach(float gap in new[]{originalGap,originalGap+.5f})foreach(int extra in new[]{0,1,2}) {
     var values=baseline.Concat(Enumerable.Repeat(target+1,extra)).ToArray();var plan=Plan(values,target,advanced);
     changes=0;session.Begin(target,timer*scale);float elapsed=0;
     for(int i=0;i<values.Length && session.State==Session.Phase.Playing;i++) {
      float dt=((i==0?2.5f+width/2:width)+gap)/speed+.5f;elapsed+=dt;session.Tick(dt);
      if(plan.Contains(i))session.Collect(values[i]);
     }
     if(session.State==Session.Phase.Playing){float dt=(width/2+2+gap)/speed;elapsed+=dt;session.Tick(dt);session.Gate();}
     Debug.Log(FormattableString.Invariant($"BALANCE,{l},{(advanced?"advanced":"simple")},{speed},{timer*scale},{gap},{extra},{session.State==Session.Phase.Won},{elapsed:F2},{session.Sum},{changes}"));
     Assert.AreNotEqual(Session.Phase.Playing,session.State);
     if(advanced && elapsed<timer*scale)Assert.AreEqual(Session.Phase.Won,session.State);
    }
   }
  }finally{UnityEngine.Object.DestroyImmediate(root);}
 }
}
