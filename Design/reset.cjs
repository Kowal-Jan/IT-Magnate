const {chromium}=require('playwright');
(async()=>{
 const b=await chromium.launch({channel:'chrome',args:['--enable-unsafe-swiftshader']});
 try{
 const p=await b.newPage({viewport:{width:480,height:800}});
 p.on('pageerror',console.error);
 const wait=t=>p.waitForTimeout(t);
 async function shot(n){await wait(300);await p.screenshot({path:'Design/reset-'+n+'.png'})}
 async function click(x,y){await p.mouse.click(x,y,{delay:90});await wait(270)}
 async function load(){await p.waitForSelector('#loading',{state:'detached',timeout:45000});await wait(3600)}
 await p.goto('http://127.0.0.1:8123/');await load();
 await click(239,659);await wait(500);
 for(let i=0;i<3;i++)await click(230,337);
 await click(141,725);await click(240,446);await wait(400);
 await click(427,42);await click(240,250);await shot('settings');
 await click(240,512);await shot('confirm');
 await click(240,512);await click(240,646);await shot('cancel');
 await click(427,42);await click(240,514);await click(240,615);await shot('new');
 await wait(1200);await p.reload();await load();await shot('saved');await click(239,659);await wait(500);await shot('reload');
 }finally{await b.close()}
})()
