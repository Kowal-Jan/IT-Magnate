const {chromium}=require('playwright');
(async()=>{
const browser=await chromium.launch({channel:'chrome',headless:true,args:['--enable-unsafe-swiftshader','--disable-background-timer-throttling']});
try{
const page=await browser.newPage({viewport:{width:480,height:800}});
page.on('response',r=>{if(r.status()>=400)console.log(r.status(),r.url())});page.on('pageerror',e=>console.log(e.message.slice(0,200)));
page.on('console',m=>{if(/exception|error|fail|warning/i.test(m.text()))console.log(m.text().slice(0,200))});
let wait=t=>page.waitForTimeout(t),click=async(x,y)=>{await page.mouse.click(x,y,{delay:75});await wait(180)},shot=async name=>{await wait(350);await page.screenshot({path:'Design/'+name+'.png'})};
await page.goto('http://127.0.0.1:8123/');
await page.waitForSelector('#loading',{state:'detached',timeout:45000});await wait(4500);
await shot('menu');await click(235,657);await wait(500);await shot('start');
for(let i=0;i<4;i++)await click(214,369);
await click(74,738);await shot('lesson');await click(240,445);await wait(2500);await shot('desk');await click(74,737);await shot('store');await click(230,642);
await click(241,642);await shot('gift');await click(230,535);await wait(4200);await shot('reward');
await click(241,740);await shot('missions');await click(236,643);
await page.setViewportSize({width:1060,height:620});await wait(1000);await shot('wide');
await page.reload();await page.waitForSelector('#loading',{state:'detached',timeout:45000});await wait(4500);await shot('return');await click(795,326);await wait(800);await shot('resume');
}finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});


