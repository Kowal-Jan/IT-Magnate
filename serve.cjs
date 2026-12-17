const http=require('node:http'),fs=require('node:fs'),path=require('node:path');
const root=path.join(__dirname,'Web');
const types={'.html':'text/html; charset=utf-8','.js':'application/javascript','.wasm':'application/wasm','.data':'application/octet-stream'};
const port=Number(process.argv[2]||8123);
http.createServer((req,res)=>{
 let url=req.url.split('?')[0];if(url==='/')url='/index.html';
 if(!/^\/(index\.html|Build\/Web\.[\w.]+)$/.test(url)){res.writeHead(404);res.end();return}
 let file=path.join(root,url);
 fs.stat(file,(err,stat)=>{
 if(err){res.writeHead(404);res.end();return}
 res.writeHead(200,{'Content-Type':types[path.extname(file)],'Content-Length':stat.size,'Cache-Control':'no-store'});
 fs.createReadStream(file).pipe(res);
 });
}).listen(port,'127.0.0.1',()=>{const url='http://127.0.0.1:'+port;console.log(url);if(process.argv[3]==='open')require('node:child_process').execFile('explorer.exe',[url])});

