const {chromium}=require("playwright");
(async()=>{
 const b=await chromium.launch({channel:"chrome",args:["--enable-unsafe-swiftshader"]});
 try{
 const p=await b.newPage({viewport:{width:1440,height:810}});
 p.on("pageerror",console.error);
 p.on("console",m=>{if(/exception|error|shader/i.test(m.text()))console.log(m.text().slice(0,200))});
 await p.goto("http://127.0.0.1:8123/");
 await p.waitForSelector("#loading",{state:"detached"});
 await p.waitForTimeout(3800);
 await p.screenshot({path:"Design/desktop-menu.png"});
 await p.mouse.click(1080,425,{delay:110});
 await p.waitForTimeout(800);
 await p.mouse.click(1297,612,{delay:110});
 await p.waitForTimeout(750);
 await p.screenshot({path:"Design/desktop-game.png"});
 for(let [width,height] of [[1024,768],[1680,720]]){
  await p.setViewportSize({width,height});
  await p.waitForTimeout(850);
  await p.screenshot({path:"Design/desktop-"+width+".png"});
 }
 }finally{await b.close()}
})()

