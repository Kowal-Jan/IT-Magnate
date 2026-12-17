const {chromium}=require('playwright');
(async()=>{
 const b=await chromium.launch({channel:'chrome',args:['--enable-unsafe-swiftshader']});
 try{
 const p=await b.newPage({viewport:{width:720,height:1280}});
 p.on('pageerror',console.error);
 p.on('console',m=>{if(/exception|shader error/i.test(m.text()))console.log(m.text().slice(0,200))});
 let wait=t=>p.waitForTimeout(t);
 async function tap(x,y){await p.mouse.click(x*1.5,40+y*1.5,{delay:75});await wait(150)}
 async function shot(n){await wait(320);await p.screenshot({path:n+'.png'})}
 async function pair(n){
  await shot('Yandex/mobile-'+n);
  await p.setViewportSize({width:1280,height:720});await wait(750);await shot('Yandex/pc-'+n);
  await p.setViewportSize({width:720,height:1280});await wait(750)
 }
 await p.goto('http://127.0.0.1:8123/');await p.waitForSelector('#loading',{state:'detached'});await wait(3200);
 await tap(230,658);await wait(700);
 for(let i=0;i<3;i++)await tap(220,340);
 await tap(106,730);await tap(230,446);await wait(2600);await pair('room');
 await tap(66,160);await shot('Design/prestige');await tap(236,643);
 await tap(223,648);await tap(220,463);await wait(2550);
 await tap(80,734);await pair('shop');await tap(330,278);await tap(236,643);
 for(let i=0;i<29;i++)await tap(220,340);
 await shot('Design/pulse');await wait(450);await shot('Design/pulse2');
 await tap(241,735);await pair('quests');await tap(236,643);
 await tap(66,160);await pair('prestige');
 }finally{await b.close()}
})()
