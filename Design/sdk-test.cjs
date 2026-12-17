const vm=require('node:vm'),assert=require('node:assert/strict'),fs=require('node:fs');
const src=fs.readFileSync('Design/index.html','utf8').split('<script>')[1].split('</script>')[0];
let script,events=[],cb;
const player={isAuthorized:()=>true,getName:()=>'Tester'};
const sdk={features:{LoadingAPI:{ready(){events.push('ready')}},GameplayAPI:{start(){events.push('start')},stop(){events.push('stop')}}},getPlayer:async()=>player,on(){},adv:{showFullscreenAdv(o){cb=o.callbacks},showRewardedVideo(o){cb=o.callbacks}}};
const context={console,location:{hostname:'mock.invalid'},YaGames:{init:async()=>sdk},window:{addEventListener(){}},devicePixelRatio:1,document:{createElement:()=>({}),head:{append(s){script=s}},getElementById:()=>({remove(){}}),querySelector:()=>({})},createUnityInstance:async()=>({SendMessage:(o,m,a)=>events.push(m+a)})};
vm.runInNewContext(src,context);assert.equal(script.src,'/sdk.js');
(async()=>{await script.onload();let fire=context.window.neonEvent;fire(0);await new Promise(r=>setImmediate(r));fire(1);fire(2);fire(3);cb.onClose();fire(3);cb.onRewarded();cb.onClose();cb.onClose();fire(3);cb.onError();fire(4);cb.onClose(true);fire(4);cb.onOffline();assert.deepEqual(events,['ready','Platformonline','UserNameTester','start','stop','AdResult0','AdResult1','AdResult0','AdResult0','AdResult0']);console.log('SDK mock passed',events)})();


