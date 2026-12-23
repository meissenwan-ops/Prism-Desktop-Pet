const {chromium}=require('playwright-core'), assert=require('node:assert/strict'),path=require('node:path');
const url=require('node:url').pathToFileURL(path.resolve(__dirname,'../../build/Prism.html')).href;
(async()=>{
const browser=process.argv.includes('wk')?await require('playwright-core').webkit.launch({headless:true}):await chromium.launch({executablePath:process.env.CHROME,headless:true});
try{for(const lang of ['en','zh'])for(const mode of ['touch','native','web']){
const mobile=mode==='touch',native=mode==='native';
const page=await browser.newPage({locale:lang==='en'?'en-US':'zh-CN',viewport:mobile?{width:375,height:760}:native?{width:520,height:600}:{width:900,height:720},hasTouch:mobile,isMobile:mobile});
const errors=[];
page.on('pageerror',e=>{console.error(e);errors.push(e.message)});
page.on('console',msg=>{if(msg.type()==='error') console.error(msg.text().slice(0,200))});
if(native)await page.addInitScript(()=>{window.logs=[];window.webkit={messageHandlers:{prism:{postMessage:m=>window.logs.push(m)}}}});
page.setDefaultTimeout(5500);
await page.goto(url);await page.waitForFunction(()=>window.document.getElementById('accept').disabled===false);
const snap=async name=>page.screenshot({path:path.join(__dirname,'../../build/i18n-'+lang+mode+name+'.png')});
const read=str=>page.evaluate(str);
assert.equal(await read("prismLanguage.value"),lang);
await snap('-setup');
const cjk=/[\u4e00-\u9fff]/;
assert.equal(cjk.test(await page.locator('h1').innerText()),lang==='zh');
await page.fill('#name','Luna');
await page.click('#languageSetup');assert.notEqual(await read('prismLanguage.value'),lang);
assert.equal(await page.inputValue('#name'),'Luna');await page.click('#languageSetup');await page.fill('#name','');
await page.click('#accept');assert(await page.isVisible('#warning'));
await page.click('#choices button:first-child');await page.fill('#name','小星星');await page.click('#accept');
await page.click('#back');await page.click('#accept');assert(await page.isDisabled('#accept'));await page.check('#ack');await page.click('#accept');await page.waitForSelector('#pet');
if(native)await page.setViewportSize({width:304,height:310});
await page.waitForTimeout(550);await snap('-whale');assert.equal(await read('palette'),0);
const data=async()=>read("pet.toDataURL().slice(-4500)");
let front=await data();await page.waitForTimeout(260);assert.notEqual(front,await data());
if(mobile){
 await page.tap('#dye');assert.equal(await read('palette'),1);
 await page.tap('#dye');assert.equal(await read('palette'),2);
}else{
 await page.hover('#pet');await page.mouse.wheel(0,120);await page.waitForTimeout(300);assert.equal(await read('palette'),2);
}
for(let k=1;k<=4;k++){
 if(mobile){for(let j=0;j<3;j++)await page.tap('#pet')}
 else await page.click('#pet',{clickCount:3,delay:32});
 assert.equal(await read('form'),k%4);
 await page.waitForTimeout(210);
 if(k<3){await read('at=performance.now()-24000');await page.waitForTimeout(140);await snap('-nap'+k);await read('at=performance.now()')}
 if(k===3){
  await snap('-pom');
  if(mobile){await page.tap('#spin');await page.waitForTimeout(1100);await snap('-back')}
  else{
   const box=await page.locator('#pet').boundingBox();const mx=box.x+box.width/2-30,my=box.y+box.height/2;
   await page.mouse.move(mx,my);await page.mouse.down({button:'right'});await page.mouse.move(mx+120,my,{steps:7});await page.mouse.up({button:'right'});await page.waitForTimeout(50);assert.equal(await read('Math.round(swirl)'),48);await snap('-turn')
  }
 }
}
assert.equal(await read('palette'),2);
if(native){
 await read("greeting(new Date(2026,11,22,9,30))");assert.equal(await page.isVisible('#bubble'),true);
 await page.hover('#bubble');assert.equal(cjk.test(await page.innerText('#bubble')),lang==='zh');await page.click('#bubble');
 await read("greeting(new Date(2026,11,22,9,31))");assert.equal(await page.isVisible('#bubble'),false);
 await read("greeting(new Date(2026,11,26,17,45))");assert.equal(await page.isVisible('#bubble'),false);
 await read("greeting(new Date(2026,11,22,17,45))");assert.equal(await page.isVisible('#bubble'),true);
 await page.click('#bubble');await page.click('#pet',{button:'right'});await page.click('#top');assert(await read('logs.includes("top")'));
}
await page.click('#pet',{button:'right'});await page.click('#languageMenu');
assert.notEqual(await read('prismLanguage.value'),lang);assert.equal(await read('palette'),2);
await page.reload(); await page.waitForSelector('#pet');assert.notEqual(await read('prismLanguage.value'),lang);await page.waitForSelector('#pet');assert.equal(await read('palette'),0);assert.equal(await read('selected.name'),'小星星');
assert.deepEqual(errors,[]);console.log('PASS',lang,mode);await page.close()
}}finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1})
