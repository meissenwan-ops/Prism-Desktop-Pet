const path = require('node:path');
const assert = require('node:assert/strict');
const {chromium, webkit} = require('playwright-core');
const docs = path.resolve(__dirname, '../../docs');

async function check(browser, touch) {
  const page = await browser.newPage({
    locale: 'zh-CN', hasTouch: touch, isMobile: touch,
    viewport: touch ? {width:375,height:740} : {width:1050,height:780}
  });
  const lang = touch ? 'zh' : 'en';
  const errors = [];
  page.on('pageerror', e => errors.push(e.message));
  page.setDefaultTimeout(7000);
  let resume;
  const pause = new Promise(resolve => {resume=resolve});
  let mode = 'stall';
  await page.route('https://prism.test/**', async route => {
    const file = new URL(route.request().url()).pathname;
    if (file === '/') return route.fulfill({path:path.join(docs,'index.html')});
    if (!['/animation/poses.webp','/animation/turn2.webp','/animation/detail.webp'].includes(file)) return route.abort();
    if (mode === 'stall') await pause;
    if (mode === 'fail') return route.abort();
    return route.fulfill({path:path.join(docs,file),contentType:'image/webp'});
  });
  await page.goto('https://prism.test/?lang='+lang,{waitUntil:'domcontentloaded'});
  await page.waitForFunction(()=>Array.from(document.querySelectorAll('#choices img')).filter(im=>im.complete&&im.naturalWidth===192).length===3);
  assert.equal(await page.evaluate(()=>document.documentElement.lang),touch?'zh-CN':'en');
  assert.equal(await page.locator('#accept').isEnabled(),true);
  if(browser.browserType()===chromium) await page.screenshot({path:path.join(docs,'../build/startup-'+lang+'.png')});
  await page.fill('#name','Luna');
  await page.click('#choices button:first-child');
  await page.click('#accept');
  assert(await page.isDisabled('#accept'));await page.check('#ack');
  await page.click('#accept');
  const visible = () => page.waitForFunction(()=>{
    const cv=document.querySelector('#pet');
    return !document.querySelector('#stage').hidden &&
      cv.getContext('2d').getImageData(cv.width/2,cv.height/2,1,1).data[3]>120;
  });
  await visible();
  for(let n=1;n<=3;n++) {
    await page.click('#morph');
    await visible();
    assert.equal((await page.innerText('#hint')).includes('360°'),n===3);
  }
  assert.match(await page.innerText('#hint'),touch?/长按/:/Right-drag/);
  assert.equal(await page.evaluate(()=>imgs.every(im=>!im)),true);
  if(browser.browserType()===chromium) await page.screenshot({path:path.join(docs,'../build/blue-pom-'+lang+'.png')});
  mode='fail';
  resume();
  await page.waitForFunction(()=>failures.size===3);
  assert.equal(await page.locator('#retryMotion').isVisible(),true);
  mode='pass';
  await page.click('#retryMotion');
  await page.waitForFunction(()=>imgs.every(Boolean));
  assert.equal(await page.locator('#retryMotion').isVisible(),false);
  await page.click('#spin');
  await page.waitForTimeout(350);
  await visible();
  await page.reload({waitUntil:'domcontentloaded'});
  await visible();
  assert.equal(await page.innerText('#title'),'Luna');
  assert.deepEqual(errors,[]);
  await page.close();
  console.log('PASS',lang,'inline cards, no network, retry, spin and return');
}
(async()=>{
  const browser=process.argv.includes('wk')?await webkit.launch():await chromium.launch({executablePath:process.env.CHROME});
  try {for(const touch of [false,true])await check(browser,touch)}
  finally {await browser.close()}
})().catch(e=>{console.error(e);process.exitCode=1});
