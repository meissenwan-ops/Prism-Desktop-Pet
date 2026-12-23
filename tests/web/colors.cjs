const {chromium,webkit}=require('playwright-core');
const assert=require('node:assert/strict');
const path=require('node:path');
const live=process.argv.includes('live');
const url=live?'https://meissenwan-ops.github.io/Prism-Desktop-Pet/?lang=zh&v=1.10.0':
  require('node:url').pathToFileURL(path.resolve(__dirname,'../../build/Prism.html')).href;

(async()=>{
  const browser=process.argv.includes('wk')?await webkit.launch({headless:true}):
    await chromium.launch({executablePath:process.env.CHROME,headless:true});
  try{
    const page=await browser.newPage({viewport:{width:375,height:740},deviceScaleFactor:2,hasTouch:true,isMobile:true});
    const errors=[];
    page.on('pageerror',e=>errors.push(e.message));
    page.setDefaultTimeout(live?45000:9000);
    await page.goto(url);
    const cards=page.locator('#choices button');
    const tint=async h=>page.fill('#hue',String(h));
    const saved=()=>page.evaluate(()=>JSON.parse(localStorage.getItem('prism.adoption.1')));
    const values=[37,-59,86];
    for(const [k,h] of values.entries()){
      await cards.nth(k).click();
      assert.equal(await page.inputValue('#hue'),'0');
      await tint(h);
    }
    await page.click('#languageSetup');
    await cards.nth(1).click();
    assert.equal(await page.inputValue('#hue'),'-59');
    await page.click('#reset');
    assert.equal(await page.inputValue('#hue'),'0');
    await tint(values[1]);
    await page.fill('#name','Mimi');
    await page.dblclick('#accept');
    assert(await page.isDisabled('#accept'));
    assert.equal(await saved(),null);
    await page.check('#ack');
    await page.click('#back');
    await page.click('#accept');
    assert(await page.isDisabled('#accept'));
    assert.equal(await page.isChecked('#ack'),false);
    await page.waitForFunction(()=>document.querySelectorAll('#choices canvas').length===3);
    assert.deepEqual(await page.locator('#choices canvas').evaluateAll(nodes=>nodes.map(c=>[c.width,c.style.filter])),
      values.map(h=>[576,'hue-rotate('+h+'deg)']));
    await page.screenshot({path:path.resolve(__dirname,'../../build/colors-review.png')});
    await page.check('#ack');
    await page.click('#accept');
    await page.waitForSelector('#pet');
    assert.deepEqual(await saved(),{name:'Mimi',palette:1,hues:values,version:2});
    const filter=()=>page.locator('#pet').evaluate(p=>p.style.filter);
    for(const k of [1,2,0]){
      assert.equal(await filter(),'hue-rotate('+values[k]+'deg)');
      await page.tap('#dye');
    }
    await page.reload();
    await page.waitForSelector('#pet');
    await page.waitForFunction(()=>document.querySelector('#pet').width===576);
    assert.equal(await filter(),'hue-rotate(-59deg)');
    const legacy={name:'Old',palette:2,hue:29};
    await page.evaluate(p=>localStorage.setItem('prism.adoption.1',JSON.stringify(p)),legacy);
    await page.reload();
    await page.waitForSelector('#pet');
    for(let k=0;k<3;k++){
      assert.equal(await filter(),'hue-rotate(29deg)');
      await page.tap('#dye');
    }
    assert.deepEqual(await saved(),legacy);
    assert.deepEqual(errors,[]);
    console.log('PASS independent colors, reset, review, lock, HD, reload and legacy record');
  }finally{await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
