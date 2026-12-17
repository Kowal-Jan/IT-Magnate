const {chromium}=require('playwright');
(async()=>{
 const b=await chromium.launch({channel:'chrome',headless:true,args:['--enable-unsafe-swiftshader']});
 try{
 const page=await b.newPage({viewport:{width:390,height:844},hasTouch:true,isMobile:true,deviceScaleFactor:1});
 page.on('pageerror',e=>console.log(e.message));page.on('response',r=>{if(r.status()>=400)console.log(r.status(),r.url())});
 const wait=t=>page.waitForTimeout(t);
 async function tap(x,y){await page.touchscreen.tap(x*.8125,97+y*.8125);await wait(190)}
 await page.goto('http://127.0.0.1:8123/');await page.waitForSelector('#loading',{state:'detached'});await wait(3500);
 await tap(230,658);await wait(650);for(let n=0;n<11;n++)await tap(200,340);
 await tap(80,734);await tap(240,445);
 await tap(240,650);await tap(224,535);await wait(4100);
 await tap(75,740);await tap(343,204);await tap(327,282);await tap(121,205);await tap(332,278);await tap(228,640);
 await tap(399,734);await tap(352,227);await tap(230,640);
 for(let n=0;n<23;n++)await tap(201,320);
 await tap(235,736);await tap(348,231);await tap(350,331);await tap(350,456);
 await wait(2500);await page.screenshot({path:"Design/chest-ready.png"});await tap(222,551);await wait(2500);await page.screenshot({path:"Design/chest-open.png"});await tap(230,640);await wait(3200);
 await page.screenshot({path:'Design/touch.png'});
 }finally{await b.close()}
})()

